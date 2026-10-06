namespace TML;

public class ParseException(string message) : Exception(message);

public class Parser(List<Token> tokens)
{
    private int pos = 0;

    Token Peek() => tokens[pos];          // look at the current token
    Token Advance() => tokens[pos++];     // consume it and move on
    bool Check(TokenType t) => Peek().Type == t;

    Token Expect(TokenType t)
    {
        if (!Check(t))
            throw new ParseException($"Expected {t} but found '{Peek().Text}' (token {pos})");
        return Advance();
    }

    // program ::= machine* main
    public ProgramNode Parse()
    {
        var machines = new List<Machine>();
        while (Check(TokenType.Machine))
            machines.Add(ParseMachine());
        Expect(TokenType.Main);
        string main = Expect(TokenType.Ident).Text;
        Expect(TokenType.EOF);
        return new ProgramNode(machines, main);
    }

    // machine ::= "machine" ident block
    Machine ParseMachine()
    {
        Expect(TokenType.Machine);
        string name = Expect(TokenType.Ident).Text;
        return new StructuredMachine(name, ParseBlock());
    }

    // block ::= "{" stmt* "}"
    List<Stmt> ParseBlock()
    {
        Expect(TokenType.LBracket);
        var body = new List<Stmt>();
        while (!Check(TokenType.RBracket))
            body.Add(ParseStmt());
        Expect(TokenType.RBracket);
        return body;
    }

    // stmt ::= move | write | if | while | call | halt | label | goto
    // The first token decides which kind of statement it is.
    Stmt ParseStmt() => Peek().Type switch
    {
        TokenType.Move   => ParseMove(),
        TokenType.Write  => ParseWrite(),
        TokenType.If     => ParseIf(),
        TokenType.While  => ParseWhile(),
        TokenType.Call   => ParseCall(),
        TokenType.Accept => ParseHalt(),
        TokenType.Reject => ParseHalt(),
        TokenType.Label  => ParseLabel(),
        TokenType.Goto   => ParseGoto(),
        _ => throw new ParseException($"Unexpected '{Peek().Text}' (token {pos})")
    };

    // move ::= "move" dir
    Stmt ParseMove()
    {
        Expect(TokenType.Move);
        return new Move(ParseDir());
    }

    // write ::= "write" symbol
    Stmt ParseWrite()
    {
        Expect(TokenType.Write);
        return new Write(ParseSymbol());
    }

    // if ::= "if" cond block ( "else" ( block | if ) )?
    Stmt ParseIf()
    {
        Expect(TokenType.If);
        Cond cond = ParseCond();
        var then = ParseBlock();
        List<Stmt>? els = null;
        if (Check(TokenType.Else))
        {
            Advance();
            els = Check(TokenType.If) ? [ParseIf()] : ParseBlock();   // else-if is an If inside Else
        }
        return new If(cond, then, els);
    }

    // while ::= "while" cond block
    Stmt ParseWhile()
    {
        Expect(TokenType.While);
        Cond cond = ParseCond();
        return new While(cond, ParseBlock());
    }

    // call ::= "call" ident
    Stmt ParseCall()
    {
        Expect(TokenType.Call);
        return new Call(Expect(TokenType.Ident).Text);
    }

    // halt ::= "accept" | "reject"
    Stmt ParseHalt() => new Halt(Advance().Type == TokenType.Accept);

    // label ::= "label" ident ":"
    Stmt ParseLabel()
    {
        Expect(TokenType.Label);
        string name = Expect(TokenType.Ident).Text;
        Expect(TokenType.Colon);
        return new Label(name);
    }

    // goto ::= "goto" ident
    Stmt ParseGoto()
    {
        Expect(TokenType.Goto);
        return new Goto(Expect(TokenType.Ident).Text);
    }

    // cond ::= "read" ( "=" symbol | "!" "=" symbol | "in" "[" symbol+ "]" )
    Cond ParseCond()
    {
        Expect(TokenType.Read);
        if (Check(TokenType.In))
        {
            Advance();
            Expect(TokenType.LSquare);
            var set = new HashSet<Data> { ParseSymbol() };
            while (!Check(TokenType.RSquare))
                set.Add(ParseSymbol());
            Expect(TokenType.RSquare);
            return new Cond(set, Negated: false);
        }

        bool negated = Check(TokenType.Not);
        if (negated) Advance();
        Expect(TokenType.Equals);
        return new Cond([ParseSymbol()], negated);
    }

    // dir ::= "L" | "R"
    Dir ParseDir()
    {
        Dir dir = Peek().Type switch
        {
            TokenType.Left  => Dir.L,
            TokenType.Right => Dir.R,
            _ => throw new ParseException($"Expected L or R but found '{Peek().Text}' (token {pos})")
        };
        Advance();
        return dir;
    }

    // symbol ::= "_" | "0" | "1" | "#"
    Data ParseSymbol()
    {
        Data data = Peek().Type switch
        {
            TokenType.Blank => Data.B,
            TokenType.Zero  => Data.Z,
            TokenType.One   => Data.O,
            TokenType.Sep   => Data.S,
            _ => throw new ParseException($"Expected a symbol (_ 0 1 #) but found '{Peek().Text}' (token {pos})")
        };
        Advance();
        return data;
    }
}

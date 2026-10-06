namespace TML;

using System.Text;

public enum TokenType
{
    // keywords
    Machine, Main, Move, Write, Read, If, Else, While, Call, Accept, Reject, Label, Goto,
    // values
    Blank, Zero, One, Sep, Left, Right,
    // punctuation
    Ident, Colon, LBracket, RBracket, LSquare, RSquare,
    // operators
    Equals, Not, In, 
    EOF
}
public record Token (TokenType Type, string Text);


public class Lexer
{
    static readonly Dictionary<string, TokenType> keywords = new()
    {
        { "machine", TokenType.Machine },
        { "main", TokenType.Main },
        { "move", TokenType.Move },
        { "write", TokenType.Write },
        { "read", TokenType.Read },
        { "if", TokenType.If },
        { "else", TokenType.Else },
        { "while", TokenType.While },
        { "in", TokenType.In },
        { "call", TokenType.Call },
        { "accept", TokenType.Accept },
        { "reject", TokenType.Reject },
        { "label", TokenType.Label },
        { "goto", TokenType.Goto },
        { "L", TokenType.Left },
        { "R", TokenType.Right },
    };

    // single-character tokens; ASCII and Unicode spellings map to the same type
    static readonly Dictionary<char, TokenType> symbols = new()
    {
        { ':', TokenType.Colon },
        { '{', TokenType.LBracket },
        { '}', TokenType.RBracket },
        { '[', TokenType.LSquare },
        { ']', TokenType.RSquare },
        { '_', TokenType.Blank },
        { '0', TokenType.Zero },
        { '1', TokenType.One },
        { '#', TokenType.Sep },
        { '=', TokenType.Equals },
        { '!', TokenType.Not },
    };

    StringBuilder scratchpad = new();

    List<Token> tokens = [];
    string text = "";
    int i = 0;

    char Current => text[i];
    char Next => i + 1 < text.Length ? text[i + 1] : '\0';
    bool AtEnd => i >= text.Length;

    public List<Token> Lex(string input)
    {
        tokens = [];
        text = input;
        i = 0;

        while (!AtEnd)
        {
            if (char.IsWhiteSpace(Current))
            {
                i++;
                continue;
            }

            if (Current == '/' && Next == '/')
            {
                while (!AtEnd && Current != '\n') i++;
                continue;
            }

            // before symbols, so `_` inside `to_end` stays part of the word
            if (char.IsLetter(Current))
            {
                ConsumeWord();
                continue;
            }

            if (symbols.TryGetValue(Current, out TokenType type))
            {
                tokens.Add(new Token(type, Current.ToString()));
                i++;
                continue;
            }

            throw new ArgumentException($"Invalid Char Found ('{Current}', [{i}])");
        }

        tokens.Add(new Token(TokenType.EOF, ""));
        return tokens;
    }

    private void ConsumeWord()
    {
        while (!AtEnd && (char.IsLetterOrDigit(Current) || Current == '_'))
        {
            scratchpad.Append(Current);
            i++;
        }

        string word = scratchpad.ToString();
        scratchpad.Clear();

        if (keywords.TryGetValue(word, out TokenType type))
            tokens.Add(new Token(type, word));
        else
            tokens.Add(new Token(TokenType.Ident, word));
    }
}

using TML;

// usage: TML.Console <file.tm> [input]
string path = args.Length > 0 ? args[0] : "/home/dtilm/Github/TML/reference.tm";
string input = args.Length > 1 ? args[1] : "1011";

List<Token> tokens = new Lexer().Lex(File.ReadAllText(path));
ProgramNode program = new Parser(tokens).Parse();
if (!Checker.Check(program))
{
    Console.WriteLine("check failed");
    return;
}

var tape = new Tape();
tape.Input(input);

var interpreter = new Interpreter(Flattener.Flatten(program), program.Main, tape);
Result result = interpreter.Interpret();

Console.WriteLine($"{result.ToString().ToLower()}   tape: {interpreter.Tape}   steps: {interpreter.Steps}");

namespace TML;
public enum Dir { L, R }
public record ProgramNode(List<Machine> Machines, string Main);

public abstract record Machine(string Name);
public record StructuredMachine(string Name, List<Stmt> Body) : Machine(Name);

// --- structured statements: one record per `stmt` alternative ---
public abstract record Stmt;
public record Move(Dir Dir) : Stmt;
public record Write(Data Symbol) : Stmt;
public record If(Cond Cond, List<Stmt> Then, List<Stmt>? Else) : Stmt;
public record While(Cond Cond, List<Stmt> Body) : Stmt;
public record Call(string Machine) : Stmt;
public record Halt(bool Accept) : Stmt;
public record Label(string Name) : Stmt;
public record Goto(string Target) : Stmt;
public record Cond(HashSet<Data> Symbols, bool Negated);
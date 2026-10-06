namespace TML;

// Flat instructions: if/while/label/goto all become jumps to an index.
public abstract record Instr;
public record MoveI(Dir Dir) : Instr;
public record WriteI(Data Symbol) : Instr;
public record Jump(int Target) : Instr;                   // always jump
public record JumpUnless(Cond Cond, int Target) : Instr;  // jump if the condition is false
public record CallI(string Machine) : Instr;
public record HaltI(bool Accept) : Instr;
public record Return : Instr;                              // end of a machine's body

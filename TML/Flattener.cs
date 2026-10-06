namespace TML;

// Turns each machine's nested statements into a flat instruction list.
// Assumes the program passed Checker.Check (every goto has a label).
public class Flattener
{
    readonly List<Instr> instrs = [];
    readonly Dictionary<string, int> labels = [];
    readonly List<(int Index, string Label)> gotos = [];   // patched once all labels are known

    public static Dictionary<string, List<Instr>> Flatten(ProgramNode program) =>
        program.Machines.ToDictionary(m => m.Name, m => new Flattener().FlattenMachine((StructuredMachine)m));

    List<Instr> FlattenMachine(StructuredMachine machine)
    {
        EmitBody(machine.Body);
        Emit(new Return());

        // a goto can come before its label, so fill in targets last
        foreach (var (index, label) in gotos)
            instrs[index] = new Jump(labels[label]);

        return instrs;
    }

    int Emit(Instr instr)
    {
        instrs.Add(instr);
        return instrs.Count - 1;
    }

    void EmitBody(List<Stmt> body)
    {
        foreach (Stmt stmt in body)
            EmitStmt(stmt);
    }

    void EmitStmt(Stmt stmt)
    {
        switch (stmt)
        {
            case Move m:  Emit(new MoveI(m.Dir)); break;
            case Write w: Emit(new WriteI(w.Symbol)); break;
            case Call c:  Emit(new CallI(c.Machine)); break;
            case Halt h:  Emit(new HaltI(h.Accept)); break;

            //  top: JumpUnless cond, end
            //       ...body...
            //       Jump top
            //  end:
            case While w:
            {
                int top = instrs.Count;
                int exit = Emit(new JumpUnless(w.Cond, -1));
                EmitBody(w.Body);
                Emit(new Jump(top));
                instrs[exit] = new JumpUnless(w.Cond, instrs.Count);
                break;
            }

            //        JumpUnless cond, else
            //        ...then...
            //        Jump end          (only with an else)
            //  else: ...else...
            //  end:
            case If s:
            {
                int skipThen = Emit(new JumpUnless(s.Cond, -1));
                EmitBody(s.Then);
                if (s.Else is null)
                {
                    instrs[skipThen] = new JumpUnless(s.Cond, instrs.Count);
                    break;
                }
                int skipElse = Emit(new Jump(-1));
                instrs[skipThen] = new JumpUnless(s.Cond, instrs.Count);
                EmitBody(s.Else);
                instrs[skipElse] = new Jump(instrs.Count);
                break;
            }

            case Label l: labels[l.Name] = instrs.Count; break;
            case Goto g:  gotos.Add((Emit(new Jump(-1)), g.Target)); break;
        }
    }
}

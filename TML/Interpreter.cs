namespace TML;

public enum Result { Accept, Reject, StepLimit }

// Runs flattened code (see Flattener) on a tape. Calls use a stack of return points.
public class Interpreter(Dictionary<string, List<Instr>> code, string main, Tape tape, long maxSteps = 1_000_000)
{
    string machine = main;
    int pc = 0;
    long steps = 0;
    readonly Stack<(string Machine, int Pc)> stack = [];

    public long Steps => steps;
    public Tape Tape => tape;

    public Result Interpret()
    {
        while (steps < maxSteps)
        {
            Instr instr = code[machine][pc];
            steps++;
            switch (instr)
            {
                case MoveI m:      if (m.Dir == Dir.L) tape.MoveLeft(); else tape.MoveRight(); pc++; break;
                case WriteI w:     tape.Put(w.Symbol); pc++; break;
                case Jump j:       pc = j.Target; break;
                case JumpUnless j: pc = Matches(j.Cond, tape.Read()) ? pc + 1 : j.Target; break;
                case CallI c:      stack.Push((machine, pc + 1)); machine = c.Machine; pc = 0; break;
                case Return:
                    if (stack.Count == 0) return Result.Reject;    // fell off main
                    (machine, pc) = stack.Pop();
                    break;
                case HaltI h:      return h.Accept ? Result.Accept : Result.Reject;
            }
        }
        return Result.StepLimit;    // probably an infinite loop
    }

    static bool Matches(Cond c, Data d) => c.Symbols.Contains(d) != c.Negated;
}

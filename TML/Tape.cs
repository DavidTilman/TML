using System.Reflection;
using System.Text;

namespace TML;

/*
┌───────────────────────────┬────────────────────────────────────────────────┐
│         Statement         │                    Meaning                     │
├───────────────────────────┼────────────────────────────────────────────────┤
│ move L / move R           │ move the head                                  │
├───────────────────────────┼────────────────────────────────────────────────┤
│ write s                   │ write a symbol                                 │
├───────────────────────────┼────────────────────────────────────────────────┤
│ read                      │ the current symbol (only usable in conditions) │
├───────────────────────────┼────────────────────────────────────────────────┤
│ if read == s { } else { } │ branch on the current cell                     │
├───────────────────────────┼────────────────────────────────────────────────┤
│ if read in [0 1] { }      │ match a symbol class                           │
├───────────────────────────┼────────────────────────────────────────────────┤
│ while read != s { }       │ loop                                           │
├───────────────────────────┼────────────────────────────────────────────────┤
│ call m                    │ run another machine (inlined by the compiler)  │
├───────────────────────────┼────────────────────────────────────────────────┤
│ accept / reject           │ halt                                           │
├───────────────────────────┼────────────────────────────────────────────────┤
│ label x: / goto x         │ raw jumps, for when structure gets in the way  │
└───────────────────────────┴────────────────────────────────────────────────┘
*/

public enum Data {
    B, Z, O, S
}

public class Tape
{
    public long Head => i;
    private readonly Dictionary<long, Data> tape = [];

    private long i = 0;

    public void MoveLeft() {
        i--;
    } 

    public void MoveRight() {
        i++;
    } 

    public Data Read() {
        return tape.GetValueOrDefault(i);
    }

    public void Put(Data data)
    {
        if (data == Data.B) tape.Remove(i); else tape[i] = data;
    }

    public void Input(string input)
    {
        foreach (char c in input)
        {
            switch (c) {
                case '_':
                    Put(Data.B);
                    break;
                case '0':
                    Put(Data.Z);
                    break;
                case '1':
                    Put(Data.O);
                    break;
                case '#':
                    Put(Data.S);
                    break;
            }

            MoveRight();
        }

        i = 0;
    }

    public override string ToString()
    {
        long endState = i;

        if (tape.Count == 0) return "";

        long min = 0, max = 0;
        min = tape.Keys.Min();
        max = tape.Keys.Max();

        StringBuilder sb = new();

        for (long i = min; i <= max; i++)
        {
            switch (tape.GetValueOrDefault(i)) {
                case Data.B:
                    sb.Append('_');
                    break;
                case Data.Z:
                    sb.Append('0');
                    break;
                case Data.O:
                    sb.Append('1');
                    break;
                case Data.S:
                    sb.Append('#');
                    break;
            }
        }

        i = endState;

        return $"{min} | {sb} | {max}";
    }
}

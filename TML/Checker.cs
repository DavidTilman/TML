namespace TML;

public class Checker
{
    public static bool Check(ProgramNode programNode)
    {
        // unique machines
        IEnumerable<string> names = programNode.Machines.Select(x  => x.Name);
        IEnumerable<string> distinct = names.Distinct();
        if (names.Count() != distinct.Count()) return false;

        // main calls real machine
        string main = programNode.Main;
        if (!distinct.Contains(main)) return false;

        // calls call real machines
        var calls = new Dictionary<string, List<string>>();
        foreach (Machine machine in programNode.Machines)
        {
            if (machine is not StructuredMachine) return false; // c# type check. Parser should not out another kind
            List<Stmt> body = (machine as StructuredMachine)!.Body;

            List<string> called = AllStmts(body).OfType<Call>().Select(c => c.Machine).ToList();
            if (called.Any(c => !distinct.Contains(c))) return false;
            calls[machine.Name] = called;

            // labels unique per machine, every goto hits one
            var labels = new HashSet<string>();
            foreach (Label label in AllStmts(body).OfType<Label>())
                if (!labels.Add(label.Name)) return false;
            foreach (Goto jump in AllStmts(body).OfType<Goto>())
                if (!labels.Contains(jump.Target)) return false;
        }

        // no recursion, direct (a -> a) or through other machines (a -> b -> a)
        foreach (string name in calls.Keys)
            if (Recursive(name, calls, [])) return false;

        return true;
    }

    // All statements in a body, including those nested inside if/while blocks.
    static IEnumerable<Stmt> AllStmts(List<Stmt> body)
    {
        foreach (Stmt stmt in body)
        {
            yield return stmt;
            switch (stmt)
            {
                case If s:
                    foreach (Stmt inner in AllStmts(s.Then)) yield return inner;
                    if (s.Else is not null)
                        foreach (Stmt inner in AllStmts(s.Else)) yield return inner;
                    break;
                case While s:
                    foreach (Stmt inner in AllStmts(s.Body)) yield return inner;
                    break;
            }
        }
    }

    // Follows every call chain from `name`; true if a machine shows up twice on one chain.
    static bool Recursive(string name, Dictionary<string, List<string>> calls, HashSet<string> chain)
    {
        if (!chain.Add(name)) return true;
        foreach (string callee in calls[name])
            if (Recursive(callee, calls, chain)) return true;
        chain.Remove(name);
        return false;
    }
}

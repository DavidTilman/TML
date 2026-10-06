# TML — Turing Machine Language

A small structured language that runs as a Turing machine. You write programs with
`while`, `if`, `call` and `goto` instead of raw transition tables, but everything
happens on the tape: there are no variables and no arithmetic, so a TML program
is still honestly a Turing machine.

```
// increment a binary number
machine to_end   { while read != _ { move R } }
machine to_start { while read != _ { move L }  move R }

machine increment {
    call to_end
    move L
    while read == 1 { write 0  move L }
    write 1
    call to_start
    accept
}

main increment
```

```
$ dotnet run --project TML.Console -- reference.tm 1011
accept   tape: 0 | 1100 | 3   steps: 71
```

## Language

The tape alphabet is fixed: `_` (blank), `0`, `1` and `#`.

| Statement | Meaning |
|-----------|---------|
| `move L` / `move R` | Move the head |
| `write s` | Write a symbol |
| `if read == s { } else { }` | Branch on the current cell (`=` also works; `!=` negates) |
| `if read in [0 1] { }` | Match a symbol class |
| `while read != s { }` | Loop |
| `call m` | Run another machine (inlined) |
| `accept` / `reject` | Halt |
| `label x:` / `goto x` | Raw jumps |

`read` can only appear in conditions. Comments start with `//`. A program is a
list of machines followed by `main <machine>`. The full grammar is in
[`grammar.ebnf`](grammar.ebnf), and [`reference.tm`](reference.tm) is a complete
example that validates its input before incrementing it.

## How it runs

1. **Lexer** — source → tokens
2. **Parser** — tokens → AST (`Nodes.cs`)
3. **Checker** — static checks: unique machine names, `main` exists, every `call` and `goto` target exists, labels are unique, and no recursive calls (calls are inlined)
4. **Flattener** — lowers `if`/`while`/`call` into flat instruction lists with jumps
5. **Interpreter** — runs the instructions on an unbounded sparse tape, with a
   1,000,000-step limit

## Usage

Requires the [.NET 10 SDK](https://dotnet.microsoft.com/download).

```sh
dotnet run --project TML.Console -- <file.tm> [input]
```

Prints `accept`, `reject` or `steplimit`, the final tape and the step count.

## Status

Planned but not built yet (see [`docs.txt`](docs.txt) for the design):

- Raw `state` / `on … ->` transition-table syntax (in the grammar, but not parsed
  yet)
- Compiling to a pure binary `{0,1}` machine by encoding each symbol as a bit pair
- A `tm` CLI with `run --trace` and `compile`
- A small standard library (`to_end`, `to_start`, `skip_word`, `copy`)

## Layout

```
TML/           Language library: Lexer, Parser, Nodes, Checker, Flattener, Instr, Interpreter, Tape
TML.Console/   Command-line runner
grammar.ebnf   Grammar
reference.tm   Example program
docs.txt       Design notes
```

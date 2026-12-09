using Microsoft.VisualBasic;

namespace AdventOfCode2026
{
    internal class Day05 : CustomDay
    {
        readonly List<Operation> Operations = [];

        public Day05()
        {
            var inputs = GetInputString().Split(" ", StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries).Select(s => s.Trim("[").Trim("]").ToString());

            foreach(var input in inputs)
            {
                Operations.Add(input switch
                {
                    { Length: 1 } => new Append(int.Parse(input)),
                    _ when input.StartsWith('*') => new Multiply(int.Parse(input[1..])),
                    _ when input.StartsWith('/') => new Divide(int.Parse(input[1..])),
                    _ when input.Contains("->") => new Transform(int.Parse(input.Split("->")[0]), int.Parse(input.Split("->")[1])),
                    _ when input.StartsWith('o') => new Oct(),
                    _ when input.StartsWith('b') => new Bksp(),
                    _ => throw new Exception("Unexpected item in parsing area")
                });
            }
        }

        public override ValueTask<string> Solve_1()
        {
            HashSet<int> values = [];

            foreach(var combo in Operations.GetPermutationsWithReplacement(3))
            {
                var val = 0;

                foreach(var op in combo)
                {
                    val = op.Operate(val);
                }

                values.Add(val);
            }

            return new(values.Sum().ToString());
        }

        public override ValueTask<string> Solve_2()
        {
            HashSet<int> values = [];
            Queue<int> toProcess = [];

            toProcess.Enqueue(0);

            while(toProcess.Count > 0)
            {
                var value = toProcess.Dequeue();

                if(value > 9999)
                {
                    continue;
                }
                else if(values.Contains(value))
                {
                    continue;
                }
                else
                {
                    values.Add(value);
                }

                foreach(var op in Operations)
                {
                    var newVal = op.Operate(value);

                    if(!values.Contains(newVal))
                    {
                        toProcess.Enqueue(newVal);
                    }
                }
            }

            return new(values.Sum().ToString());
        }

        interface Operation
        {
            int Operate(int input);
        }

        class Append(int value) : Operation
        {
            public int Operate(int input) => input == 0 ? value : int.Parse($"{input}{value}");
        }

        class Multiply(int value) : Operation
        {
            public int Operate(int input) => input * value;
        }

        class Divide(int value) : Operation
        {
            public int Operate(int input) => input / value;
        }

        class Transform(int from, int to) : Operation
        {
            public int Operate(int input) => int.Parse(input.ToString().Replace(from.ToString(), to.ToString()));
        }

        class Oct : Operation
        {
            public int Operate(int input) => int.Parse(Conversion.Oct(input));
        }

        class Bksp : Operation
        {
            public int Operate(int input) => input < 10 ? 0 : int.Parse(input.ToString()[..^1]);
        }
    }
}

using System.Runtime.CompilerServices;

namespace AdventOfCode_2026.Days;

internal class Day05 : Day {

    public override object Basic() {
        return WorkBasic(_AvailableInstructions);
    }

    public override object Advanced() {
        _FourDigitsLimit = true;
        return WorkAdvanced(_AvailableInstructions);
    }

    #region Private

    protected override void Parse(List<string> input) {
        foreach(Match match in regex.Matches(input.First())) {
            _AvailableInstructions.Add(match.Groups[1].Value);
        }
    }

    #endregion

    #region Basic

    private static readonly Regex regex = new(@"\[([^\]]+)\]", RegexOptions.Compiled);
    private static readonly Regex reg_Append = new(@"^(?<operand>\d+)$", RegexOptions.Compiled); 
    private static readonly Regex reg_Multiply = new(@"^\*(?<operand>\d+)$", RegexOptions.Compiled);
    private static readonly Regex reg_Divide = new(@"^\/(?<operand>\d+)$", RegexOptions.Compiled);
    private static readonly Regex reg_Replace = new(@"^(?<operand1>\d+)->(?<operand2>\d+)$", RegexOptions.Compiled);
    private static readonly Regex reg_Oct = new(@"^oct$", RegexOptions.Compiled);
    private static readonly Regex reg_Bksp = new(@"^bksp$", RegexOptions.Compiled);

    private List<string> _AvailableInstructions = [];

    private record SingleProgram(List<string> Instructions) {
        public override string ToString() {
            StringBuilder sb = new();
            foreach(var instruction in Instructions) {
                sb.Append($"[{instruction}]");
            }
            return sb.ToString();
        }
    }

    private static bool _FourDigitsLimit = false;
    private const int FOURDIGITSLIMIT = 9999;

    private static int WorkBasic(List<string> availableInstructions) {
        List<int> results = [];

        //  Calculate all combinations
        foreach(var program in CombineUpToDepth(availableInstructions, 1, 3)) {
            var result = Execution(program);
            if(!results.Contains(result)) {
                results.Add(result);
            }
        }

        return results.Distinct().Sum();
    }

    private static int WorkAdvanced(List<string> availableInstructions) {
        List<int> results = [];

        //  Calculate all combinations
        foreach(var program in CombineUpToDepth(availableInstructions, 1, 10)) {
            var result = Execution(program);
            if(!results.Contains(result)) {
                results.Add(result);
            }
        }

        return results.Distinct().Sum();
    }

    private static IEnumerable<List<string>> CombineUpToDepth(
        IReadOnlyList<string> instructions,
        int minDepth = 1,
        int maxDepth = 3
    ) {
        if(instructions is null || instructions.Count == 0 || minDepth <= 0 || maxDepth < minDepth) {
            yield break;
        }

        for(int depth = minDepth; depth <= maxDepth; depth ++) {
            foreach(var combo in CombineExactDepth(instructions, depth)) {
                yield return combo;
            }
        }
    }

    private static IEnumerable<List<string>> CombineExactDepth(IReadOnlyList<string> instructions, int depth) {
        if (instructions is null || instructions.Count == 0 || depth <= 0)
            yield break;

        var buffer = new string[depth];
        foreach (var combo in CombineRecursive(instructions, buffer, 0))
            yield return combo;
    }

    private static IEnumerable<List<string>> CombineRecursive(
        IReadOnlyList<string> instructions, 
        string[] buffer, 
        int index
    ) {
        if(index == buffer.Length) {
            yield return new List<string>(buffer);
            yield break;
        }

        for (int i = 0; i < instructions.Count; i++) {
            buffer[index] = instructions[i];
            foreach (var combo in CombineRecursive(instructions, buffer, index + 1)) {
                yield return combo;
            }
        }
    }

    #endregion

    #region Instructions

    private static int Execution(List<string> program) {
        int display = 0;

        foreach(var instruction in program) {
            if (reg_Append.IsMatch(instruction)) {
                var result = Append(display, int.Parse(reg_Append.Match(instruction).Groups["operand"].Value));
                if(_FourDigitsLimit && result > FOURDIGITSLIMIT) {
                    continue;
                }
                display = result;
            }
            if (reg_Multiply.IsMatch(instruction)) {
                var result = Multiply(display, int.Parse(reg_Multiply.Match(instruction).Groups["operand"].Value));
                if(_FourDigitsLimit && result > FOURDIGITSLIMIT) {
                    continue;
                }
                display = result;
            }
            if(reg_Divide.IsMatch(instruction)) {
                display = Divide(display, int.Parse(reg_Divide.Match(instruction).Groups["operand"].Value));
            }
            if(reg_Replace.IsMatch(instruction)) {
                display = Replace(display, 
                    int.Parse(reg_Replace.Match(instruction).Groups["operand1"].Value), 
                    int.Parse(reg_Replace.Match(instruction).Groups["operand2"].Value)
                );
            }
            if(reg_Oct.IsMatch(instruction)) {
                var result = Oct(display);
                if(_FourDigitsLimit && result > FOURDIGITSLIMIT) {
                    continue;
                }
                display = result;
            }
            if(reg_Bksp.IsMatch(instruction)) {
                display = Bksp(display);
            }
        }

        return display;
    }

    private static int Append(int accumulator, int input) {
        var result = int.Parse($"{accumulator}{input}");
        return accumulator == 0 ? input : result;
    }

    private static int Multiply(int accumulator, int input) {
        return accumulator * input;
    }

    private static int Divide(int accumulator, int input) {
        return accumulator / input;
    }

    private static int Replace(int accumulator, int op1, int op2) {
        return accumulator.ToString().Replace(op1.ToString(), op2.ToString()) is string result ? int.Parse(result) : accumulator;
    }

    private static int Oct(int accumulator) {
        if (accumulator == 0)
            return 0;

        // Convertiamo in long per gestire correttamente int.MinValue senza overflow
        long remaining = accumulator;
        bool isNegative = remaining < 0;
        if (isNegative)
            remaining = -remaining;

        Span<char> buffer = stackalloc char[12]; // max 11 cifre ottali per int.MinValue + eventuale '-'
        int index = buffer.Length;

        while (remaining > 0)
        {
            buffer[--index] = (char)('0' + (remaining % 8));
            remaining /= 8;
        }

        if (isNegative)
            buffer[--index] = '-';

        return int.Parse(buffer[index..]);
    }

    private static int Bksp(int accumulator) {
        if(accumulator < 10) {
            return 0;
        }

        return int.Parse(accumulator.ToString()[..^1]);
    }

    #endregion

}
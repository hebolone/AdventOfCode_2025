namespace AdventOfCode_2026.Days;

internal class Day05 : Day {

    public override object Basic() {
        return WorkBasic([ "9", "*9", "8->7", "/2", "oct", "bksp" ]);
//        return WorkBasic(_Program);
    }

    public override object Advanced() {
        return -1;
    }

    #region Private

    protected override void Parse(List<string> input) {
        foreach(Match match in regex.Matches(input.First())) {
            _Program.Add(match.Groups[1].Value);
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

    private List<string> _Program = [];

    private int WorkBasic(List<string> program) {
        int display = 0;
        int accumulator = 0;

        foreach(var instruction in program) {
            if (reg_Append.IsMatch(instruction)) {
                display = Append(display, int.Parse(reg_Append.Match(instruction).Groups["operand"].Value));
            }
            if (reg_Multiply.IsMatch(instruction)) {
                display = Multiply(display, int.Parse(reg_Multiply.Match(instruction).Groups["operand"].Value));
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
                display = Oct(display); // Convert.ToInt32(display.ToString(), 8);
            }
            if(reg_Bksp.IsMatch(instruction)) {
                display = Bksp(display);
            }
            
            accumulator += display;
        }

        return display;
    }

    private static int Append(int accumulator, int input) {
        return accumulator == 0 ? input : int.Parse($"{accumulator}{input}");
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
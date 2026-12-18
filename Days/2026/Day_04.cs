namespace AdventOfCode_2026.Days;

internal class Day04 : Day {

    public override object Basic() {
        List<int> results = [];
        foreach(var row in _Input) {
            int result = Work(row);
            results.Add(result);
        }

        return results.Sum();
    }

    public override object Advanced() {
        var program = string.Join("", _Input);
        int result = WorkAdvanced(program);
        
        return result;
    }

    #region Private

    // protected override void Parse(List<string> input) {
    //     int index = 0;
    //     foreach(var row in input) {
    //         foreach(var c in row) {
    //             index++;
    //         }
    //     }
    // }

    private const string COLORS = "roygbv";

    private int WorkBasic() {
        int retValue = 0;

        //  Calculate all combinations
        List<string> combinations = [];
        foreach(var s in _Input) {

        }

        return retValue;
    }

    private int WorkAdvanced(string program) {
        //  Create the matrix
        for(int c = 1; c < program.Length - 1; c ++) {
            //  Calculate columns
            int columns = program.Length % c == 0 ? program.Length / c : (program.Length / c) + 1;

            //  Add padding characters
            string paddedProgram = program.PadRight(columns * c, '?');

            //  Create the matrix
            Board<char> matrix = new(c, columns, () => ' ');

            //  Fill it
            foreach(var i in Enumerable.Range(0, paddedProgram.Length)) {
                matrix.SetValue(i, paddedProgram[i]);
            }

            //  Calculate the minimum pattern for each column
            bool allColumnsAreValid = true;
            for(int column = 0; column < matrix.X; column ++) {
                var columnString = string.Join("", matrix.GetColumn(column));

                //  It's ok if all columns has only ONE character 
                if(!IsValidColumn(columnString)) {
                    allColumnsAreValid = false;
                    break;
                }
            }

            if(allColumnsAreValid) {
                Console.WriteLine($"All columns are valid for {c} columns.");
                return c;
            }
        }

        return -1;
    }

    private static bool IsValidColumn(string column) => column.Replace("?", "").Distinct().Count() < 2;

    #endregion

    #region NEW

    private static int Work(string str) {
		int minimum = str.Length;
		
		List<string> allPrograms = [];
		CalculateCombinations(str, allPrograms);
		
		foreach(var program in allPrograms) {
			string patternFound = FindMinimumPattern(program);

            int patternLength = patternFound.Length;
            if(patternLength < minimum) {
                minimum = patternLength;
            }

            if(minimum == 1) {
                break;
            }
		}
		
		return minimum;
	}

	private static void CalculateCombinations(string s, List<string> result) {
		int firstPlaceHolder = s.IndexOf('?');
	
		if(firstPlaceHolder != -1) {
			foreach(var c in "roygbv".ToCharArray()) {
				string temp = $"{s[..firstPlaceHolder]}{c}{s[(firstPlaceHolder + 1)..]}"; 
								
				CalculateCombinations(temp, result);
			}
		} else {
			result.Add(s);
		}
	}
	
	private static string FindMinimumPattern(string s) {
		for(int i = 1; i < s.Length; i ++) {
			string p = s[..i];
			string multiplied = Repeat(p, (s.Length / i) + 1);
			if(string.Equals(s, multiplied[..s.Length], StringComparison.Ordinal)) {
				return p;
			}
		}
		
		return s;
	}
	
	private static string Repeat(string s, int count) {
		if (count <= 0 || string.IsNullOrEmpty(s))
        	return string.Empty;

	    return string.Create(s.Length * count, (s, count), static (span, state) => {
	        for (int i = 0; i < state.count; i++) {
	            state.s.AsSpan().CopyTo(span.Slice(i * state.s.Length, state.s.Length));
			}
		});
	}

    #endregion

}
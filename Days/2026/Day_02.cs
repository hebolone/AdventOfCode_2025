namespace AdventOfCode_2026.Days;

internal class Day02 : Day {

    public override object Basic() {
        int result = 0;
        
        foreach (var line in _Input) {
            result = Work("roygbv", line);
        }
        
        return result;
    }

    public override object Advanced() {
        int result = 0;
        
        foreach (var line in _Input) {
            result = WorkAdvanced("roygbv", line);
        }

        return result;
    }

    #region Private

    private struct TDistances(char color, int distance) {
        public char Color = color;
        public int Distance = distance;
    }

    private static int Work(string input, string program) {
        int retValue = 0;
        int starting_position = 0;

        foreach(char c in program) {
            int steps = CalculateMovement(input, starting_position, c);
            retValue += steps;
            starting_position = input.IndexOf(c);
        }

        return retValue;
    }

   	private static int CalculateMovement(string input, int currentPosition, char searched) {
		int foundChar = input.IndexOf(searched);

		if(foundChar == -1) {
			throw new Exception("Not found");
		}
		
		int relativeValue = foundChar - currentPosition;
		return relativeValue <= 0 ? input.Length + relativeValue : relativeValue;
	}

    private static int WorkAdvanced(string input, string program) {
        int retValue = 0;
        int starting_position = 0;

        var rearranged = RearrangeProgram(CalculateDistances(input), program);

        foreach(char c in rearranged) {
            int steps = CalculateMovement(input, starting_position, c);
            retValue += steps;
            starting_position = input.IndexOf(c);
        }

        return retValue;

    }

    private static Dictionary<char, int> CalculateDistances(string sequence) {
        Dictionary<char, int> retValue = new();
        foreach(char c in sequence) {
            var indexOf = sequence.IndexOf(c);
            retValue[c] = indexOf == 0 ? sequence.Count() : indexOf;
        }
        return retValue;
    }

    private static string RearrangeProgram(Dictionary<char, int> distances, string program) {
        List<TDistances> retValue = [];
        foreach(char c in program) {
            retValue.Add(new(c, distances[c]));
        }

        var ordered = retValue.OrderByDescending(c => c.Distance).Select(c => c.Color);
        return string.Concat(ordered);
    }

    #endregion

}
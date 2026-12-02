namespace AdventOfCode_2026.Days;

internal class Day02 : Day {

    public override object Basic() {
        int result = 0;
        
        foreach (var line in _Input) {
            result = Work("roygbv", line);
            Console.WriteLine($"Result: {result}");
        }
        
        return result;
    }

    public override object Advanced() {
        int result = 0;
        
        foreach (var line in _Input) {
            result = Work("roygbv", line);
            Console.WriteLine($"Result: {result}");
        }

        return result;
    }

    #region Private

    private int Work(string input, string program) {
        int retValue = 0;
        int starting_position = 0;

        foreach(char c in program) {
            int steps = CalculateMovement(input, starting_position, c);
            retValue += steps;
            starting_position = input.IndexOf(c);
        }

        return retValue;
    }

   	static int CalculateMovement(string input, int currentPosition, char searched) {
		int foundChar = input.IndexOf(searched);

		if(foundChar == -1) {
			throw new Exception("Not found");
		}
		
		int relativeValue = foundChar - currentPosition;
		return relativeValue <= 0 ? input.Length + relativeValue : relativeValue;
	}

    #endregion

}
namespace AdventOfCode_2026.Days;

internal class Day02 : Day {

    public override object Basic() {
        foreach (var line in _Input) {
            int result = Work("roygbv", line);
            Console.WriteLine($"Result: {result}");
        }
        return 0;
    }

    public override object Advanced() {
        return 0;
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
		Console.WriteLine($"Position of {searched}: {foundChar}");

		if(foundChar == -1) {
			throw new Exception("Not found");
		}
		
		int relativeValue = foundChar - currentPosition;
		return relativeValue  < 0 ? input.Length + relativeValue : relativeValue;
	}

    #endregion

}
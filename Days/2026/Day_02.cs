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

    #region Protected

    // protected override void Parse(List<string> input) {
    //     input.ForEach(line => {
    //         var parts = line.Split(',', StringSplitOptions.RemoveEmptyEntries);
    //         Coordinate coord = new(int.Parse(parts[0]), int.Parse(parts[1]));
    //         _RedTiles.Add(coord);
    //     });
    // }

    #endregion

    #region Private

    private int Work(string input, string program) {
        int retValue = 0;
        int starting_position = 0;

        foreach(char c in program) {
            (int steps, char current) = CalculateMovement(input, starting_position, c);
            retValue += steps;
            starting_position = input.IndexOf(current);
        }

        return retValue;
    }

   	static (int, char) CalculateMovement(string input, int currentPosition, char searched) {
		int foundChar = input.IndexOf(searched);
		Console.WriteLine($"Position of {searched}: {foundChar}");

		if(foundChar == -1) {
			throw new Exception("Not found");
		}
		
		int relativeValue = foundChar - currentPosition;
		return (relativeValue  < 0 ? input.Length + relativeValue : relativeValue, input[foundChar]);
	}

    #endregion

}
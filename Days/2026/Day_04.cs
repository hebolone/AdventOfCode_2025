namespace AdventOfCode_2026.Days;

internal class Day04 : Day {

    public override object Basic() {
        int result = WorkBasic();

        
        
        return result;
    }

    public override object Advanced() {
        int result = WorkAdvanced();
        
        return result;
    }

    #region Private

    protected override void Parse(List<string> input) {
        int index = 0;
        foreach(var row in input) {
            foreach(var c in row) {

                index++;
            }
        }
    }

    private const string COLORS = "roygbv";

    private int WorkBasic() {
        int retValue = 0;

        return retValue;
    }

    private int WorkAdvanced() {
        int retValue = 0;

        return retValue;
    }

    #endregion

}
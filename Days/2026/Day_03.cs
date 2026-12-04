namespace AdventOfCode_2026.Days;

internal class Day03 : Day {

    public override object Basic() {
        int result = WorkBasic();
        
        return result;
    }

    public override object Advanced() {
        int result = WorkAdvanced();
        
        return result;
    }

    #region Private

    private record TCell(int X, int Y, char Value) {
        public int X = X;
        public int Y = Y;
        public char Value = Value;
    }

    private Board<char>? _Board = null;
    private const char ANGLE = '#'; 

     protected override void Parse(List<string> input) {
        int width = input.First().Length;
        int height = input.Count;
        _Board = new(width, height);
        int index = 0;
        foreach(var row in input) {
            foreach(var c in row) {
                _Board.SetValue(index, c);
                index++;
            }
        }
    }

    private int WorkBasic() {
        int retValue = 0;

        for(int x = 0; x < _Board?.X; x++) {
            for(int y = 0; y < _Board?.Y; y++) {
                if(_Board?[x, y] == ANGLE) {
                    //  Start to search for the next angle
                    retValue += SearchForSquareBasic(new Coordinate(x, y));
                }
            }
        }

        return retValue;
    }

    private int SearchForSquareBasic(Coordinate current) {
        int retValue = 0;

        for(int x = 1; current.X + x < _Board?.X; x++) {
            if(_Board?[current.X + x, current.Y] == ANGLE) {
                //  Start to search for the next angle
                //  Check if this is a square
                var squareSize = x;
                if(current.Y + squareSize < _Board?.Y) {
                    char angle3 = _Board![current.X, current.Y + squareSize];
                    char angle4 = _Board![current.X + x, current.Y + squareSize];

                    if(angle3 == ANGLE && angle4 == ANGLE) {
                        retValue++;
                    }

                }


            }
        }

        return retValue;
    }

    private int WorkAdvanced() {
        int retValue = 0;

        for(int x = 0; x < _Board?.X; x++) {
            for(int y = 0; y < _Board?.Y; y++) {
                if(_Board?[x, y] == ANGLE) {
                    //  Start to search for the next angle
                    retValue += SearchForSquareAdvanced(new Coordinate(x, y));
                }
            }
        }

        return retValue;
    }

        private int SearchForSquareAdvanced(Coordinate current) {
        int retValue = 0;

        for(int x = 1; current.X + x < _Board?.X; x++) {
            if(_Board?[current.X + x, current.Y] == ANGLE) {
                //  Start to search for the next angle
                //  Check if this is a square
                var squareSize = x;
                if(current.Y + squareSize < _Board?.Y) {
                    char angle3 = _Board![current.X, current.Y + squareSize];
                    char angle4 = _Board![current.X + x, current.Y + squareSize];

                    if(angle3 == ANGLE && angle4 == ANGLE) {
                        retValue++;
                    }

                }


            }
        }

        return retValue;
    }

    #endregion

}
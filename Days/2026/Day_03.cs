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
                    //retValue += SearchForSquareAdvanced(new Coordinate(x, y));
                    retValue += SearchForSquareAdvanced(new Coordinate(x, y));
                }
            }
        }

        return retValue;
    }

    private int SearchForSquareAdvanced(Coordinate current) {
        int retValue = 0;

        //  Define area to search into
        //  Definition of a square's vertices
        //  
        //  1---2
        //  |   |
        //  3---4

        for(int x = current.X + 1; x < _Board?.X; x++) {
            for(int y = 0; y <= current.Y; y++) {
                if(_Board?[x, y] == ANGLE) {
                    //  This is a possible angle, check if this is a square
                    var deltaX = x - current.X;
                    var deltaY = current.Y - y;
                    
                    //  Calculate vertice 3
                    Coordinate vertice3 = new(current.X + deltaY, current.Y + deltaX);

                    //  Calculate vertice 4
                    Coordinate vertice4 = new(current.X + deltaX + deltaY, current.Y + deltaX - deltaY);

                    if(_Board?.IsInside(vertice3) == true && _Board?.IsInside(vertice4) == true) {
                        char angle3 = _Board![vertice3.X, vertice3.Y];
                        char angle4 = _Board![vertice4.X, vertice4.Y];

                        if(angle3 == ANGLE && angle4 == ANGLE) {
                            retValue++;
                        }
                    }
                }
            }
        }

        return retValue;
    }

    #endregion

}
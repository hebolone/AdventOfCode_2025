using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading.Tasks.Dataflow;

namespace AdventOfCode_2026.Days;

internal partial class Day06 : Day {

    public override object Basic() => WorkBasic();

    public override object Advanced() {
        int bulbToSearch;
        Dictionary<int, Coordinate> positions;
        if(IsTest) {
            bulbToSearch = 7;
            positions = new() {
                [1] = new(11, 20),
                [2] = new(10, 22),
                [3] = new(12, 20)
            };
        } else {
            bulbToSearch = 2026;
            positions = new() {
                [1] = new(47, 30),
                [2] = new(29, 59),
                [3] = new(56, 35)
            };
        }
        return WorkAdvanced(bulbToSearch, positions);
    }

    #region Private

    protected override void Parse(List<string> input) {
        _Connections = [];
        foreach(var line in input) {
            int [] numbers = [.. _RegexReader.Matches(line).Select(m => int.Parse(m.Value))];
            _Connections.Add(new(numbers[0], [.. numbers[1 ..]]));
        }
    }

    private static Regex _RegexReader = new(@"\d+", RegexOptions.Compiled);
    private record TConnections(int Main, HashSet<int> Connected);
    private List<TConnections> _Connections;

    private int WorkBasic() {
        //  Build the grid
        var allBulbs = BuildAllConnections();

        //  Search for the middle lamp by reducing the grid (drop border's lines)
        while(allBulbs.Count > 1) {
            allBulbs = ReduceGrid(allBulbs);
        }

        return allBulbs.First().Key;
    }

    private int WorkAdvanced(int bulbToSearch, Dictionary<int, Coordinate> positions) {
        //  Build grid
        var allBulbs = BuildAllConnections();
        var size = Convert.ToInt32(Math.Sqrt(allBulbs.Count));
        Board<int> board = new(size, size, () => 0);

        //  Fill the grid properly
        BuildGrid(allBulbs, board);

        //  Perform first 3 bulbs orientation

        //  Search for desired lamp

        return -1;
    }

    private Dictionary<int, HashSet<int>> BuildAllConnections() {
        Dictionary<int, HashSet<int>> allBulbs = [];

        //  First round
        foreach(var connection in _Connections) {
            allBulbs[connection.Main] = connection.Connected;
        }

        //  Second round: missing connections
        foreach(var connection in _Connections) {
            foreach(var reverse in connection.Connected) {
                if(allBulbs.TryGetValue(reverse, out HashSet<int>? value)) {
                    value.Add(connection.Main);
                } else {
                    allBulbs[reverse] = [ connection.Main ];
                }
            }
        }

        return allBulbs;
    }

    private Dictionary<int, HashSet<int>> ReduceGrid(Dictionary<int, HashSet<int>> grid) {
        var IDsOnBorder = grid.Where(b => b.Value.Count < 4).Select(b => b.Key).ToList();
        
        //  Now delete all connections
        foreach(var id in IDsOnBorder) {
            grid.Remove(id);

            var ConnectionsToRemove = grid.Where(b => b.Value.Contains(id)).ToList();
            foreach(var bulb in ConnectionsToRemove) {
                bulb.Value.Remove(id);
            }
        }
        
        return grid; 
    }

    private void BuildGrid(Dictionary<int, HashSet<int>> bulbs, Board<int> board) {
        //  Select first corner
        HashSet<int> placedBulbs = [];

        int y = 0;
        for(int x = 0; x < board.X; x++) {
            //  Select bulb to place
            var ID_Bulb = 0;
            if(x == 0) {
                //  First corner
                if(y == 0) {
                    ID_Bulb = bulbs.First(b => b.Value.Count == 2).Key;
                } else {
                    //............................. check above bulb
                    var aboveBulb = board[x, y - 1];
                    ID_Bulb = bulbs.First(b => b.Value.Contains(aboveBulb) && !placedBulbs.Contains(b.Key)).Key;
                }
            } else {
                //  Check left-down position

                //  Check leftmost bulb
                var leftBulb = board[x - 1, y];
                ID_Bulb = bulbs.First(b => b.Value.Contains(leftBulb) && !placedBulbs.Contains(b.Key)).Key;
            }

            board.SetValue(x, y, ID_Bulb);
            placedBulbs.Add(ID_Bulb);
        }

    }

    // private void FillRow(Dictionary<int, HashSet<int>> bulbs, Board<int> board) {
        
    // }

    #endregion

}
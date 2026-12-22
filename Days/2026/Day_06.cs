using System.Threading.Tasks.Dataflow;

namespace AdventOfCode_2026.Days;

internal partial class Day06 : Day {

    public override object Basic() => WorkBasic();

    public override object Advanced() {
        return -1;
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
        var allBulbs = BuildGrid();

        //  Search for the middle lamp by reducing the grid (cut border's lines)
        while(allBulbs.Count > 1) {
            allBulbs = ReduceGrid(allBulbs);
        }

        return allBulbs.First().Key;
    }

    private Dictionary<int, HashSet<int>> BuildGrid() {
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
        var ids_on_border = grid.Where(b => b.Value.Count < 4).Select(b => b.Key).ToList();
        
        //  Now delete all connections
        foreach(var id in ids_on_border) {
            grid.Remove(id);
        }

        foreach(var id in ids_on_border) {
            var connections_to_remove = grid.Where(b => b.Value.Contains(id)).ToList();
            foreach(var bulb in connections_to_remove) {
                bulb.Value.Remove(id);
            }
        }
        
        return grid; 
    }

    #endregion

}
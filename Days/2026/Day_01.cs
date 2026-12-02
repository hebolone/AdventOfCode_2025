namespace AdventOfCode_2026.Days;

internal class Day01 : Day {

    public override object Basic() {
        var top3 = _Input
            .Select(l => int.Parse(l))
            .GroupBy(l => l)
            .OrderByDescending(l => l.Count())
            .Take(3)
            .Select(n => n.Key)
            .ToList();

        return top3[0] * top3[1] * top3[2];
    }

    public override object Advanced() {
        var top3 = _Input
            .Select(l => int.Parse(l))
            .GroupBy(l => l)
            .OrderBy(l => l.Count())
            .Take(3)
            .Select(n => n.Key)
            .ToList();

        return top3[0] * top3[1] * top3[2];
    }

}
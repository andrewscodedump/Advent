namespace Advent2026;

public partial class Day01 : Advent.Day
{
    public override void DoWork()
    {
        Output = Inputs.CountBy(n => int.Parse(n)).OrderBy(c => c.Value * (Part1 ? -1 : 1)).Take(3).Aggregate(1, (acc, val) => acc * val.Key);
    }
}
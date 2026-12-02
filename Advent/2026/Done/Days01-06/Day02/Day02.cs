namespace Advent2026;

public partial class Day02 : Advent.Day
{
    public override void DoWork()
    {
        int position = 0, total = 0;
        Dictionary<char, int> pattern = new() { ['r'] = 0, ['o'] = 1, ['y'] = 2, ['g'] = 3, ['b'] = 4, ['v'] = 5 };
        string program = Input;
        if (Part2) program = string.Concat(program.OrderByDescending(x => pattern[x] * 5 % 6)).ToString();
        foreach (char next in program)
        {
            int move = pattern[next] - position;
            if (move <= 0) move += 6;
            total += move;
            position = (position + move) % 6;
        }
        Output = total;
    }
}

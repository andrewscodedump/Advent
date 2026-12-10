namespace Advent2026;

public partial class Day09 : Advent.Day
{
    public override void DoWork()
    {
        PopulateMapFromInputWithBorders('□');
        var baseTimes = new Dictionary<char, long> { { '□', 0 }, { '.', 0 }, { '│', 2 }, { '─', 3 }, { '┌', 5 }, { '┐', 7 }, { '└', 11 }, { '┘', 13 } };
        //DrawMaps = true;
        DrawMap();
        ChangeMapToBoxDrawingSymbols();  // Not needed, but it makes the pictures nicer.
        ProcessForcedChoices();
        if (Part2) ProcessRemainingChoices();
        Output = SimpleMap.Keys.Sum(p => baseTimes[SimpleMap[(p.Item1, p.Item2)]] * (1 + p.Item2 + (p.Item1 * 1000)));
    }

    private List<char> GetChoices(int x, int y)
    {
        List<char> choices = [];
        byte blockFlags = 0, linkFlags = 0; // ablr;
        char val = SimpleMap[(x, y)];
        if (val != '.') return choices;
        if ("□┘└─".Contains(SimpleMap[(x, y - 1)])) blockFlags |= 8;
        if ("□┐┌─".Contains(SimpleMap[(x, y + 1)])) blockFlags |= 4;
        if ("□┘┐│".Contains(SimpleMap[(x - 1, y)])) blockFlags |= 2;
        if ("□└┌│".Contains(SimpleMap[(x + 1, y)])) blockFlags |= 1;
        if ("┐┌│".Contains(SimpleMap[(x, y - 1)])) linkFlags |= 8;
        if ("┘└│".Contains(SimpleMap[(x, y + 1)])) linkFlags |= 4;
        if ("└┌─".Contains(SimpleMap[(x - 1, y)])) linkFlags |= 2;
        if ("┘┐─".Contains(SimpleMap[(x + 1, y)])) linkFlags |= 1;
        choices.Add( (blockFlags, linkFlags) switch
        {
            (15 or 14 or 13 or 11 or 7, _) => '□',
            (12, _) or (_, 3) => '─',
            (10, _) or (_, 5) => '┌',
            (9, _) or (_, 6) => '┐',
            (5, _) or (_, 10) => '┘',
            (6, _) or (_, 9) => '└',
            (3, _) or (_, 12) => '│',
            (_, _) => ' ',
        });
        if (choices.Count == 1 && choices[0] == ' ') choices.RemoveAt(0);
        return choices;
    }

    private void ChangeMapToBoxDrawingSymbols()
    {
        foreach ((int, int) pos in SimpleMap.Keys)
            SimpleMap[pos] = SimpleMap[pos] switch
            { 'J' => '┘', 'F' => '┌', 'L' => '└', '7' => '┐', '-' => '─', '|' => '│', '#' => '□', _ => SimpleMap[pos], };
    }

    private void ProcessRemainingChoices()
    {

    }

    private void ProcessForcedChoices()
    {
        bool changesMade;
        do
        {
            //─│┌ ┐└ ┘
            changesMade = false;
            foreach ((int x, int y) in SimpleMap.Keys)
            {
                List<char> choices = GetChoices(x, y);
                if (choices.Count == 0) continue;
                changesMade = true;
                SimpleMap[(x, y)] = choices[0];
            }
            DrawMap(false, false);

        } while (changesMade);
    }
}

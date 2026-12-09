namespace Advent2026;

public partial class Day09 : Advent.Day
{
    public override void DoWork()
    {
        long time = 0;
        PopulateMapFromInputWithBorders('#', out int width, out int height);
        var baseTimes = new Dictionary<char, int> { { '|', 2 } , { '-', 3 }, { 'F', 5 }, { '7', 7 }, { 'L', 11 }, { 'J', 13 }, { '#', 0 },{ '.', 0 } };
        bool changesMade;
        DrawMaps = true;
        DrawMap();
        do
        {
            changesMade = false;
            foreach ((int x, int y) in SimpleMap.Keys)
            {
                byte blockFlags = 0, linkFlags=0; // ablr;
                char val = SimpleMap[(x, y)], newVal;
                if (val != '.') continue;
                if ("-#LJ".Contains(SimpleMap[(x, y - 1)])) blockFlags |= 8;
                if ("-#F7".Contains(SimpleMap[(x, y + 1)])) blockFlags |= 4;
                if ("|#J7".Contains(SimpleMap[(x - 1, y)])) blockFlags |= 2;
                if ("|#FL".Contains(SimpleMap[(x + 1, y)])) blockFlags |= 1;
                if ("|7F".Contains(SimpleMap[(x, y - 1)])) linkFlags |= 8;
                if ("|JL".Contains(SimpleMap[(x, y + 1)])) linkFlags |= 4;
                if ("-FL".Contains(SimpleMap[(x - 1, y)])) linkFlags |= 2;
                if ("-7J".Contains(SimpleMap[(x + 1, y)])) linkFlags |= 1;
                newVal = (blockFlags, linkFlags) switch
                {
                    (15 or 14 or 13 or 11 or 7, _) => '#',
                    (12, _)=>'-',
                    (10,_) => 'F',
                    (9,_) => '7',
                    (5,_) => 'J',
                    (6, _) => 'L',
                    (3, _) => '|',
                    (_, 12) => '|',
                    (_, 10) => 'J',
                    (_, 9) => 'L',
                    (_, 6) => '7',
                    (_, 5) => 'F',
                    (_, 3) => '-',
                    (_, _) => ' ',
                };
                if (newVal == ' ') continue;
                changesMade = true;
                SimpleMap[(x, y)] = newVal;
                //time += baseTimes[newVal] * (1 + y + (x * 1000));
            }
            DrawMap(false, false);

        } while (changesMade);
        foreach ((int x, int y) in SimpleMap.Keys)
        {
            time += baseTimes[SimpleMap[(x, y)]] * (1 + y + (x * 1000));
        }
        Output = time;
    }
}

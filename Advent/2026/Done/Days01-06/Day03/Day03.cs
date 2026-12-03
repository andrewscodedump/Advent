namespace Advent2026;

public partial class Day03 : Advent.Day
{
    public override void DoWork()
    {
        PopulateMapFromInput(out int width, out int height);
        int squares = 0;
        for (int x = 0; x < width; x++)
            for (int y = 0; y < height; y++)
            {
                if (SimpleMap[(x, y)] != '#') continue;
                for (int dx = 1; dx < width - x; dx++)
                    for (int dy = 0; dy < (Part1 ? 1 : height - y); dy++)
                    {
                        if (y + dx >= height || x + dx - dy < 0 || y + dx + dy >= height || x - dy < 0) continue;
                        if (SimpleMap[(x + dx, y + dy)] == '#' && SimpleMap[(x + dx - dy, y + dx + dy)] == '#' && SimpleMap[(x - dy, y + dx)] == '#') squares++;
                    }
            }
        Output = squares;
    }
}

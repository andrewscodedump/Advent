namespace Advent2026;

public partial class Day10 : Advent.Day
{
    public override void DoWork()
    {
        long result = 1;
        foreach (string[] map in InputBlocks)
        {
            PopulateMap(map);
            (int, int)[] robots = [.. SimpleMap.Keys.Where(k => SimpleMap[k] == '@')];
            long bestPath = 0;
            if (Part1)
                bestPath = robots.Sum(GetBestPath);
            else
                bestPath = GetBestPathBroadcast();
            result *= bestPath;
        }
        Output = result;
    }

    private long GetBestPathBroadcast()
        { return 0; }

    private long GetBestPath((int x, int y) robot)
    {
        long bestPath = long.MaxValue;
        Queue < ((int, int), int, Dictionary<(int, int), int>) > q = [];
        q.Enqueue((robot, 0, new() { { robot, 0 } }));
        do
        {
            ((int x, int y), int count, Dictionary<(int, int), int> seen) = q.Dequeue();
            foreach ((int dx, int dy) in DirectNeighbours)
            {
                (int, int) newPos = (x + dx, y + dy);
                if (seen.TryGetValue(newPos, out int oldCount) && count + 1 > oldCount) continue;
                if (SimpleMap[newPos] == '#') continue;
                if (SimpleMap[newPos] == 'S')
                {
                    bestPath = Math.Min(bestPath, count + 1);
                    continue;
                }
                Dictionary<(int, int), int> newSeen = new(seen)
                {
                    { newPos, count + 1 }
                };
                q.Enqueue((newPos, count + 1, newSeen));
            }
        }while(q.Count > 0);
        return bestPath;
    }
}

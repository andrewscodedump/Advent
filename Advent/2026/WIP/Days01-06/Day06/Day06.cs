namespace Advent2026;

public partial class Day06 : Advent.Day
{
    public override void DoWork()
    {
        List<(int, int)> pairs = [];
        Dictionary<int, int> counts = [];
        foreach (string input in Inputs)
        {
            int left = int.Parse(input.Split('-')[0]);
            List<int> rights = [.. input.Split("-")[1].Split(',').Select(r=>int.Parse(r))];

            if(!counts.TryAdd(left, rights.Count))
                counts[left] += rights.Count;
            foreach (int right in rights)
            {
                if (!counts.TryAdd(right, 1))
                    counts[right] ++;
                pairs.Add((left, right));
            }
        }

        do
        {

        List<int> candidates = [.. counts.Keys.Where(k => counts[k] == 1 || counts[k] == 2)];
        foreach(int k in candidates)
        {
            int left = k;
            counts.Remove(left);
            for(int p=pairs.Count-1; p>=0; p--)
            {
                (int l, int r) = pairs[p];
                if (l != left && r != left) continue;
                if (l == left) counts[r]--;
                if (r == left) counts[l]--;
                pairs.RemoveAt(p);
            }
        }
        }while(counts.Count > 1);
        Output = counts.Keys.First();
    }
}

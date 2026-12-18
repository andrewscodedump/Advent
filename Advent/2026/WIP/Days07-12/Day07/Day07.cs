using System.Collections.Immutable;

namespace Advent2026;

public partial class Day07 : Advent.Day
{
    public override void DoWork()
    {
        Dictionary<string, (int, int, bool)> at = [];
        Dictionary<string, List<(string, string)>> between = [];
        Dictionary<string, List<(string, int, int)>> between1 = [];
        Dictionary<string, List<(string, int, int)>> displaced = [];
        string target = (Part2 && !TestMode) ? "X" : "SHOVEL";
        foreach (string input in Inputs)
        {
            string[] bits= input.Split(' ');
            switch (bits[2])
            {
                case "at":
                    at.Add(bits[0], (int.Parse(bits[3].Split(',')[0]), int.Parse(bits[3].Split(',')[1]), false));
                    break;
                case "between":
                    if (between.TryGetValue(bits[0], out List<(string, string)> value))
                        value.Add((bits[3], bits[5]));
                    else
                        between.Add(bits[0], [(bits[3], bits[5])]);
                    break;
                default:
                    if (displaced.TryGetValue(bits[0], out List<(string, int, int)> value2))
                        value2.Add((bits[4], int.Parse(bits[2].Split(',')[0]), int.Parse(bits[2].Split(',')[1])));
                    else
                        displaced.Add(bits[0], [(bits[4], int.Parse(bits[2].Split(',')[0]), int.Parse(bits[2].Split(',')[1]))]);
                    break;
            }
        }

        do
        {
            string[] unusedKnown = [.. at.Keys.Where(k => !at[k].Item3)];
            foreach (string known in unusedKnown)
            {
                foreach (string found in displaced.Keys.Where(k => displaced[k].Any(i => i.Item1 == known)))
                {
                    for (int i = displaced[found].Count - 1; i >= 0; i--)
                    {
                        if(!at.ContainsKey(found))
                            at.Add(found, (displaced[found][i].Item2 + at[known].Item1, displaced[found][i].Item3 + at[known].Item2, false));
                        displaced[found].RemoveAt(i);
                    }
                    if (displaced[found].Count == 0)
                        displaced.Remove(found);
                }
                foreach (string found in between.Keys.Where(k => between[k].Any(i => i.Item1 == known)))
                {
                    for(int i = between[found].Count - 1; i >= 0; i--)
                    {
                        if (between[found][i].Item1 != known) continue;
                        if (between1.TryGetValue(found, out List<(string, int, int)> value))
                            value.Add((between[found][i].Item2, at[known].Item1, at[known].Item2));
                        else
                            between1.Add(found, [(between[found][i].Item2, at[known].Item1, at[known].Item2)]);
                        between[found].RemoveAt(i);
                        break;
                    }
                    if (between[found].Count == 0)
                        between.Remove(found);
                }
                foreach (string found in between.Keys.Where(k => between[k].Any(i => i.Item2 == known)))
                {
                    for (int i = between[found].Count - 1; i >= 0; i--)
                    {
                        if (between[found][i].Item2 != known) continue;
                        if (between1.TryGetValue(found, out List<(string, int, int)> value))
                            value.Add((between[found][i].Item1, at[known].Item1, at[known].Item2));
                        else
                            between1.Add(found, [(between[found][i].Item1, at[known].Item1, at[known].Item2)]);
                        between[found].RemoveAt(i);
                        break;
                    }
                    if (between[found].Count == 0)
                        between.Remove(found);
                }
                foreach (string found in between1.Keys.Where(k => between1[k].Any(i => i.Item1 == known)))
                {
                    for (int i = between1[found].Count - 1; i >= 0; i--)
                    {
                        if (between1[found][i].Item1 != known) continue;
                        at.Add(found, ((between1[found][i].Item2 + at[known].Item1) / 2, (between1[found][i].Item3 + at[known].Item2) / 2, false));
                        between1[found].RemoveAt(i);
                    }
                    if (between1[found].Count == 0)
                        between1.Remove(found);
                }
                at[known] = (at[known].Item1, at[known].Item2, true);
            }
        } while (!at.ContainsKey(target));
        Output = $"{at[target].Item1},{at[target].Item2}";
    }

}

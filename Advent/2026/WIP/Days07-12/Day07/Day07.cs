using System.Collections.Immutable;
using System.Drawing.Printing;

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
        bool changesMade = false;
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
            changesMade = false;
            string[] unusedKnown = [.. at.Keys];// .Where(k => !at[k].Item3)];
            foreach (string known in unusedKnown)
            {
                foreach (string found in displaced.Keys.Where(k => displaced[k].Any(i => i.Item1 == known)))
                {
                    changesMade = true;
                    for (int i = displaced[found].Count - 1; i >= 0; i--)
                    {
                        if(!at.ContainsKey(found))
                            at.Add(found, (displaced[found][i].Item2 + at[known].Item1, displaced[found][i].Item3 + at[known].Item2, false));
                        displaced[found].RemoveAt(i);
                    }
                    if (displaced[found].Count == 0)
                        displaced.Remove(found);
                }
                foreach (string found in displaced.Keys.Where(k => k == known))
                {
                    changesMade = true;
                    for (int i = displaced[found].Count - 1; i >= 0; i--)
                    {
                        if (!at.ContainsKey(found))
                            at.Add(displaced[found][i].Item1, (at[known].Item1 - displaced[found][i].Item2, at[known].Item2 - displaced[found][i].Item3, false));
                        displaced[found].RemoveAt(i);
                    }
                    if (displaced[found].Count == 0)
                        displaced.Remove(found);
                }
                foreach (string found in between.Keys.Where(k => between[k].Any(i => i.Item1 == known)))
                {
                    changesMade = true;
                    for (int i = between[found].Count - 1; i >= 0; i--)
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
                    changesMade = true;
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
                    changesMade = true;
                    for (int i = between1[found].Count - 1; i >= 0; i--)
                    {
                        if (between1[found][i].Item1 != known) continue;
                        at.Add(found, ((between1[found][i].Item2 + at[known].Item1) / 2, (between1[found][i].Item3 + at[known].Item2) / 2, false));
                        between1[found].RemoveAt(i);
                    }
                    if (between1[found].Count == 0)
                        between1.Remove(found);
                }
                foreach (string found in between1.Keys.Where(k => k == known))
                {
                    changesMade = true;
                    for (int i = between1[found].Count - 1; i >= 0; i--)
                    {
                        at.Add(between1[known][i].Item1, ((2 * at[known].Item1) - between1[found][i].Item2, (2 * at[known].Item2) - between1[found][i].Item3, false));
                        between1[found].RemoveAt(i);
                    }
                    if (between1[found].Count == 0)
                        between1.Remove(found);
                }
                at[known] = (at[known].Item1, at[known].Item2, true);
            }
            if (!changesMade)
            {
                // impasse hit at at:236/237/242 between:197 between1:14/13/10 displaced:232/219/215 
                PrintAt(at);
                PrintDisplaced(displaced);
                PrintBetween(between);
                PrintBetween1(between1);
            }
        } while (!at.ContainsKey(target));
        Output = $"{at[target].Item1},{at[target].Item2}";
    }

    private static void PrintAt(Dictionary<string, (int, int, bool)> d)
    {
        foreach (string k in d.Keys.Order())
        {
            Debug.WriteLine($"{k}\t{d[k].Item1}, {d[k].Item2}");
        }
    }
    private static void PrintDisplaced(Dictionary<string, List<(string, int, int)>> d)
    {
        foreach (string k in d.Keys.Order())
        {
            foreach((string n, int x, int y) in d[k])
            {
                Debug.WriteLine($"{k}\t{n}\t{x}, {y}");
            }
        }
    }
    private static void PrintBetween(Dictionary<string, List<(string, string)>> d)
    {
        foreach (string k in d.Keys.Order())
        {
            foreach ((string a, string b) in d[k])
            {
                Debug.WriteLine($"{k}\t{a}\t{b}");
            }
        }
    }
    private static void PrintBetween1(Dictionary<string, List<(string, int, int)>> d)
    {
        foreach (string k in d.Keys.Order())
        {
            foreach ((string n, int x, int y) in d[k])
            {
                Debug.WriteLine($"{k}\t{n}\t{x}, {y}");
            }
        }
    }
}

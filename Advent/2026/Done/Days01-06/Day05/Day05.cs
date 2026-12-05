namespace Advent2026;

public partial class Day05 : Advent.Day
{
    public override void DoWork()
    {
        HashSet<int> allResults = [0], newResults = [0];
        string[] buttons = Input.Split(' ');
        int presses = 0;
        do
        {
            newResults = [.. newResults.SelectMany(r => buttons.Select(b => (r, b))).Select(PressButton)];
            newResults.ExceptWith(allResults);
            if (newResults.Count == 0) break;
            allResults.UnionWith(newResults);
            presses++;
        } while (Part2 || presses < 3);

        Output = allResults.Sum();
    }

    private static int PressButton((int current, string button) action)
    {
        int newNumber = (action.button.Length, action.button[1]) switch
        {
            (3, _) => (action.current * 10) + action.button[1] - 48,
            (4, '*') => action.current * (action.button[2] - 48),
            (4, '/') => action.current / (action.button[2] - 48),
            (5, _) => int.Parse(Convert.ToString(action.current, 8)),
            (6, 'b') => action.current / 10,
            (6, _) => int.Parse(action.current.ToString().Replace(action.button[1], action.button[4])),
            (_, _) => action.current,
        };
        return newNumber / 10000 > 0 ? action.current : newNumber;
    }
}
namespace Advent2026;

public partial class Day08 : Advent.Day
{
    public override void DoWork()
    {
        string seed = Inputs[0].Split(' ')[1];
        int start = int.Parse(Inputs[1].Split(' ')[2]);
        int length = int.Parse(Inputs[2].Split(' ')[2]);
        int pointer = 0;
        do
        {
            string item = seed[pointer..((2 * pointer) + 1)];
            seed += new string([.. item.Reverse()]);
            pointer++;
        } while (seed.Length <= start + length);

        Output = seed[(start - 1)..(start + length - 1)];
    }
}

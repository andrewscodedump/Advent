namespace Advent2026;

public partial class Day11 : Advent.Day
{
    public override void DoWork()
    {
        long acc = 2026;

        if (Part1)
            foreach(string instr in Inputs) acc = ExecuteInstruction(acc, instr);
        else
        {
            /*
            Start with a list containing the desired output
            Run the instructions in reverse.
            At each stage, return the possible values that could produce any of the values in the previous list.
            */
        }
        Output = acc;
    }

    private static long ExecuteInstruction(long acc, string instr)
    {
        string[] bits = instr.Split(' ');
        if (bits.Length > 5 && bits[5] == "if")
        {
            if (bits[7] == "<" && acc >= long.Parse(bits[8])) return acc;
            if (bits[7] == ">" && acc <= long.Parse(bits[8])) return acc;
        }
        if (bits[3] == "+") return acc + long.Parse(bits[4]);
        if (bits[3] == "-") return long.Parse(bits[2]) - acc;
        return acc;
    }
}

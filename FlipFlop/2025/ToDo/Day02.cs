namespace FlipFlop2025;

public partial class Day02 : Advent.Day
{
    public override void DoWork()
    {
        int height = 0, maxHeight = 0, counter = 0, increment = 0;
        Dictionary<int, int> fibonacci = new() { [0] = 0, [1] = 1 };
        Dictionary<int, int> triangle = new() { [0] = 0, [1] = 1 };
        char prev = Inputs[0][0];

        for (int i = 0; i < Inputs[0].Length; i++)
        {
            if (Inputs[0][i] == prev && i < Inputs[0].Length - 1)
            {
                counter++;
            }
            else
            {
                if (i == Inputs[0].Length - 1)
                {
                    if (Inputs[0][i] == prev)
                        counter++;
                    else
                        height += prev == '^' ? -1 : 1;
                }
                increment = WhichPart switch
                {
                    1 => counter,
                    2 => GetTriangle(counter, triangle),
                    _ => GetFibonacci(counter, fibonacci),
                };
                height += prev == '^' ? increment : -increment;
                maxHeight = Math.Max(maxHeight, height);
                counter = 1;
                prev = Inputs[0][i];
            }
        }

        Output = maxHeight;
    }

    public static int GetFibonacci(int index, Dictionary<int, int> fibonacci)
    {
        if (!fibonacci.TryGetValue(index, out int result))
        {
            result = GetFibonacci(index - 1, fibonacci) + GetFibonacci(index - 2, fibonacci);
            fibonacci[index] = result;
        }
        return result;
    }

    public static int GetTriangle(int index, Dictionary<int, int> pascal)
    {
        if (!pascal.TryGetValue(index, out int result))
        {
            result = index * (index + 1) / 2;
            pascal[index] = result;
        }
        return result;
    }
}

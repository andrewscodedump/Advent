namespace Advent2026;

public partial class Day04 : Advent.Day
{
    public override void DoWork()
    {
        Output = Part1 ? Inputs.Sum(GetBest) : GetBest(string.Concat(Inputs));
    }

    private static int GetBest(string barcode)
    {
        int colours = barcode.Where(c => c != '?').Distinct().Count();
        if (colours == 0 || colours == 1) return 1;
        for(int i = colours; i <= barcode.Length; i++)
        {
            bool dud = false;
            char[] buckets = [.. Enumerable.Repeat('?', i)];
            for(int j = 0; j < barcode.Length; j += i)
            {
                dud = false;
                for (int k = 0; k < i; k++)
                {
                    if (j + k == barcode.Length) break;
                    if (barcode[j + k] == buckets[k] || barcode[j + k] == '?') continue;
                    if (buckets[k] == '?') buckets[k] = barcode[j + k];
                    else
                    {
                        dud = true;
                        break;
                    }
                }
                if (dud) break;
            }
            if (!dud) return i;
        }
        throw new UnreachableException();
    }

    private static int GetBestNaive(string barcode)
    {
        List<char> colours = [.. barcode.Where(c => c != '?').Distinct()];
        if (colours.Count == 0 || colours.Count == 1) return 1;
        return TryAll(barcode, colours);
    }

    private static int TryAll(string input, List<char> colours)
    {
        for (int i = colours.Count; i <= input.Length; i++)
            if (GetCombos(colours, i, input.Length).Any(c => Compare(c, input))) return i;
        return 0; //Should never get here?
    }

    private static List<string> GetCombos(List<char> colours, int comboLen, int totalLen)
    {
        List<string> output = [""];
        int c = 0;
        do
        {
            c++;
            for (int i = output.Count - 1; i >= 0; i--)
            {
                for (int j = 0; j < colours.Count; j++)
                {
                    string candidate = output[i] + colours[j];
                    if (c < comboLen)
                        output.Add(candidate);
                    else if  (candidate.Distinct().Count() == colours.Count)
                        output.Add(string.Concat(candidate.Repeat((int)Math.Ceiling((double)totalLen / comboLen))));
                }
                output.RemoveAt(i);
            }
        } while (c < comboLen);
        return output;
    }

    private static bool Compare(string generated, string input)
    {
        if (generated.Length != input.Length) generated = string.Concat(generated.Take(input.Length));
        if(generated == input) return true;
        for(int i = 0; i < input.Length; i++)
        {
            if (generated[i] != input[i] && input[i] != '?') return false; 
        }
        return true;
    }
}

using System.Collections.Immutable;

namespace Advent2026;

public partial class Day07 : Advent.Day
{
    public override void DoWork()
    {
        Dictionary<string, Item > items= [];
        foreach (string input in Inputs)
        {
            string[] bits= input.Split(' ');
            switch (bits[2])
            {
                case "at":
                    if (items.TryGetValue(bits[0], out Item value))
                        value.Location = (int.Parse(bits[3].Split(',')[0]), int.Parse(bits[3].Split(',')[0]));
                    else
                        items.Add(bits[0], new((int.Parse(bits[3].Split(',')[0]), int.Parse(bits[3].Split(',')[0]))));
                    break;
                case "between":
                    if (items.TryGetValue(bits[0], out value))
                    {
                        value.Relative1 = bits[3];
                        value.Relative2 = bits[5];
                    }
                    else
                        items.Add(bits[0], new(bits[3], bits[5]));
                    if(items.TryGetValue(bits[3],out value))
                    {
                        value.UsedIn.Add(bits[0]);
                    }
                    else
                    {
                        List<string> usedIn = [bits[0]];
                        items.Add(bits[3], new(usedIn));
                    }
                    if (items.TryGetValue(bits[5], out value))
                    {
                        value.UsedIn.Add(bits[0]);
                    }
                    else
                    {
                        List<string> usedIn = [bits[0]];
                        items.Add(bits[5], new(usedIn));
                    }
                    break;
                default:
                    if (items.TryGetValue(bits[0], out value))
                    {
                        value.LocationType = "from";
                        value.Displacement = (int.Parse(bits[2].Split(',')[0]), int.Parse(bits[2].Split(',')[0]));
                        value.Relative1 = bits[4];
                    }
                    else
                        items.Add(bits[0], new((int.Parse(bits[2].Split(',')[0]), int.Parse(bits[2].Split(',')[0])), bits[4]));
                    if (items.TryGetValue(bits[4], out value))
                    {
                        value.UsedIn.Add(bits[0]);
                    }
                    else
                    {
                        List<string> usedIn = [bits[0]];
                        items.Add(bits[4], new(usedIn));
                    }

                    break;
            }
        }

        do
        {
            foreach (KeyValuePair<string, Item> kvp in items.Where(p => p.Value.LocationType == "at" && !p.Value.SubstitutionDone))
            {

            }
        } while (items["SHOVEL"].Location == (0, 0));
        Output = items["shovel"].Location;
    }

    private class Item
    {
        public Item(List<string> usedIn)
        {
            UsedIn = usedIn;
        }
        public Item((int,int) location)
        {
            LocationType = "at";
            Location = location;
        }
        public Item(string relative1, string relative2)
        {
            LocationType = "between";
            Relative1 = relative1;
            Relative2 = relative2;
        }
        public Item((int, int) displacement, string from)
        {
            LocationType = "from";
            Displacement=displacement;
            Relative1 = from;
        }
        public (int, int) Location { get; set; }
        public string LocationType { get; set; }
        public string Relative1 { get; set; }
        public (int, int) Known1 { get; set; }
        public string Relative2 { get; set; }
        public (int, int) Known2 { get; set; }
        public (int, int) Displacement { get; set; }
        public bool SubstitutionDone { get; set; }
        public List<string> UsedIn { get; set; } = [];
    }
}

using System;
using System.Collections.Generic;
using System.Linq;

namespace ListNumsActions
{
    class Program
    {
        static void Main(string[] args)
        {
            
            var line = Console.ReadLine();
            var nums = new List<int>();
            if (!string.IsNullOrWhiteSpace(line))
            {
                nums = line.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries)
                           .Select(s => int.Parse(s))
                           .ToList();
            }

            while (true)
            {
                var cmdLine = Console.ReadLine();
                if (cmdLine == null) break;

                cmdLine = cmdLine.Trim();
                if (string.Equals(cmdLine, "finish", StringComparison.OrdinalIgnoreCase))
                    break;

                if (string.IsNullOrWhiteSpace(cmdLine))
                    continue;

                var parts = cmdLine.Split(new[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
                var cmd = parts[0].ToLowerInvariant();

                try
                {
                    switch (cmd)
                    {
                        case "print":
                            PrintList(nums);
                            break;

                        case "ins":
                            
                            if (parts.Length >= 3 &&
                                int.TryParse(parts[1], out int insIndex) &&
                                int.TryParse(parts[2], out int insElem))
                            {
                                if (insIndex < 0) insIndex = 0;
                                if (insIndex > nums.Count) insIndex = nums.Count;
                                nums.Insert(insIndex, insElem);
                            }
                            break;

                        case "del":
                           
                            if (parts.Length >= 2 && int.TryParse(parts[1], out int delElem))
                            {
                                nums.Remove(delElem); 
                            }
                            break;

                        case "contains":
                            
                            if (parts.Length >= 2 && int.TryParse(parts[1], out int cElem))
                            {
                                Console.WriteLine(nums.Contains(cElem) ? "Yes" : "No");
                            }
                            break;

                        case "remove":
                           
                            if (parts.Length >= 2 && int.TryParse(parts[1], out int remIndex))
                            {
                                if (remIndex >= 0 && remIndex < nums.Count)
                                    nums.RemoveAt(remIndex);
                                
                            }
                            break;

                        case "add":
                           
                            if (parts.Length >= 3 &&
                                int.TryParse(parts[1], out int a1) &&
                                int.TryParse(parts[2], out int a2))
                            {
                                nums.Add(a1 + a2);
                            }
                            break;

                        case "countl":
                           
                            if (parts.Length >= 2 && int.TryParse(parts[1], out int cl))
                            {
                                int countGreater = nums.Count(x => x > cl);
                                Console.WriteLine(countGreater);
                            }
                            break;

                        case "countodds":
                            {
                                int countOdds = nums.Count(x => Math.Abs(x) % 2 == 1);
                                Console.WriteLine($"CountOdds={countOdds}");
                            }
                            break;

                        case "countevens":
                            {
                                int countEvens = nums.Count(x => x % 2 == 0);
                                Console.WriteLine($"CountEvens={countEvens}");
                            }
                            break;

                        case "sumall":
                            {
                                long sum = nums.Sum(x => (long)x);
                                Console.WriteLine(sum);
                            }
                            break;

                        default:
                            
                            break;
                    }
                }
                catch
                {
                    
                }
            }
        }

        static void PrintList(List<int> nums)
        {
            if (nums.Count == 0)
            {
                Console.WriteLine();
                return;
            }

            Console.WriteLine(string.Join(" ", nums));
        }
    }
}

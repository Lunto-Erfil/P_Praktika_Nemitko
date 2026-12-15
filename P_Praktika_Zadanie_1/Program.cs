using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace P_Praktika
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Задание 1");
            Task1.Solve();

            Console.WriteLine("Задание 2");
            Task2.Solve();

            Console.WriteLine("Задание 3");
            Task3.Solve();

            Console.WriteLine("Задание 4");
            Task4.Solve();
        }
    }

    public class Task1
    {
        public static void Solve()
        {
            string[] input = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            var groups = new Dictionary<int, List<string>>();
            foreach (var numStr in input)
            {
                int product = 1;
                foreach (char c in numStr)
                {
                    product *= (c - '0');
                }
                if (!groups.ContainsKey(product))
                {
                    groups[product] = new List<string>();
                }
                groups[product].Add(numStr);
            }
            var bestGroup = groups.Values.OrderByDescending(g => g.Count).First();
            Console.WriteLine($"{bestGroup.Count} {string.Join(" ", bestGroup)}");
        }
    }
}
public class Task2
{
    public static void Solve()
    {
        string input = Console.ReadLine();
        if (string.IsNullOrWhiteSpace(input)) return;
        string[] tokens = input.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        Stack<double> stack = new Stack<double>();
        try
        {
            foreach (var token in tokens)
            {
                if (double.TryParse(token, NumberStyles.Any, CultureInfo.InvariantCulture, out double number))
                {
                    stack.Push(number);
                }
                else
                {
                    if (stack.Count < 2) throw new Exception("888");
                    double right = stack.Pop();
                    double left = stack.Pop();
                    switch (token)
                    {
                        case "+": stack.Push(left + right); break;
                        case "-": stack.Push(left - right); break;
                        case "*": stack.Push(left * right); break;
                        case "/":
                            if (right == 0) throw new DivideByZeroException();
                            stack.Push(left / right);
                            break;
                        case "^": stack.Push(Math.Pow(left, right)); break;
                        default: throw new Exception("Неизвестный оператор");
                    }
                }
            }
            if (stack.Count == 1)
            {
                Console.WriteLine(stack.Pop().ToString(CultureInfo.InvariantCulture));
            }
            else
            {
                Console.WriteLine("NULL");
            }
        }
        catch
        {
            Console.WriteLine("NULL");
        }
    }
}

public class Task3
{
    public static void Solve()
    {
        string s = Console.ReadLine();
        string l = Console.ReadLine();

        var sortedS = new string(s.OrderBy(c => c).ToArray());
        var sortedL = new string(l.OrderBy(c => c).ToArray());

        if (sortedS == sortedL)
        {
            Console.WriteLine("YES");
        }
        else
        {
            Console.WriteLine("NO");
        }
    }
}

public class Task4
{
    public static void Solve()
    {
        string[] dims = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int m = int.Parse(dims[0]);
        int n = int.Parse(dims[1]);

        int[,] maze = new int[m, n];
        for (int i = 0; i < m; i++)
        {
            string[] row = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            for (int j = 0; j < n; j++)
            {
                maze[i, j] = int.Parse(row[j]);
            }
        }
        string[] startInput = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int startX = int.Parse(startInput[0]);
        int startY = int.Parse(startInput[1]);

        string[] endInput = Console.ReadLine().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
        int endX = int.Parse(endInput[0]);
        int endY = int.Parse(endInput[1]);

        Queue<(int x, int y)> queue = new Queue<(int x, int y)>();
        bool[,] visited = new bool[m, n];
        (int x, int y)[,] parent = new (int x, int y)[m, n];

        queue.Enqueue((startX, startY));
        visited[startX, startY] = true;

        int[] dx = { -1, 1, 0, 0 };
        int[] dy = { 0, 0, -1, 1 };
        bool found = false;

        while (queue.Count > 0)
        {
            var current = queue.Dequeue();

            if (current.x == endX && current.y == endY)
            {
                found = true;
                break;
            }

            for (int i = 0; i < 4; i++)
            {
                int nx = current.x + dx[i];
                int ny = current.y + dy[i];

                if (nx >= 0 && nx < m && ny >= 0 && ny < n &&
                    maze[nx, ny] == 0 && !visited[nx, ny])
                {
                    visited[nx, ny] = true;
                    parent[nx, ny] = current;
                    queue.Enqueue((nx, ny));
                }
            }
        }
        if (!found)
        {
            Console.WriteLine("None");
        }
        else
        {
            List<(int x, int y)> path = new List<(int x, int y)>();
            int cx = endX, cy = endY;

            while (cx != startX || cy != startY)
            {
                path.Add((cx, cy));
                var p = parent[cx, cy];
                cx = p.x;
                cy = p.y;
            }
            path.Add((startX, startY));
            path.Reverse();
            foreach (var step in path)
            {
                Console.WriteLine($"({step.x},{step.y})");
            }
        }
    }
}
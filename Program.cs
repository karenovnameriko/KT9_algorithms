using System;
using System.Collections.Generic;

class Program
{
    const long MOD = 1_000_000_007;
    const long NEG_INF = long.MinValue / 4;

    static void Main()
    {
        Task1();
        Task2();
        Task3();
        Task4();
        Task5();
        Task6();
    }

    // Задача 1. Palindrome Partitioning:
    // DP находит минимальное количество палиндромных частей строки.
    static void Task1()
    {
        string s = "abacdc";
        int n = s.Length;

        bool[,] palindrome = new bool[n, n];

        for (int i = n - 1; i >= 0; i--)
        {
            for (int j = i; j < n; j++)
            {
                palindrome[i, j] = s[i] == s[j] &&
                    (j - i < 2 || palindrome[i + 1, j - 1]);
            }
        }

        int[] dp = new int[n + 1];
        Array.Fill(dp, int.MaxValue);
        dp[0] = 0;

        for (int i = 1; i <= n; i++)
        {
            for (int j = 0; j < i; j++)
            {
                if (palindrome[j, i - 1])
                    dp[i] = Math.Min(dp[i], dp[j] + 1);
            }
        }

        Console.WriteLine("Задача 1: " + dp[n]);
    }

    // Задача 2. Grid DP:
    // количество путей складывается из путей сверху и слева.
    static void Task2()
    {
        string[] grid =
        {
            "...",
            ".#.",
            "..."
        };

        int n = grid.Length;
        int m = grid[0].Length;

        long[,] dp = new long[n, m];
        dp[0, 0] = grid[0][0] == '.' ? 1 : 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (grid[i][j] == '#')
                {
                    dp[i, j] = 0;
                    continue;
                }

                if (i > 0)
                    dp[i, j] = (dp[i, j] + dp[i - 1, j]) % MOD;

                if (j > 0)
                    dp[i, j] = (dp[i, j] + dp[i, j - 1]) % MOD;
            }
        }

        Console.WriteLine("Задача 2: " + dp[n - 1, m - 1]);
    }

    // Задача 3. Tree DP:
    // для каждой вершины сравниваем выбор самой вершины
    // с суммой лучших значений её детей.
    static void Task3()
    {
        int n = 5;

        long[] value = { 0, 5, 1, 4, 10, 6 };

        List<int>[] graph = CreateTree(n);

        AddEdge(graph, 1, 2);
        AddEdge(graph, 1, 3);
        AddEdge(graph, 3, 4);
        AddEdge(graph, 3, 5);

        int[] parent = new int[n + 1];
        List<int> order = new List<int>();

        Stack<int> stack = new Stack<int>();
        stack.Push(1);
        parent[1] = -1;

        while (stack.Count > 0)
        {
            int v = stack.Pop();
            order.Add(v);

            foreach (int to in graph[v])
            {
                if (to == parent[v])
                    continue;

                parent[to] = v;
                stack.Push(to);
            }
        }

        long[] take = new long[n + 1];
        long[] skip = new long[n + 1];

        for (int i = order.Count - 1; i >= 0; i--)
        {
            int v = order[i];

            take[v] = value[v];
            skip[v] = 0;

            foreach (int to in graph[v])
            {
                if (to == parent[v])
                    continue;

                take[v] += skip[to];
                skip[v] += Math.Max(take[to], skip[to]);
            }
        }

        Console.WriteLine(
            "Задача 3: " + Math.Max(take[1], skip[1])
        );
    }

    // Задача 4. Interval DP + Knuth Optimization:
    // оптимизация Кнута уменьшает сложность с O(n^3) до O(n^2).
    static void Task4()
    {
        long[] a = { 4, 3, 2, 6 };
        int n = a.Length;

        long[] prefix = new long[n + 1];

        for (int i = 0; i < n; i++)
            prefix[i + 1] = prefix[i] + a[i];

        long[,] dp = new long[n, n];
        int[,] opt = new int[n, n];

        for (int i = 0; i < n; i++)
            opt[i, i] = i;

        for (int len = 2; len <= n; len++)
        {
            for (int i = 0; i + len <= n; i++)
            {
                int j = i + len - 1;

                dp[i, j] = long.MaxValue;

                int left = opt[i, j - 1];
                int right = Math.Min(j - 1, opt[i + 1, j]);

                long sum = prefix[j + 1] - prefix[i];

                for (int k = left; k <= right; k++)
                {
                    long cost = dp[i, k] +
                                dp[k + 1, j] +
                                sum;

                    if (cost < dp[i, j])
                    {
                        dp[i, j] = cost;
                        opt[i, j] = k;
                    }
                }
            }
        }

        Console.WriteLine("Задача 4: " + dp[0, n - 1]);
    }

    // Задача 5. Grid DP с дополнительным состоянием:
    // dp[i,j,u] — максимальная сумма с использованием u экранов.
    static void Task5()
    {
        long[,] a =
        {
            { -1,  2, -3 },
            {  4, -5,  6 },
            { -7,  8,  9 }
        };

        int n = 3;
        int m = 3;
        int k = 1;

        long[,,] dp = new long[n, m, k + 1];

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                for (int u = 0; u <= k; u++)
                    dp[i, j, u] = NEG_INF;
            }
        }

        dp[0, 0, 0] = a[0, 0];

        if (a[0, 0] < 0 && k > 0)
            dp[0, 0, 1] = 0;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < m; j++)
            {
                if (i == 0 && j == 0)
                    continue;

                for (int u = 0; u <= k; u++)
                {
                    long previous = NEG_INF;

                    if (i > 0)
                        previous = Math.Max(previous, dp[i - 1, j, u]);

                    if (j > 0)
                        previous = Math.Max(previous, dp[i, j - 1, u]);

                    if (previous != NEG_INF)
                        dp[i, j, u] = previous + a[i, j];

                    if (u > 0 && a[i, j] < 0)
                    {
                        long shielded = NEG_INF;

                        if (i > 0)
                            shielded = Math.Max(
                                shielded, dp[i - 1, j, u - 1]
                            );

                        if (j > 0)
                            shielded = Math.Max(
                                shielded, dp[i, j - 1, u - 1]
                            );

                        dp[i, j, u] = Math.Max(
                            dp[i, j, u], shielded
                        );
                    }
                }
            }
        }

        long answer = NEG_INF;

        for (int u = 0; u <= k; u++)
            answer = Math.Max(answer, dp[n - 1, m - 1, u]);

        Console.WriteLine("Задача 5: " + answer);
    }

    // Задача 6. Tree DP:
    // dp[v][size] — максимальная сумма связного набора
    // из size вершин, содержащего вершину v.
    static void Task6()
    {
        int n = 5;
        int k = 3;

        long[] value = { 0, 5, -2, 4, 10, 3 };

        List<int>[] graph = CreateTree(n);

        AddEdge(graph, 1, 2);
        AddEdge(graph, 1, 3);
        AddEdge(graph, 3, 4);
        AddEdge(graph, 3, 5);

        long[,] dp = new long[n + 1, k + 1];

        for (int i = 0; i <= n; i++)
        {
            for (int j = 0; j <= k; j++)
                dp[i, j] = NEG_INF;
        }

        int[] parent = new int[n + 1];
        List<int> order = new List<int>();

        Stack<int> stack = new Stack<int>();
        stack.Push(1);
        parent[1] = -1;

        while (stack.Count > 0)
        {
            int v = stack.Pop();
            order.Add(v);

            foreach (int to in graph[v])
            {
                if (to == parent[v])
                    continue;

                parent[to] = v;
                stack.Push(to);
            }
        }

        int[] subtreeSize = new int[n + 1];

        for (int i = order.Count - 1; i >= 0; i--)
        {
            int v = order[i];

            dp[v, 1] = value[v];
            subtreeSize[v] = 1;

            foreach (int to in graph[v])
            {
                if (to == parent[v])
                    continue;

                long[] next = new long[k + 1];

                Array.Fill(next, NEG_INF);

                for (int size = 1; size <= Math.Min(k, subtreeSize[v]); size++)
                    next[size] = dp[v, size];

                for (int x = 1; x <= Math.Min(k, subtreeSize[v]); x++)
                {
                    if (dp[v, x] == NEG_INF)
                        continue;

                    for (int y = 1;
                         y <= Math.Min(k - x, subtreeSize[to]);
                         y++)
                    {
                        if (dp[to, y] == NEG_INF)
                            continue;

                        next[x + y] = Math.Max(
                            next[x + y],
                            dp[v, x] + dp[to, y]
                        );
                    }
                }

                for (int size = 1; size <= k; size++)
                    dp[v, size] = next[size];

                subtreeSize[v] += subtreeSize[to];
            }
        }

        long answer = NEG_INF;

        for (int v = 1; v <= n; v++)
            answer = Math.Max(answer, dp[v, k]);

        Console.WriteLine("Задача 6: " + answer);
    }

    static List<int>[] CreateTree(int n)
    {
        List<int>[] graph = new List<int>[n + 1];

        for (int i = 0; i <= n; i++)
            graph[i] = new List<int>();

        return graph;
    }

    static void AddEdge(List<int>[] graph, int u, int v)
    {
        graph[u].Add(v);
        graph[v].Add(u);
    }
}

# Algorithms and Graphs

This file contains 10 challenge specifications. Implement each challenge in C# and add automated tests.

## P21. Dijkstra with Path Reconstruction

**Problem statement:** Find shortest paths from one source in a weighted directed graph with non-negative weights. Return distances and actual paths.

**Important test cases and edge cases:** Test disconnected nodes, zero-weight edges, parallel edges, and reject negative weights.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P22. Bellman-Ford and Negative Cycles

**Problem statement:** Compute single-source shortest paths when negative edges exist and report reachable negative cycles.

**Important test cases and edge cases:** Test unreachable negative cycles, negative self-loops, and disconnected vertices.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P23. Topological Sort

**Problem statement:** Return a valid topological order of a directed acyclic graph, or report a cycle.

**Important test cases and edge cases:** Test multiple valid orders, disconnected graph, self-loop, and empty graph.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P24. Critical Connections

**Problem statement:** Find all bridges in an undirected graph using Tarjan discovery and low-link values.

**Important test cases and edge cases:** Test chain, cycle, disconnected components, and parallel edges.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P25. Strongly Connected Components

**Problem statement:** Find and list strongly connected components using Kosaraju's or Tarjan's algorithm.

**Important test cases and edge cases:** Test isolated vertices, one large component, DAG input, and multiple components.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P26. A* Grid Pathfinding

**Problem statement:** Find a shortest path through a blocked grid using A* with Manhattan heuristic and four-direction movement.

**Important test cases and edge cases:** Test blocked start/end, unreachable goal, equal-cost paths, and start equals goal.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P27. 0/1 Knapsack with Selected Items

**Problem statement:** Return maximum value and chosen item indices under a weight capacity. Explain the DP state and reconstruction.

**Important test cases and edge cases:** Test zero capacity, zero-weight items, duplicate weights, and impossible/empty cases.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P28. Coin Change — Minimum and Count

**Problem statement:** Compute minimum coins for an amount and number of combinations using unlimited coin denominations.

**Important test cases and edge cases:** Test amount zero, unreachable amount, duplicate denominations, and denomination one.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P29. N-Queens

**Problem statement:** Generate all valid N-Queens boards using backtracking and report the number of solutions.

**Important test cases and edge cases:** Test N=1, N=2/3, N=4, and larger N performance.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P30. Sudoku Solver

**Problem statement:** Validate and solve a 9×9 Sudoku using backtracking with constraint propagation; distinguish invalid from unsolvable input.

**Important test cases and edge cases:** Test already solved board, duplicate givens, multiple-solution policy, and unsolvable board.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

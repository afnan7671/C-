# Data Structures

This file contains 10 challenge specifications. Implement each challenge in C# and add automated tests.

## P11. LRU Cache

**Problem statement:** Implement a generic least-recently-used cache with O(1) average Get and Put using a dictionary and doubly linked list. Capacity must be configurable.

**Important test cases and edge cases:** Test capacity one, update existing key, eviction order, missing keys, and invalid capacity.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P12. Min Stack

**Problem statement:** Design a stack supporting Push, Pop, Top, and GetMin in O(1) time.

**Important test cases and edge cases:** Test duplicate minimum values, empty-stack behavior, and minimum changes after pop.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P13. Median from Data Stream

**Problem statement:** Support Add and Median operations for an unbounded stream using two heaps.

**Important test cases and edge cases:** Test odd/even counts, negative values, duplicates, and sorted/reverse-sorted streams.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P14. Trie with Autocomplete

**Problem statement:** Implement insert, exact search, prefix search, and top-k suggestions from a trie.

**Important test cases and edge cases:** Test shared prefixes, duplicate words, case rules, empty prefix, and absent prefix.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P15. Disjoint Set Union

**Problem statement:** Implement union-find with path compression and union by rank/size; report connected component count.

**Important test cases and edge cases:** Test repeated unions, disconnected nodes, self-union, and invalid node indices.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P16. Binary Search Tree Iterator

**Problem statement:** Implement an iterator yielding BST values in ascending order using O(h) auxiliary space.

**Important test cases and edge cases:** Test empty tree, skewed tree, duplicates policy, and repeated HasNext calls.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P17. Clone an Undirected Graph

**Problem statement:** Deep-copy a graph with cycles and shared neighbours while preserving node values and edges.

**Important test cases and edge cases:** Test isolated node, self-loop, duplicate edge policy, and disconnected input policy.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P18. Top K Frequent Stream

**Problem statement:** Maintain the k most frequent values seen in a stream with a documented deterministic tie-breaker.

**Important test cases and edge cases:** Test changing frequencies, ties, k larger than distinct count, and empty stream.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P19. Circular Deque

**Problem statement:** Build a resizable circular deque with insertion/removal at both ends and O(1) amortized operations.

**Important test cases and edge cases:** Test wraparound, growth, shrink policy, capacity one, and operations on empty deque.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P20. Generic Hash Map

**Problem statement:** Implement a hash map with collision handling, resizing, key equality, and expected O(1) operations.

**Important test cases and edge cases:** Test collisions, null-key policy, overwriting, removal, and custom equality comparers.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

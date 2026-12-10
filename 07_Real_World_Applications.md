# Real-World Application Projects

This file contains 10 challenge specifications. Implement each challenge in C# and add automated tests.

## P61. Console Banking Application

**Problem statement:** Build a menu-driven banking application with accounts, simulated authentication, transfers, transaction history, and persistent storage.

**Important test cases and edge cases:** Test invalid input, concurrent balance changes, failed transfer rollback, and persistence after restart.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P62. Student Result Management

**Problem statement:** Create student/course records, marks validation, grade calculation, report generation, and CSV export.

**Important test cases and edge cases:** Test boundary marks, missing subjects, duplicate student IDs, and empty class.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P63. Hospital Appointment Manager

**Problem statement:** Manage doctors, patients, available slots, appointment booking, rescheduling, and cancellation.

**Important test cases and edge cases:** Test overlapping appointments, unavailable doctor, invalid slot, and simultaneous booking.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P64. Job Portal Core

**Problem statement:** Build a domain model for job seekers, employers, vacancies, applications, and application-state transitions.

**Important test cases and edge cases:** Test duplicate applications, closed vacancies, invalid transitions, and role authorization.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P65. E-Commerce Order Engine

**Problem statement:** Implement cart pricing, discounts, tax, stock reservation, order placement, and cancellation.

**Important test cases and edge cases:** Test discount stacking policy, stock race conditions, rounding, and payment failure rollback.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P66. Expense Tracker and Reports

**Problem statement:** Build an expense tracker with categories, budgets, date-range reporting, and CSV export.

**Important test cases and edge cases:** Test timezone boundaries, refunds, budget overflow, and invalid categories.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P67. File Integrity Monitor

**Problem statement:** Monitor a directory and calculate cryptographic hashes to report created, modified, and deleted files.

**Important test cases and edge cases:** Test renamed files, duplicate content, inaccessible paths, and large files.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P68. Log Analyzer

**Problem statement:** Parse large log files efficiently and produce error counts grouped by severity, time window, and source.

**Important test cases and edge cases:** Test malformed lines, mixed timestamp formats, huge files, and streaming memory use.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P69. URL Shortener Service

**Problem statement:** Design a URL-shortening service with collision-safe codes, expiration, redirect statistics, and validation.

**Important test cases and edge cases:** Test duplicate long URLs, collisions, expired links, malformed URLs, and concurrent creation.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

---

## P70. TCP Chat Server and Client

**Problem statement:** Build a TCP chat server and client supporting multiple users, message framing, private messages, and graceful disconnects.

**Important test cases and edge cases:** Test simultaneous clients, partial network reads, dropped connections, and oversized messages.

**Expected engineering practice:** Provide a clear C# implementation, explain the approach, analyze complexity where relevant, and add automated tests. Do not rely only on sample input.

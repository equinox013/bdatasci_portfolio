# BankingSystem-v4 — Full Banking Application
> The architectural capstone of SIT232 — a menu-driven banking system with polymorphic transactions, rollback, and regex-validated input.

## The Problem

A single BankAccount class from 2.2P must grow into a fully functional banking application supporting seven operations, transaction history, and rollback. Each version of the system adds complexity on top of the previous; version 4 is the point at which every major OOP concept from the unit is applied simultaneously. The design challenge is ensuring the architecture remains extensible without requiring modifications to existing code as new transaction types are added.

## Methodology

**Menu system** supports seven operations: Withdraw, Deposit, Transfer, Print, AddAccount, PrintHistory, Quit. Each banking operation is modelled as a `Transaction` object — `WithdrawTransaction`, `DepositTransaction`, and `TransferTransaction` derive from a `Transaction` base class, each implementing their own `Execute()` and `Rollback()` methods. This enables uniform handling via base class references and rollback without switch statements or type checks. Each account maintains a `List<Transaction>` history; rollback traverses this list in reverse calling each transaction's own undo logic — new transaction types require no changes to the rollback mechanism. Account name input is validated against a `Regex` pattern before account creation. Withdrawal and transfer operations throw domain exceptions for insufficient funds or invalid accounts; the main loop catches and presents these as user-facing error messages.

## Results / Output

An interactive console application. The user navigates the menu, performs banking operations, and prints transaction history per account. Invalid operations — overdraft, invalid name format, nonexistent account — produce clear error messages without crashing.

## Key Takeaway

Every OOP concept from SIT232 applied simultaneously in one codebase — polymorphic transaction design, encapsulated rollback, regex input validation, exception-based error flow, and incremental architecture built across a trimester.

## Files

```
BankingSystem-v4/
└── (C# source files — Account, Transaction hierarchy, BankingSystem menu controller, Program.cs)
```

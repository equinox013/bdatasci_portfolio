# 2.2P — Banking Application: Base Class Design
> The foundation of a banking system — a BankAccount class with immutable name, controlled balance mutation, and defensive method contracts.

## The Problem

A banking domain model must enforce real-world constraints in code: account names do not change, balances cannot go negative through normal operations, and all mutations must go through legitimate banking operations. Every architectural decision made at this stage either holds up or requires rework in more complex iterations.

## Methodology

**Core class:** `BankAccount`

The `Name` property is getter-only — set in the constructor, never mutable after creation. `Balance` is a private field; all mutations route through `Deposit(double amount)` (validates positive amount before adding) and `Withdraw(double amount)` (validates positive amount and sufficient funds before subtracting). A `Print()` method provides formatted output of account holder name and current balance. Input validation is applied before state mutation throughout.

## Results / Output

Console program creating accounts, performing deposits and withdrawals including invalid operations to verify rejection, and printing account states after each operation.

## Key Takeaway

Demonstrates read-only property patterns, defensive method contracts, and domain modelling — translating real-world constraints (name immutability, non-negative balance) directly into class design. This class is the foundation extended in BankingSystem v4.

## Files

```
BankingApplication-2.2P/
└── (C# source files — BankAccount class and console test program)
```

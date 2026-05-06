# 2.1P — Car Class: Encapsulation
> Encapsulation done correctly — a Car class that protects its internal state and exposes only what callers need.

## The Problem

Encapsulation is the most fundamental OOP principle and the most frequently violated. This assessment models a Car with fuel consumption and running costs — a domain simple enough to focus entirely on getting encapsulation right: what the class exposes, what it protects, and how state changes are controlled.

## Methodology

**Core class:** `Car`

Private fields track fuel level (litres), total distance travelled (km), and total fuel consumed (litres). The public interface exposes a constructor, `Drive(double km)`, `Refuel(double litres)`, `GetFuelCost()`, and read-only properties for current fuel level and mileage. The fuel cost rate ($1.85/L) is a private constant — not a magic number in calling code. `Drive()` validates fuel availability before mutating state, making it impossible to reach a negative fuel level through the public API.

## Results / Output

Console program demonstrating a Car object through construction, drive cycles, refuel, drive to fuel exhaustion, and cost reporting. Each operation prints the resulting state for verification.

## Key Takeaway

Demonstrates encapsulation and invariant protection: internal state is unreachable by callers, mutation occurs only through defined methods, and the class enforces that it cannot enter an invalid state via its public API.

## Files

```
Car-2.1P/
└── (C# source files — Car class definition and console test program)
```

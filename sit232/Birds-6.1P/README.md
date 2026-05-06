# 6.1P — Bird Class Hierarchy: Runtime Polymorphism
> The same method call, three different outcomes — a Bird hierarchy demonstrating virtual dispatch and Liskov substitution.

## The Problem

Polymorphism is the mechanism that makes object-oriented code extensible without modification. The same `Fly()` call must produce different behaviour depending on the runtime type of the object. This requires the base class to declare that behaviour is overridable, and derived classes to each provide their own implementation — while remaining interchangeable anywhere a `Bird` reference is expected.

## Methodology

**Class hierarchy:** `Bird` base class with a `virtual Fly()` method, `Name` property, and shared behaviour. `Penguin : Bird` overrides `Fly()` to reflect that it cannot fly. `Duck : Bird` overrides `Fly()` with duck-specific behaviour and adds properties beyond the base contract. The standard polymorphism demonstration iterates a `Bird[]` array containing all three types and calls `b.Fly()` on each — runtime dispatch resolves to the correct subclass implementation, not the reference type. `virtual` on the base class method enables override; `override` on derived classes ensures runtime binding.

## Results / Output

Console output showing each bird's `Fly()` result — three different outputs from a single method call on a `Bird` reference — confirming that runtime dispatch resolves correctly for each subtype.

## Key Takeaway

Demonstrates virtual dispatch, inheritance for extension (derived classes add new capabilities rather than only overriding), and Liskov substitution in practice — all three bird types are used wherever `Bird` is expected with correct behavioural results.

## Files

```
Birds-6.1P/
└── (C# source files — Bird base class, Penguin and Duck derived classes, Program.cs)
```

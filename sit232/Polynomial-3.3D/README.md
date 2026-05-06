# 3.3D — Polynomial Class: Mathematical Abstraction
> A Polynomial class backed by a coefficient array — supporting evaluation, addition, and multiplication via nested loop convolution.

## The Problem

Mathematical abstractions are a clean test of class design because the domain rules are precise and unambiguous. A polynomial is a sum of terms — each term a coefficient multiplied by a variable raised to a power. Representing this correctly, supporting arithmetic on it, and formatting it for display requires careful thought about data representation and method design.

## Methodology

**Core class:** `Polynomial`

Internal representation is a coefficient array where the index maps to the power of x (index 0 = constant term, index 1 = coefficient of x, index 2 = coefficient of x², etc.). Key methods: `Evaluate(double x)` — iterates over the array, accumulating the sum using `Math.Pow(x, i)` for each term; `Add(Polynomial other)` — element-wise sum of two coefficient arrays, result sized to the longer input; `Multiply(Polynomial other)` — nested loop convolution where each coefficient pair `(i, j)` accumulates at index `i + j`, producing a result of degree `deg(A) + deg(B)`; `ToString()` — uses `StringBuilder` for efficient string construction with sign formatting, zero-coefficient term suppression, and special cases for x^0 and x^1.

## Results / Output

Console output demonstrating two polynomials constructed, printed, added (result printed), multiplied (result printed), and evaluated at a given x value.

## Key Takeaway

Demonstrates array-backed domain representation and nested loop convolution — the same operation underlying fast Fourier transforms at scale — alongside idiomatic C# string formatting with `StringBuilder`.

## Files

```
Polynomial-3.3D/
└── (C# source files — Polynomial class and console demonstration program)
```

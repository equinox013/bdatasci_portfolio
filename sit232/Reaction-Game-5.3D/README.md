# 5.3D — Reaction Game: MVC Architecture
> A playable console reaction game built on interface segregation, Timer-driven event loops, and constructor dependency injection.

## The Problem

A reaction game has a time-sensitive model (game state), a view that updates on a tight loop, and a controller responding to asynchronous keyboard input. Wiring these correctly without creating tangled dependencies requires deliberate interface design — the architecture must allow each component to be swapped or tested independently.

## Methodology

**Architecture:** Model-View-Controller with interface segregation across three focused interfaces: `IController` (game logic contract: start, tick, process input), `IGui` (display contract: render, show prompt, show result), `IRandom` (random number generator abstraction enabling deterministic testing). Each is implemented by a separate class; the Controller holds references to `IGui` and `IRandom` — not concrete types — enabling GUI substitution and seeded stub injection for deterministic test sequences. Timing uses `System.Timers.Timer` at 10ms tick intervals; the tick handler is an event that drives state updates and display refresh. Keyboard input uses `Console.KeyAvailable` and `Console.ReadKey(true)` for non-blocking reads without requiring Enter. Dependencies are passed via constructor injection — no DI framework required.

## Results / Output

A playable console reaction game. The player waits for a stimulus to appear, presses a key as quickly as possible, and receives their reaction time in milliseconds. Multiple rounds supported.

## Key Takeaway

The most architecturally sophisticated single-assessment piece in SIT232 — demonstrates interface segregation, event-driven design, constructor dependency injection, and separation of concerns applied simultaneously in a time-constrained interactive application.

## Files

```
Reaction-Game-5.3D/
└── (C# source files — IController, IGui, IRandom interfaces + implementations + Program.cs)
```

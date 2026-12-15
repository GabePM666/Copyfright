# Copyfright

A tiny comedic pixel-art platformer made with MonoGame (C#, .NET 9).
You are Floppy, a nervous floppy disk that was copied without permission.
Dodge the Copyright Cop and reach the Public Domain door.

## How to run (from a clean clone)

1. Install the .NET 9 SDK.
2. `git clone https://github.com/GabePM666/Copyfright.git`
3. `cd Copyfright`
4. `dotnet run --project Platforms/DesktopGL`

Run the tests with `dotnet test`. Build with `dotnet build -warnaserror`.

Or open `Copyfright.slnx` in Visual Studio, press F5 to play and use Test > Run All Tests.

## Controls

- Left / Right arrows: move
- Space: jump
- R: restart after winning or losing
- Esc: quit

## Goal

Reach the Public Domain door on the right to win. Floppy has 3 lives, shown as hearts in the top-left corner. Touching the Copyright Cop costs one life (then you are safe for 1 second); losing all 3 means you lose. Press R to try again.

## Starting point

Class mechanics (player, patrolling guard, goal and restart from the deck 07 exercises) with my own theme, characters and art.

## AI system

The Copyright Cop is a **simple reflex agent**: every frame it checks only what it senses right now (the horizontal distance to Floppy) and follows two fixed rules: chase if Floppy is closer than 220 px, otherwise patrol. It has no memory and no plan.

## Assets

All images were generated with FLUX.1-dev and made game-ready (background removed, downscaled, hard-edged transparency). Every prompt, iteration and decision is in `Image_log.pdf`; all generated images, kept and rejected, are in `Assets_generated/`.

Placeholders still in the game: none.

## Logs

- `Vibe_coding_log.pdf`: every coding prompt, its commit and my checks and corrections.
- `Image_log.pdf`: every image prompt, the result and why it was kept or rejected.

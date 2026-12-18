# Design decisions

## Code structure and patterns

- **Payouts use the decorator pattern.** `IPayout` is the component, `BasePayout` pays 1 Bit, `PayoutDecorator` is the base, and `ArmsPayout` multiplies by `Balance.BitsPerRotation(level)`. Future bonuses (a skin bonus, a tier bonus) become new layers wrapped around Arms, with no change to existing code.
- **Arms is one decorator holding a level, not one layer per level.** The formula adds +1 per level and doubles every 10th level. Stacked layers would double the wrong parts.
- **Bearing and Material are level lookups on `Spinner`, not decorators.** A new bearing or material replaces a value (the RPM cap, the coast time Tau) instead of adding to the payout, so a decorator does not fit.
- **The shop sells through two interfaces.** `IShopItem` covers anything for sale (blowers, the Golden Spinner); `IUpgrade` extends it for levelled lines (Arms, Bearing, Material, Desk Slot). One `UpgradeButton` class sells every row, and each item writes its own label.
- **Each upgrade wraps the object it changes.** `ArmsUpgrade` reads its level from `ArmsPayout`, `BearingUpgrade` from `Spinner`, `SlotUpgrade` from `Desk`. There is one source of truth per level, so save/load only restores the game objects and the shop follows.
- **Dialog buttons use the adapter pattern.** `ActionItem` turns "a label plus an action" into an `IShopItem`, so the win screen's button reuses `UpgradeButton`'s press-and-release behaviour.
- **Numbers, positions and colours each have one home.** Tunable numbers live in `Balance.cs`, screen rectangles in `Layout`, colours in `ColorPalette`. Purely visual constants (bevel size, padding) stay as named constants in the class that draws them.
- **Logic and drawing are separate classes.** `Spinner` (physics) and `SpinnerView`, `Desk` and `DeskView`. Logic classes can be tested without a window, which is how the upgrade, blower, save and tier code was checked.
- **Components only where there is behaviour over time.** `ShopWindow`, `Desk`, `SpinnerView` and `Sparkles` are `GameComponent`s for their `Update`. Everything is drawn from `Game1`'s single `SpriteBatch` in one explicit order, so layering is readable in one place. Read-only displays (`Hud`, `Speedometer`, `DeskView`) are plain classes.
- **Update order is a contract.** Input, mouse, shop, flick, desk, spinner, spinner view, sparkles. The UI runs before the flick and claims clicks with a "click used up" flag on `MouseController`, so a click on SpinShop.exe never also grabs the spinner.

## Spinner physics and feel

- **Physics per frame:** `rpm += (push - rpm / Tau - friction) * dt`, then clamp to the bearing's cap. Rotations are counted with a `while` loop, because one frame can cover more than a full turn at high speed.
- **The flick measures drag speed over the last 0.08 seconds,** not one frame, which is jittery. Full strength is 3,750 px/s, so a comfortable trackpad flick (about 3,000 px/s) gives 80%, matching the balance sim's flick skill.
- **The drawn angle is separate from the physics angle.** At 10,000 RPM the spinner turns about 1,000° a frame, which reads as frozen or backwards (the wagon-wheel effect). The drawn speed matches the real speed up to about 83 RPM, then eases toward 1,000°/s. Ghost trails show the extra speed from Fast up. Bits always use the real speed.
- **Speed tiers are game-wide, on a log scale.** Tiers first measured a share of the current bearing's cap, so every bearing reached ULTRA within seconds. Now one curve, `ln(1 + rpm/60) / ln(1 + 10,000/60)`, places Medium at 156 RPM, Fast at 944 and ULTRA at 4,600. In the balance sim, ULTRA first appears with the V-Conductor bearing at about 51 minutes, before the last bearing and the win.
- **The speedometer uses the same curve as the tiers,** so the marks in the dial art line up with tier changes exactly. A Slate tick shows where the current bearing tops out.
- **Slow still rewards a good flick.** Below Medium there are no tier effects, except a faint sparkle whenever the spinner is at its bearing's cap.
- **Sparkles come from a fixed pool of 160** that is reused, never created during play, to avoid garbage-collection stutters.

## The spinner's look

- **The spinner is drawn from three part sprites:** arms, body and bearing cap. The cap stays still, like the part a hand holds.
- **Every Arms level shows on the spinner.** Each level adds a tiny arm in the gaps between big arms. At levels 10, 20 and 30 the tiny arms merge into a new big arm, matching the payout doubling. New arms pop in with an overshoot, only when exactly one level is bought, so loading a save does not pop.
- **Material colours the body and the skin colours the arms and cap.** Each layer owns its own parts, so the two never blend into a muddy colour. Tungsten-X shimmers through three colours to mark the top material.
- **Gold is reserved for the Golden Spinner and the Gold skin,** as the palette rules say. Brass is a peachy bronze so it never reads as gold.

## Economy and blowers

- **Each upgrade costs about 30 to 75 seconds of income at the point it is meant to be bought.** The balance sim, re-run with the shipped numbers, reaches the Golden Spinner at 58.2 minutes for an average player (60% active flicking).
- **The vertical slice sells three blowers,** one per family (Mini USB Fan, Handheld Blower, Model Jet). The list is one array in `Balance.cs`, so all nine are a one-line change.
- **A blower stores only its model and its age.** Burst timing, push and wear are all worked out from age, so a blower cannot be "broken but still blowing", and saving needs two numbers.
- **The desk has fixed slots.** When a blower breaks, its slot empties and the others stay put. Buying checks for a free slot before spending, so a full desk never eats Bits.

## SpinShop.exe and the HUD

- **Affordable rows are raised and Sage; others are flat with a Slate outline,** following the palette's roles, so the player can scan for what they can buy. The Golden Spinner row is Gold even while locked, to mark it as the goal.
- **Shop labels stay on one line.** Label widths were measured in the real font. The shop was widened to 440 px and some part names were shortened so every label fits.
- **Income per second is averaged over 5 seconds** and recorded where Bits are earned, so it is steady and spending does not dip it.

## Saving, winning and replay

- **The save file is plain data split into Profile and Run.** Profile (best time, skins) survives every run; Run (Bits, levels, blowers, clock) is replaced by a new run. A `Version` number is stored for future format changes.
- **Saving never corrupts and loading never crashes.** Saves are written to a temporary file and then swapped in. A missing or broken file loads as a fresh game, and a broken file is kept as `save.json.broken`. Bad values are clamped.
- **Loading and starting a new run use the same code.** `RunState.Apply` fills the existing objects, and a new run is `Apply(new RunData())`.
- **The game autosaves every 30 seconds, on quit and when the window loses focus.**
- **A win is recorded the moment it happens.** The best time and skin are saved, and the stored run is already the fresh one, so quitting on the win screen cannot bring back the finished run.
- **The run clock counts game time only.** There is no offline progress, so time with the game closed does not count.
- **There is no lose state.** The instructor approved leaving it out on 2026-12-14. The earlier idea, overheating near max RPM, would have punished playing well. The win state and replay (skins, best time) cover the assignment.
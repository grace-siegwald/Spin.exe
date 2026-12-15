# SPIN.EXE

Y2K pastel fidget spinner idle game. MonoGame, 3-week build.

## Currency: Bits
One full spin earns 1 Bit at the start. Arms upgrades raise the number of Bits each spin pays (`BitsPerRotation(armsLevel)`).

## Core loop
1. Flick the spinner (click-drag and release, up to +300 RPM).
2. Friction slows it down.
3. Every full rotation pays `BitsPerRotation(armsLevel)` Bits.
4. Buy upgrades in SpinShop.exe, a Windows 95-style window.
5. Buy the Golden Spinner (10M Bits, needs the Zero-Point bearing).
6. The win screen shows the clear time and unlocks a skin.
7. Reset and start a new run with the new skin.

Physics per frame: `rpm += (automatorPush - rpm/Tau - 1) * dt`, then clamp to the bearing's max RPM.
Speed tiers start at 25% / 55% / 85% of the cap (Medium / Fast / ULTRA) and each one adds more visual and audio effects.

## Upgrade lines (all numbers in Balance.cs, prices in Bits)
| Line | Levels | Effect | Cost range |
|---|---|---|---|
| Bearing | 11 | Max RPM 60 → 10,000 | 52 → 700K |
| Material | 7 | Coast Tau 4s → 27s | 220 → 460K |
| Arms | 30 | +1 Bit per rotation; every 10 levels the payout doubles and one more arm appears (3→6 arms) | 35 → 480K |
| Blowers | 9 items | Push in bursts; break after 3–5 min; rebuy | 32 → 120K |
| Desk slots | 2 → 6 | Room for more blowers | 1.1K → 230K |

Blowers: Mini USB Fan, Desk Fan, Box Fan, Handheld Blower, Backpack Blower, Gas Blower, Model Jet, Turboprop, Turbofan.

## Balance method
Each upgrade costs roughly 30–75 seconds of the player's Bits income at the point in the run where they are meant to buy it (bearing 75s, material 55s, slot 50s, arms 30s). Blower prices are set so keeping a full desk of blowers running costs about 15% of income. A Python physics sim (`balance_sim.py`, with `balance_plan.py` for the cost plan) plays as a player who always buys the cheapest available upgrade. It reaches the Golden Spinner in **53 / 58 / 62 / 68 min** at 90 / 60 / 30 / 10% active flicking.

## Color palette:
Chosen 2026-11-27. The five core colors come from Coolors (https://coolors.co/efb0a1-f4afb4-c9b7ad-94a89a-797d81). Paper, Gold and Ink were added for the background, the win item and text.

| Name | Hex | Use |
|---|---|---|
| Peach | `#EFB0A1` | Window title bars (SpinShop.exe), glow behind the spinner, Fast tier highlight |
| Rose | `#F4AFB4` | Spinner body and arms, shop item icons |
| Taupe | `#C9B7AD` | Borders on panels, windows and desk slots; Desk slot button |
| Sage | `#94A89A` | Speed-tier tag, blowers on the desk, durability bars; "good / affordable" color |
| Slate | `#797D81` | Bearing rings and metal parts of the spinner; outline for disabled items |
| Paper | `#F8F1EE` | Game background; lighter tints fill panels, shop rows and slots |
| Gold | `#E3C27A` | Golden Spinner only: its shop button, the spinner and the win screen |
| Ink | `#3B3D41` | All main text |

## Decisions
- Currency is named Bits.
- Broken blowers disappear and must be rebought.
- Limited desk slots (start 2, max 6).
- After the win: reset with an unlocked skin; best clear time is the high score.
- Save/load required. Achievements are out of scope for now.
- Cut first if behind: number of blower types, visual spinner customization.
- No lose state. The instructor approved leaving it out (decided 2026-12-14). The earlier idea, overheating near max RPM, is dropped. The assignment's requirements are met by the win state (the Golden Spinner) and replayability (a new run with an unlocked skin and a best clear time to beat).
- UI palette is Muted Bubblegum OS (see Color palette). It replaces the bright lavender and pink look in the early concepts.

## Canva assets
- Concept doc: https://canva.link/pht4fp4yrcb763m
- Pitch deck: https://canva.link/60yscqlp53cl8pi
- Concept visuals (editable Canva shapes; 4 pages: game screen, sample art, gameplay loop, color palette): https://canva.link/o5eh6dccbmz2g6e. Pages 1–3 still use the earlier bright palette.

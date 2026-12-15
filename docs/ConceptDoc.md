# SPIN.EXE: Concept Doc
A Y2K fidget spinner idle game | MonoGame | 3-week build

Canva original: https://canva.link/pht4fp4yrcb763m

## 1. Pitch
Flick a fidget spinner with the mouse. Every full rotation earns 1 Bit (the currency). Spend Bits on upgrades and on absurdly escalating things that blow air, from desk fans to leaf blowers to jet engines, until you can afford the Golden Spinner.

## 2. Genre & style
| Category | Direction |
|---|---|
| Genre | Idle / incremental clicker |
| Aesthetic | Retro Y2K, cute pastel palette, clean mostly-realistic objects |
| Camera/layout | Top-down view of the spinner on a desk, with the speedometer and blowers on the desk |
| Shop | A Windows 95-style window titled "SpinShop.exe" |

## 3. Main mechanic
- **Flick:** click-drag and release. One flick adds up to +300 RPM.
- Friction always slows the spinner down. Heavier materials coast longer.
- The bearing sets the maximum RPM, from 60 at the start to 10,000 at the end.
- Each full rotation pays out +N Bits.
- **Speed tiers:** Slow, Medium, Fast and ULTRA. Higher tiers add more juice through trails, sparkles, a rising hum and screen shake.

## 4. Upgrades
| Upgrade | Progression |
|---|---|
| Bearing | Max RPM: 11 tiers, from Plastic Bushing at 60 RPM to Zero-Point at 10,000 RPM. |
| Material | Momentum: 7 tiers, from Jelly Plastic with a 4-second coast to Holo-Tungsten with a 27-second coast. |
| Arms | Bits per rotation: 30 levels, +1 Bit per level. Every 10 levels adds a new arm (from 3 up to 6 arms) and doubles the payout. |
| Blowers | Automation: 9 items in 3 families. Desk fans: Mini USB, Desk, Box. Leaf blowers: Handheld, Backpack, Gas. Jet engines: Model Jet, Turboprop, Turbofan. They wear out after 3 to 5 minutes, then break and must be rebought. Desk slots start at 2 and can be expanded to 6. |

## 5. Win / lose
- **Win:** buy the Golden Spinner for 10,000,000 Bits, which requires the Zero-Point bearing. The win screen shows the clear time and unlocks a new spinner skin.
- **Lose:** none. The instructor approved leaving out a lose state (decided 2026-12-14). Replayability comes from new runs, unlocked skins and the best clear time.

## 6. Motivation & replayability
Chase the absurd 10,000 RPM and watch the spinner transform as you buy upgrades. Every win unlocks a skin and starts a fresh run. The replay goal is to beat your best clear time.

## 7. Balance
The currency is Bits: one spin earns one Bit, and Arms upgrades raise that. Each upgrade is priced at roughly 30–75 seconds of your Bits income at the point in the run where you should buy it. A physics simulation then checks the whole curve.

| Player type | Target time to the Golden Spinner |
|---|---|
| Very active player | 53 minutes |
| Average player | 58 minutes |
| Mostly idle player | 62 minutes |

All balance numbers live in one file, Balance.cs.

## 9. Visuals
These are in Canva as editable shapes: https://canva.link/o5eh6dccbmz2g6e
1. Game screen mockup
2. Sample art (materials, arms, Golden Spinner, blowers)
3. Gameplay loop flowchart
4. Progression chart

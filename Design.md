# Breachline Protocol - Original Vertical Slice Design

## Faction & Operator naming
- Attack cell: **Helix Unit**
- Defense cell: **Aegis Ward**

## Gadgets
### Attackers
1. **K-Loop Breach Charge** (`BreachChargeGadget`)
   - Explosive utility for weak walls/doors.
   - Countered by spacing and defender trap zones.
2. **Wisp Scout Drone** (`ScoutDroneGadget` + `ScoutDronePawn`)
   - Ground drone with jump and ping.
   - Countered by pulse jammer.

### Defenders
1. **Anchor Snare** (`SnareTrapGadget` + `SnareTrap`)
   - Proximity trap that slows and chips health.
2. **Null Pulse Emitter** (`PulseJammerGadget`)
   - Temporarily jams nearby attacker drones.

## Map
- Name: **Site Kestrel // CQB Training Annex**
- Theme: near-future industrial training hall with modular kill-house walls.
- Layout targets:
  - 6-8 rooms
  - 2 stair routes
  - 3 breach points
  - 1 objective room

## Weapons
- Rifle: **VX-9 Carbine**
- SMG: **Rook-11 PDW**

## HUD style
- Palette: charcoal + cyan objective accents + amber warnings.
- Elements: ammo, gadget states, objective progress, compass, teammate tags, ping marker.

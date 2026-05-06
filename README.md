# YTPMVGen V2

YTPMVGen V2 is a Sony Vegas Pro 10-14 script project for automatically assembling YTPMV-style timelines from analyzed music and a pool of source clips.

The main implementation is a C# Vegas script using `ScriptPortal.Vegas` and a modular internal architecture:

- `AudioAnalyzer`
- `ClipMapper`
- `PitchEngine`
- `TimelineBuilder`
- `EffectsEngine`
- `PresetStore`

## What It Does

- Loads audio references: `.wav`, `.mp3`, `.midi`, `.mid`, `.mod`, `.xm`
- Parses PCM WAV onsets and simple MIDI note events directly
- Imports tracker/OpenMPT-style note matrices through CSV when native module parsing is unavailable
- Loads video clips: `.mp4`, `.avi`, `.mov`
- Maps notes to clips by pitch, duration, energy, and weighted random selection
- Applies global and per-channel transpose values with safe pitch limits
- Builds a Vegas timeline with synchronized video events
- Applies YTPMV-style presets, including stutter, playback-rate changes, cookie cutter, pan/crop transforms, and matrix-style track layout
- Supports visualization/debug mode with labeled marker regions

## Folder Layout

```text
YTPMVGen V2/
  README.md
  scripts/
    YTPMVGenV2.cs
  presets/
    ClassicYTPMV.xml
    MatrixGrid.xml
    HardSync.xml
  samples/
    test-config.xml
    note-matrix.csv
  docs/
    ARCHITECTURE.md
```

## Installation

1. Copy `scripts/YTPMVGenV2.cs` into your Vegas script menu folder.

   Common locations:

   ```text
   Documents\Vegas Script Menu
   Documents\Sony Vegas Pro Script Menu
   Program Files\Sony\Vegas Pro <version>\Script Menu
   ```

2. Copy the `presets` folder somewhere convenient.

3. In Vegas, choose:

   ```text
   Tools > Scripting > Rescan Script Menu Folder
   ```

4. Run `YTPMVGenV2.cs`.

## Recommended Workflow

1. Prepare a short set of source clips with clear transients or recognizable frames.
2. Export music analysis from OpenMPT, a DAW, or a MIDI file.
3. Use one of these analysis inputs:
   - `.mid` / `.midi` for structured notes
   - `.wav` for onset-based fallback
   - `.csv` note matrix for OpenMPT/module workflows
4. Load a source video pool.
5. Pick a preset.
6. Set transpose values.
7. Generate the timeline.

## CSV Note Matrix Format

Use this for OpenMPT/module analysis when a direct `.mod` or `.xm` parser is not available in the Vegas runtime:

```csv
time,channel,note,duration,velocity,instrument
0.000,0,60,0.250,0.80,kick
0.250,1,67,0.250,0.75,lead
0.500,2,72,0.125,0.65,chop
```

Columns:

- `time`: seconds from project start
- `channel`: zero-based instrument/channel index
- `note`: MIDI note number
- `duration`: seconds
- `velocity`: 0.0 to 1.0
- `instrument`: optional label

## Notes About Vegas 10-14 Compatibility

Vegas scripting versions differ. This project targets `ScriptPortal.Vegas`, as requested. If your Vegas install exposes `Sony.Vegas` instead, change the namespace import at the top of `YTPMVGenV2.cs`:

```csharp
using ScriptPortal.Vegas;
```

to:

```csharp
using Sony.Vegas;
```

Some effect plug-in names differ across versions. The script searches for matching effect names and skips unavailable effects gracefully.

## Limitations

Pure Vegas scripting is not a full audio DSP host. MP3 and OpenMPT module decoding are expected to be pre-analyzed into MIDI or CSV for accurate pitch/channel data. WAV onset fallback is included for beat-style chopping, but detailed polyphonic pitch detection should come from MIDI/CSV analysis.


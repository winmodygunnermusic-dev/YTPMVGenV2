# Architecture

YTPMVGen V2 is implemented as a single deployable Vegas C# script with separated classes. This keeps installation simple for Vegas Pro 10-14 while preserving a modular structure.

## Modules

### AudioAnalyzer

Creates a note matrix from one of three sources:

- MIDI: parses tempo, note-on, and note-off events.
- WAV: performs simple PCM peak/onset detection and creates fallback notes.
- CSV: imports OpenMPT/module-style channel rows.

For `.mp3`, `.mod`, and `.xm`, the script prompts the user to use MIDI or CSV analysis because Vegas scripting does not expose reliable decoder-level note/instrument data.

### ClipMapper

Scores candidate clips against each note:

- pitch range
- duration fit
- energy fit
- instrument/channel preference
- random weight

The mapper avoids loading the same clip metadata repeatedly and keeps a simple cache for large pools.

### PitchEngine

Applies:

- global transpose
- per-channel transpose
- safe pitch clamping

The engine returns semitone offsets and playback-rate multipliers. Vegas event rate is used for moderate pitch/time changes. Extreme shifts are clamped to protect the edit from unusable distortion.

### TimelineBuilder

Creates video tracks and places events at note start times. It supports:

- cutting
- looping
- time-stretching through event length and playback rate
- channel-to-track mapping
- optional visualization regions

### EffectsEngine

Applies preset-driven visual automation:

- velocity/playback-rate changes
- stutter repeats
- frame slicing
- cookie cutter effects when the plug-in exists
- pan/crop transform approximations
- shake through small randomized position offsets

### PresetStore

Loads XML presets. XML was chosen over JSON because older Vegas versions often run under older .NET profiles without a built-in JSON serializer.

## Data Model

The core data structure is `NoteEventData`:

```csharp
double StartSeconds;
double DurationSeconds;
int Channel;
int Note;
double Velocity;
string Instrument;
```

The analyzer returns `AnalysisResult`, which contains all notes plus tempo and channel count. `ClipMapper` maps every note to a `ClipAssignment`, then `TimelineBuilder` converts assignments into Vegas timeline events.

## Performance Strategy

- Clip metadata is cached.
- Events are added in a single generation pass.
- Presets avoid unnecessary effect creation.
- The matrix view is optional because labels/regions can slow large generations.
- Clip selection uses bounded random candidates rather than repeatedly scanning expensive media data.

## Extending the Project

Useful next additions:

- A dedicated OpenMPT CSV exporter.
- A companion external analyzer using NAudio or librosa.
- A richer MIDI parser with channel program names.
- Optional generated preview video thumbnails.
- Batch mode that reads `samples/test-config.xml`.


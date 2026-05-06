// YTPMVGen V2 - rebuilt Vegas C# script
// Target: Sony Vegas Pro 10-14 scripting.
// Default namespace requested by the project: ScriptPortal.Vegas.
// If your Vegas build exposes Sony.Vegas instead, replace the using below.

using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Text;
using System.Windows.Forms;
using System.Xml;
using ScriptPortal.Vegas;

public class EntryPoint
{
    public void FromVegas(Vegas vegas)
    {
        using (MainWindow ui = new MainWindow(vegas))
        {
            ui.ShowDialog();
        }
    }
}

public class MainWindow : Form
{
    private Vegas vegas;
    private TextBox analysisPath;
    private TextBox audioReferencePath;
    private ListBox videoPool;
    private ComboBox presetName;
    private TextBox presetPath;
    private NumericUpDown globalTranspose;
    private TextBox channelTranspose;
    private CheckBox addAudioReference;
    private CheckBox visualization;
    private CheckBox clearOld;
    private Button generate;

    public MainWindow(Vegas vegasInstance)
    {
        vegas = vegasInstance;
        Text = "YTPMVGen V2";
        Width = 760;
        Height = 610;
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        BuildUi();
        LoadPresetNames();
    }

    private void BuildUi()
    {
        int leftLabel = 14;
        int leftField = 178;
        int widthField = 452;
        int leftButton = 642;

        AddLabel("Analysis file", leftLabel, 18);
        analysisPath = AddText(leftField, 14, widthField);
        AddButton("Browse", leftButton, 12, BrowseAnalysis);

        AddLabel("Audio reference", leftLabel, 58);
        audioReferencePath = AddText(leftField, 54, widthField);
        AddButton("Browse", leftButton, 52, BrowseAudioReference);

        addAudioReference = new CheckBox();
        addAudioReference.Text = "Add reference audio to timeline";
        addAudioReference.Left = leftField;
        addAudioReference.Top = 86;
        addAudioReference.Width = 260;
        addAudioReference.Checked = true;
        Controls.Add(addAudioReference);

        AddLabel("Video pool", leftLabel, 126);
        videoPool = new ListBox();
        videoPool.Left = leftField;
        videoPool.Top = 122;
        videoPool.Width = widthField;
        videoPool.Height = 160;
        Controls.Add(videoPool);
        AddButton("Add", leftButton, 122, AddVideos);
        AddButton("Remove", leftButton, 156, RemoveVideos);
        AddButton("Clear", leftButton, 190, ClearVideos);

        AddLabel("Preset", leftLabel, 304);
        presetName = new ComboBox();
        presetName.DropDownStyle = ComboBoxStyle.DropDownList;
        presetName.Left = leftField;
        presetName.Top = 300;
        presetName.Width = 190;
        presetName.SelectedIndexChanged += new EventHandler(PresetChanged);
        Controls.Add(presetName);

        presetPath = AddText(376, 300, 254);
        AddButton("Browse", leftButton, 298, BrowsePreset);

        AddLabel("Global transpose", leftLabel, 344);
        globalTranspose = new NumericUpDown();
        globalTranspose.Left = leftField;
        globalTranspose.Top = 340;
        globalTranspose.Width = 90;
        globalTranspose.Minimum = -24;
        globalTranspose.Maximum = 24;
        globalTranspose.Value = 0;
        Controls.Add(globalTranspose);

        AddLabel("Channel transpose", leftLabel, 384);
        channelTranspose = AddText(leftField, 380, widthField);
        channelTranspose.Text = "0:0, 1:0, 2:0, 3:0";

        visualization = new CheckBox();
        visualization.Text = "Visualization markers";
        visualization.Left = leftField;
        visualization.Top = 424;
        visualization.Width = 190;
        Controls.Add(visualization);

        clearOld = new CheckBox();
        clearOld.Text = "Clear old YTPMVGen tracks";
        clearOld.Left = 376;
        clearOld.Top = 424;
        clearOld.Width = 220;
        clearOld.Checked = true;
        Controls.Add(clearOld);

        generate = new Button();
        generate.Text = "Generate Timeline";
        generate.Left = leftField;
        generate.Top = 468;
        generate.Width = 190;
        generate.Height = 44;
        generate.Click += new EventHandler(GenerateTimeline);
        Controls.Add(generate);

        Label help = new Label();
        help.Left = 14;
        help.Top = 528;
        help.Width = 710;
        help.Height = 38;
        help.Text = "Use CSV or MIDI for real note/channel data. WAV analysis is an onset fallback. MP3/MOD/XM should be pre-analyzed into CSV or MIDI.";
        Controls.Add(help);
    }

    private Label AddLabel(string text, int left, int top)
    {
        Label label = new Label();
        label.Text = text;
        label.Left = left;
        label.Top = top;
        label.Width = 150;
        Controls.Add(label);
        return label;
    }

    private TextBox AddText(int left, int top, int width)
    {
        TextBox box = new TextBox();
        box.Left = left;
        box.Top = top;
        box.Width = width;
        Controls.Add(box);
        return box;
    }

    private Button AddButton(string text, int left, int top, EventHandler handler)
    {
        Button button = new Button();
        button.Text = text;
        button.Left = left;
        button.Top = top;
        button.Width = 86;
        button.Click += handler;
        Controls.Add(button);
        return button;
    }

    private void LoadPresetNames()
    {
        presetName.Items.Add("Classic YTPMV");
        presetName.Items.Add("Matrix Grid");
        presetName.Items.Add("Hard Sync");
        presetName.SelectedIndex = 0;
    }

    private void PresetChanged(object sender, EventArgs e)
    {
        string root = FindProjectRoot();
        string file = "ClassicYTPMV.xml";
        if (presetName.Text == "Matrix Grid") file = "MatrixGrid.xml";
        if (presetName.Text == "Hard Sync") file = "HardSync.xml";
        string candidate = Path.Combine(Path.Combine(root, "presets"), file);
        if (File.Exists(candidate)) presetPath.Text = candidate;
    }

    private string FindProjectRoot()
    {
        string scriptDir = AppDomain.CurrentDomain.BaseDirectory;
        string local = Path.GetFullPath(Path.Combine(scriptDir, ".."));
        if (Directory.Exists(Path.Combine(local, "presets"))) return local;
        string docs = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        string docsProject = Path.Combine(docs, "YTPMVGen V2");
        if (Directory.Exists(Path.Combine(docsProject, "presets"))) return docsProject;
        return local;
    }

    private void BrowseAnalysis(object sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Analysis/audio|*.csv;*.mid;*.midi;*.wav;*.mp3;*.mod;*.xm|All files|*.*";
        if (dialog.ShowDialog() == DialogResult.OK)
        {
            analysisPath.Text = dialog.FileName;
            if (audioReferencePath.Text.Length == 0 && IsAudioFile(dialog.FileName)) audioReferencePath.Text = dialog.FileName;
        }
    }

    private void BrowseAudioReference(object sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Audio|*.wav;*.mp3;*.aif;*.aiff;*.flac|All files|*.*";
        if (dialog.ShowDialog() == DialogResult.OK) audioReferencePath.Text = dialog.FileName;
    }

    private void AddVideos(object sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Multiselect = true;
        dialog.Filter = "Video|*.mp4;*.avi;*.mov;*.wmv;*.mxf|All files|*.*";
        if (dialog.ShowDialog() != DialogResult.OK) return;
        for (int i = 0; i < dialog.FileNames.Length; i++)
        {
            videoPool.Items.Add(dialog.FileNames[i]);
        }
    }

    private void RemoveVideos(object sender, EventArgs e)
    {
        while (videoPool.SelectedItems.Count > 0)
        {
            videoPool.Items.Remove(videoPool.SelectedItems[0]);
        }
    }

    private void ClearVideos(object sender, EventArgs e)
    {
        videoPool.Items.Clear();
    }

    private void BrowsePreset(object sender, EventArgs e)
    {
        OpenFileDialog dialog = new OpenFileDialog();
        dialog.Filter = "Preset XML|*.xml|All files|*.*";
        if (dialog.ShowDialog() == DialogResult.OK) presetPath.Text = dialog.FileName;
    }

    private void GenerateTimeline(object sender, EventArgs e)
    {
        try
        {
            if (!File.Exists(analysisPath.Text))
            {
                MessageBox.Show("Choose an existing CSV, MIDI, or WAV analysis file.");
                return;
            }
            if (videoPool.Items.Count == 0)
            {
                MessageBox.Show("Add at least one video source.");
                return;
            }

            generate.Enabled = false;
            Cursor = Cursors.WaitCursor;

            Preset preset = PresetStore.Load(presetPath.Text, presetName.Text);
            if (visualization.Checked) preset.Visualization = true;

            AnalysisResult analysis = new AudioAnalyzer().Analyze(analysisPath.Text);
            if (analysis.Notes.Count == 0)
            {
                MessageBox.Show("No notes or onsets were detected.");
                return;
            }

            List<string> pool = new List<string>();
            for (int i = 0; i < videoPool.Items.Count; i++) pool.Add(videoPool.Items[i].ToString());

            PitchEngine pitch = new PitchEngine();
            pitch.GlobalTranspose = Convert.ToInt32(globalTranspose.Value);
            pitch.ChannelTranspose = ParseChannelTranspose(channelTranspose.Text);
            pitch.SafeMin = preset.SafePitchMin;
            pitch.SafeMax = preset.SafePitchMax;

            ClipMapper mapper = new ClipMapper(vegas, pool, preset);
            List<ClipAssignment> assignments = mapper.Map(analysis, pitch);

            TimelineBuilder builder = new TimelineBuilder(vegas, preset);
            if (clearOld.Checked) builder.RemoveGeneratedTracks();
            if (addAudioReference.Checked && File.Exists(audioReferencePath.Text)) builder.AddAudioReference(audioReferencePath.Text);
            builder.Build(assignments, analysis);

            MessageBox.Show("Generated " + assignments.Count.ToString(CultureInfo.InvariantCulture) + " YTPMV events.");
        }
        catch (YTPMVException ex)
        {
            MessageBox.Show(ex.Message);
        }
        catch (Exception ex)
        {
            MessageBox.Show("YTPMVGen V2 failed:\r\n" + ex.Message);
        }
        finally
        {
            generate.Enabled = true;
            Cursor = Cursors.Default;
        }
    }

    private Dictionary<int, int> ParseChannelTranspose(string text)
    {
        Dictionary<int, int> values = new Dictionary<int, int>();
        string[] entries = text.Split(',');
        for (int i = 0; i < entries.Length; i++)
        {
            string[] pair = entries[i].Trim().Split(':');
            if (pair.Length != 2) continue;
            int channel;
            int semitones;
            if (Int32.TryParse(pair[0].Trim(), out channel) && Int32.TryParse(pair[1].Trim(), out semitones))
            {
                values[channel] = semitones;
            }
        }
        return values;
    }

    private bool IsAudioFile(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        return ext == ".wav" || ext == ".mp3" || ext == ".aif" || ext == ".aiff" || ext == ".flac";
    }
}

public class YTPMVException : Exception
{
    public YTPMVException(string message) : base(message) { }
}

public class NoteEventData
{
    public double StartSeconds;
    public double DurationSeconds;
    public int Channel;
    public int Note;
    public double Velocity;
    public string Instrument;
}

public class AnalysisResult
{
    public List<NoteEventData> Notes = new List<NoteEventData>();
    public int ChannelCount = 1;
    public double Tempo = 120.0;
}

public class ClipInfo
{
    public string Path;
    public double DurationSeconds;
    public double Energy;
    public int LowNote;
    public int HighNote;
    public int ChannelHint;
}

public class ClipAssignment
{
    public NoteEventData Note;
    public ClipInfo Clip;
    public int SemitoneShift;
    public double PlaybackRate;
    public double LengthSeconds;
}

public class Preset
{
    public string Name = "Classic YTPMV";
    public string TrackMode = "ByChannel";
    public bool Visualization = false;
    public int RandomSeed = 1234;
    public double RandomAmount = 0.25;
    public double DurationWeight = 0.45;
    public double PitchWeight = 0.35;
    public double EnergyWeight = 0.20;
    public int SafePitchMin = -12;
    public int SafePitchMax = 12;
    public bool VelocityEnabled = true;
    public double MinRate = 0.75;
    public double MaxRate = 1.35;
    public bool StutterEnabled = true;
    public double StutterProbability = 0.18;
    public int StutterRepeats = 3;
    public double StutterSliceSeconds = 0.045;
    public bool FrameSliceEnabled = true;
    public double FrameSliceProbability = 0.12;
    public int FrameSliceFrames = 2;
    public bool CookieCutterEnabled = true;
    public string CookieCutterPreset = "Circle Center";
    public bool TransformEnabled = true;
    public double Scale = 1.0;
    public double RotationDegrees = 0.0;
    public int ShakePixels = 0;
}

public class PresetStore
{
    public static Preset Load(string path, string fallbackName)
    {
        Preset preset = BuiltIn(fallbackName);
        if (String.IsNullOrEmpty(path) || !File.Exists(path)) return preset;

        XmlDocument doc = new XmlDocument();
        doc.Load(path);
        XmlElement root = doc.DocumentElement;
        if (root == null) return preset;

        preset.Name = Attr(root, "name", preset.Name);
        XmlNode timeline = root.SelectSingleNode("Timeline");
        if (timeline != null)
        {
            preset.TrackMode = Attr(timeline, "trackMode", preset.TrackMode);
            preset.Visualization = BoolAttr(timeline, "visualization", preset.Visualization);
        }

        XmlNode mapping = root.SelectSingleNode("Mapping");
        if (mapping != null)
        {
            preset.RandomSeed = IntAttr(mapping, "randomSeed", preset.RandomSeed);
            preset.RandomAmount = DoubleAttr(mapping, "randomAmount", preset.RandomAmount);
            preset.DurationWeight = DoubleAttr(mapping, "durationWeight", preset.DurationWeight);
            preset.PitchWeight = DoubleAttr(mapping, "pitchWeight", preset.PitchWeight);
            preset.EnergyWeight = DoubleAttr(mapping, "energyWeight", preset.EnergyWeight);
        }

        XmlNode pitch = root.SelectSingleNode("Pitch");
        if (pitch != null)
        {
            preset.SafePitchMin = IntAttr(pitch, "safeMin", preset.SafePitchMin);
            preset.SafePitchMax = IntAttr(pitch, "safeMax", preset.SafePitchMax);
        }

        XmlNode effects = root.SelectSingleNode("Effects");
        if (effects != null) ReadEffects(effects, preset);
        return preset;
    }

    private static Preset BuiltIn(string name)
    {
        Preset p = new Preset();
        p.Name = name;
        if (name == "Matrix Grid")
        {
            p.TrackMode = "MatrixGrid";
            p.Visualization = true;
            p.RandomSeed = 2202;
            p.RandomAmount = 0.20;
            p.DurationWeight = 0.25;
            p.PitchWeight = 0.55;
            p.SafePitchMin = -7;
            p.SafePitchMax = 7;
            p.StutterEnabled = false;
            p.FrameSliceProbability = 0.20;
            p.CookieCutterPreset = "Square Center";
            p.Scale = 0.92;
            p.ShakePixels = 0;
        }
        else if (name == "Hard Sync")
        {
            p.TrackMode = "SingleTrack";
            p.RandomSeed = 9090;
            p.RandomAmount = 0.08;
            p.DurationWeight = 0.60;
            p.PitchWeight = 0.25;
            p.SafePitchMin = -5;
            p.SafePitchMax = 5;
            p.MinRate = 1.0;
            p.MaxRate = 1.0;
            p.StutterProbability = 0.08;
            p.StutterRepeats = 2;
            p.FrameSliceEnabled = false;
            p.CookieCutterEnabled = false;
            p.ShakePixels = 3;
        }
        return p;
    }

    private static void ReadEffects(XmlNode effects, Preset p)
    {
        XmlNode velocity = effects.SelectSingleNode("Velocity");
        if (velocity != null)
        {
            p.VelocityEnabled = BoolAttr(velocity, "enabled", p.VelocityEnabled);
            p.MinRate = DoubleAttr(velocity, "minRate", p.MinRate);
            p.MaxRate = DoubleAttr(velocity, "maxRate", p.MaxRate);
        }

        XmlNode stutter = effects.SelectSingleNode("Stutter");
        if (stutter != null)
        {
            p.StutterEnabled = BoolAttr(stutter, "enabled", p.StutterEnabled);
            p.StutterProbability = DoubleAttr(stutter, "probability", p.StutterProbability);
            p.StutterRepeats = IntAttr(stutter, "repeats", p.StutterRepeats);
            p.StutterSliceSeconds = DoubleAttr(stutter, "sliceSeconds", p.StutterSliceSeconds);
        }

        XmlNode frame = effects.SelectSingleNode("FrameSlice");
        if (frame != null)
        {
            p.FrameSliceEnabled = BoolAttr(frame, "enabled", p.FrameSliceEnabled);
            p.FrameSliceProbability = DoubleAttr(frame, "probability", p.FrameSliceProbability);
            p.FrameSliceFrames = IntAttr(frame, "frames", p.FrameSliceFrames);
        }

        XmlNode cookie = effects.SelectSingleNode("CookieCutter");
        if (cookie != null)
        {
            p.CookieCutterEnabled = BoolAttr(cookie, "enabled", p.CookieCutterEnabled);
            p.CookieCutterPreset = Attr(cookie, "preset", p.CookieCutterPreset);
        }

        XmlNode transform = effects.SelectSingleNode("Transform");
        if (transform != null)
        {
            p.TransformEnabled = BoolAttr(transform, "enabled", p.TransformEnabled);
            p.Scale = DoubleAttr(transform, "scale", p.Scale);
            p.RotationDegrees = DoubleAttr(transform, "rotationDegrees", p.RotationDegrees);
            p.ShakePixels = IntAttr(transform, "shakePixels", p.ShakePixels);
        }
    }

    private static string Attr(XmlNode node, string name, string fallback)
    {
        if (node.Attributes == null || node.Attributes[name] == null) return fallback;
        return node.Attributes[name].Value;
    }

    private static int IntAttr(XmlNode node, string name, int fallback)
    {
        int value;
        if (Int32.TryParse(Attr(node, name, ""), NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) return value;
        return fallback;
    }

    private static double DoubleAttr(XmlNode node, string name, double fallback)
    {
        double value;
        if (Double.TryParse(Attr(node, name, ""), NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return value;
        return fallback;
    }

    private static bool BoolAttr(XmlNode node, string name, bool fallback)
    {
        string value = Attr(node, name, "");
        if (value.Length == 0) return fallback;
        value = value.ToLowerInvariant();
        return value == "true" || value == "yes" || value == "1";
    }
}

public class AudioAnalyzer
{
    public AnalysisResult Analyze(string path)
    {
        string ext = Path.GetExtension(path).ToLowerInvariant();
        if (ext == ".csv") return AnalyzeCsv(path);
        if (ext == ".mid" || ext == ".midi") return new MidiParser(File.ReadAllBytes(path)).Parse();
        if (ext == ".wav") return AnalyzeWav(path);
        if (ext == ".mp3") throw new YTPMVException("MP3 is supported as reference audio, but note data must come from MIDI or CSV.");
        if (ext == ".mod" || ext == ".xm") throw new YTPMVException("MOD/XM files should be exported from OpenMPT as MIDI or CSV note matrix first.");
        throw new YTPMVException("Unsupported analysis type: " + ext);
    }

    private AnalysisResult AnalyzeCsv(string path)
    {
        AnalysisResult result = new AnalysisResult();
        string[] lines = File.ReadAllLines(path);
        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].Trim();
            if (line.Length == 0 || line.StartsWith("#")) continue;
            if (i == 0 && line.ToLowerInvariant().StartsWith("time,")) continue;
            string[] cells = SplitCsv(line);
            if (cells.Length < 5) continue;

            NoteEventData note = new NoteEventData();
            note.StartSeconds = ParseDouble(cells[0], 0.0);
            note.Channel = ParseInt(cells[1], 0);
            note.Note = ParseInt(cells[2], 60);
            note.DurationSeconds = Math.Max(0.01, ParseDouble(cells[3], 0.25));
            note.Velocity = Clamp(ParseDouble(cells[4], 0.75), 0.0, 1.0);
            note.Instrument = cells.Length >= 6 ? cells[5] : "channel " + note.Channel.ToString(CultureInfo.InvariantCulture);
            result.Notes.Add(note);
            result.ChannelCount = Math.Max(result.ChannelCount, note.Channel + 1);
        }
        SortNotes(result.Notes);
        return result;
    }

    private AnalysisResult AnalyzeWav(string path)
    {
        WavPcm wav = WavPcm.Read(path);
        AnalysisResult result = new AnalysisResult();
        int window = Math.Max(512, wav.SampleRate / 60);
        double smooth = 0.0;
        double lastOnset = -1.0;

        for (int offset = 0; offset + window < wav.Samples.Length; offset += window)
        {
            double rms = 0.0;
            for (int i = 0; i < window; i++)
            {
                double sample = wav.Samples[offset + i];
                rms += sample * sample;
            }
            rms = Math.Sqrt(rms / window);
            double time = (double)offset / (double)wav.SampleRate;

            if (rms > 0.075 && rms > smooth * 1.65 && time - lastOnset > 0.075)
            {
                NoteEventData note = new NoteEventData();
                note.StartSeconds = time;
                note.DurationSeconds = 0.12;
                note.Channel = 0;
                note.Note = EstimateNote(wav.Samples, offset, window, wav.SampleRate);
                note.Velocity = Clamp(rms * 3.2, 0.0, 1.0);
                note.Instrument = "wav-onset";
                result.Notes.Add(note);
                lastOnset = time;
            }
            smooth = smooth * 0.82 + rms * 0.18;
        }
        return result;
    }

    private int EstimateNote(double[] samples, int offset, int window, int sampleRate)
    {
        int minLag = Math.Max(1, sampleRate / 1200);
        int maxLag = Math.Min(window - 2, sampleRate / 55);
        double bestScore = -1.0;
        int bestLag = sampleRate / 440;

        for (int lag = minLag; lag <= maxLag; lag++)
        {
            double score = 0.0;
            for (int i = 0; i < window - lag; i++) score += samples[offset + i] * samples[offset + i + lag];
            if (score > bestScore)
            {
                bestScore = score;
                bestLag = lag;
            }
        }

        double hz = (double)sampleRate / (double)Math.Max(1, bestLag);
        int midi = (int)Math.Round(69.0 + 12.0 * Math.Log(hz / 440.0, 2.0));
        if (midi < 24) midi = 24;
        if (midi > 96) midi = 96;
        return midi;
    }

    private string[] SplitCsv(string line)
    {
        List<string> values = new List<string>();
        StringBuilder cell = new StringBuilder();
        bool quote = false;
        for (int i = 0; i < line.Length; i++)
        {
            char c = line[i];
            if (c == '"') quote = !quote;
            else if (c == ',' && !quote)
            {
                values.Add(cell.ToString().Trim());
                cell.Length = 0;
            }
            else cell.Append(c);
        }
        values.Add(cell.ToString().Trim());
        return values.ToArray();
    }

    private static void SortNotes(List<NoteEventData> notes)
    {
        notes.Sort(delegate(NoteEventData a, NoteEventData b)
        {
            int start = a.StartSeconds.CompareTo(b.StartSeconds);
            if (start != 0) return start;
            return a.Channel.CompareTo(b.Channel);
        });
    }

    private static int ParseInt(string text, int fallback)
    {
        int value;
        if (Int32.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out value)) return value;
        return fallback;
    }

    private static double ParseDouble(string text, double fallback)
    {
        double value;
        if (Double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value)) return value;
        return fallback;
    }

    private static double Clamp(double value, double min, double max)
    {
        return Math.Max(min, Math.Min(max, value));
    }
}

public class MidiParser
{
    private byte[] data;
    private int pos;

    public MidiParser(byte[] bytes)
    {
        data = bytes;
    }

    public AnalysisResult Parse()
    {
        AnalysisResult result = new AnalysisResult();
        if (ReadText(4) != "MThd") throw new YTPMVException("Invalid MIDI header.");
        int headerLength = ReadInt32();
        ReadInt16();
        int trackCount = ReadInt16();
        int division = ReadInt16();
        pos += Math.Max(0, headerLength - 6);
        if ((division & 0x8000) != 0) throw new YTPMVException("SMPTE MIDI timing is not supported.");

        for (int i = 0; i < trackCount; i++) ReadTrack(result, division);
        result.Notes.Sort(delegate(NoteEventData a, NoteEventData b)
        {
            int start = a.StartSeconds.CompareTo(b.StartSeconds);
            if (start != 0) return start;
            return a.Channel.CompareTo(b.Channel);
        });
        return result;
    }

    private void ReadTrack(AnalysisResult result, int ticksPerQuarter)
    {
        if (ReadText(4) != "MTrk") throw new YTPMVException("Invalid MIDI track.");
        int length = ReadInt32();
        int end = pos + length;
        int running = 0;
        int tempo = 500000;
        double seconds = 0.0;
        Dictionary<string, ActiveMidiNote> active = new Dictionary<string, ActiveMidiNote>();

        while (pos < end)
        {
            int delta = ReadVariableLength();
            seconds += ((double)delta * (double)tempo) / ((double)ticksPerQuarter * 1000000.0);

            int status = ReadByte();
            if (status < 0x80)
            {
                pos--;
                status = running;
            }
            else running = status;

            if (status == 0xFF)
            {
                int type = ReadByte();
                int metaLength = ReadVariableLength();
                if (type == 0x51 && metaLength == 3)
                {
                    tempo = (ReadByte() << 16) | (ReadByte() << 8) | ReadByte();
                    result.Tempo = 60000000.0 / (double)tempo;
                }
                else pos += metaLength;
                continue;
            }

            if (status == 0xF0 || status == 0xF7)
            {
                int sysexLength = ReadVariableLength();
                pos += sysexLength;
                continue;
            }

            int command = status & 0xF0;
            int channel = status & 0x0F;
            if (command == 0x80 || command == 0x90)
            {
                int noteNumber = ReadByte();
                int velocity = ReadByte();
                string key = channel.ToString(CultureInfo.InvariantCulture) + ":" + noteNumber.ToString(CultureInfo.InvariantCulture);

                if (command == 0x90 && velocity > 0)
                {
                    ActiveMidiNote activeNote = new ActiveMidiNote();
                    activeNote.StartSeconds = seconds;
                    activeNote.Channel = channel;
                    activeNote.Note = noteNumber;
                    activeNote.Velocity = velocity / 127.0;
                    active[key] = activeNote;
                    result.ChannelCount = Math.Max(result.ChannelCount, channel + 1);
                }
                else if (active.ContainsKey(key))
                {
                    ActiveMidiNote start = active[key];
                    active.Remove(key);
                    NoteEventData note = new NoteEventData();
                    note.StartSeconds = start.StartSeconds;
                    note.DurationSeconds = Math.Max(0.025, seconds - start.StartSeconds);
                    note.Channel = start.Channel;
                    note.Note = start.Note;
                    note.Velocity = start.Velocity;
                    note.Instrument = "midi-ch" + start.Channel.ToString(CultureInfo.InvariantCulture);
                    result.Notes.Add(note);
                }
            }
            else if (command == 0xA0 || command == 0xB0 || command == 0xE0)
            {
                ReadByte();
                ReadByte();
            }
            else if (command == 0xC0 || command == 0xD0)
            {
                ReadByte();
            }
        }
        pos = end;
    }

    private string ReadText(int length)
    {
        string text = Encoding.ASCII.GetString(data, pos, length);
        pos += length;
        return text;
    }

    private int ReadByte()
    {
        if (pos >= data.Length) return 0;
        return data[pos++];
    }

    private int ReadInt16()
    {
        return (ReadByte() << 8) | ReadByte();
    }

    private int ReadInt32()
    {
        return (ReadByte() << 24) | (ReadByte() << 16) | (ReadByte() << 8) | ReadByte();
    }

    private int ReadVariableLength()
    {
        int value = 0;
        int b;
        do
        {
            b = ReadByte();
            value = (value << 7) | (b & 0x7F);
        }
        while ((b & 0x80) != 0);
        return value;
    }

    private class ActiveMidiNote
    {
        public double StartSeconds;
        public int Channel;
        public int Note;
        public double Velocity;
    }
}

public class WavPcm
{
    public int SampleRate;
    public double[] Samples;

    public static WavPcm Read(string path)
    {
        byte[] bytes = File.ReadAllBytes(path);
        if (Encoding.ASCII.GetString(bytes, 0, 4) != "RIFF" || Encoding.ASCII.GetString(bytes, 8, 4) != "WAVE")
        {
            throw new YTPMVException("Invalid WAV file.");
        }

        int channels = 1;
        int sampleRate = 44100;
        int bits = 16;
        int dataOffset = -1;
        int dataLength = 0;
        int p = 12;

        while (p + 8 <= bytes.Length)
        {
            string chunk = Encoding.ASCII.GetString(bytes, p, 4);
            int length = BitConverter.ToInt32(bytes, p + 4);
            p += 8;
            if (chunk == "fmt ")
            {
                int format = BitConverter.ToInt16(bytes, p);
                channels = BitConverter.ToInt16(bytes, p + 2);
                sampleRate = BitConverter.ToInt32(bytes, p + 4);
                bits = BitConverter.ToInt16(bytes, p + 14);
                if (format != 1 || bits != 16) throw new YTPMVException("WAV fallback requires 16-bit PCM.");
            }
            else if (chunk == "data")
            {
                dataOffset = p;
                dataLength = length;
                break;
            }
            p += length + (length % 2);
        }

        if (dataOffset < 0) throw new YTPMVException("No WAV data chunk found.");
        int frames = dataLength / Math.Max(1, channels * 2);
        double[] samples = new double[frames];
        for (int i = 0; i < frames; i++)
        {
            int total = 0;
            for (int ch = 0; ch < channels; ch++)
            {
                int index = dataOffset + (i * channels + ch) * 2;
                total += BitConverter.ToInt16(bytes, index);
            }
            samples[i] = ((double)total / (double)channels) / 32768.0;
        }

        WavPcm wav = new WavPcm();
        wav.SampleRate = sampleRate;
        wav.Samples = samples;
        return wav;
    }
}

public class PitchEngine
{
    public int GlobalTranspose;
    public int SafeMin = -12;
    public int SafeMax = 12;
    public Dictionary<int, int> ChannelTranspose = new Dictionary<int, int>();

    public int GetSemitoneShift(NoteEventData note, ClipInfo clip)
    {
        int channelShift = ChannelTranspose.ContainsKey(note.Channel) ? ChannelTranspose[note.Channel] : 0;
        int clipCenter = (clip.LowNote + clip.HighNote) / 2;
        int shift = GlobalTranspose + channelShift + (note.Note - clipCenter);
        if (shift < SafeMin) shift = SafeMin;
        if (shift > SafeMax) shift = SafeMax;
        return shift;
    }

    public double RateFromSemitones(int semitones)
    {
        return Math.Pow(2.0, (double)semitones / 12.0);
    }
}

public class ClipMapper
{
    private Vegas vegas;
    private List<ClipInfo> clips = new List<ClipInfo>();
    private Preset preset;
    private Random random;

    public ClipMapper(Vegas vegasInstance, List<string> paths, Preset selectedPreset)
    {
        vegas = vegasInstance;
        preset = selectedPreset;
        random = new Random(preset.RandomSeed);
        for (int i = 0; i < paths.Count; i++)
        {
            if (File.Exists(paths[i])) clips.Add(ReadClip(paths[i], i));
        }
    }

    public List<ClipAssignment> Map(AnalysisResult analysis, PitchEngine pitch)
    {
        if (clips.Count == 0) throw new YTPMVException("No readable video clips were found.");
        List<ClipAssignment> output = new List<ClipAssignment>();
        for (int i = 0; i < analysis.Notes.Count; i++)
        {
            NoteEventData note = analysis.Notes[i];
            ClipInfo clip = Pick(note);
            int semitones = pitch.GetSemitoneShift(note, clip);
            double rate = pitch.RateFromSemitones(semitones);
            if (preset.VelocityEnabled)
            {
                if (rate < preset.MinRate) rate = preset.MinRate;
                if (rate > preset.MaxRate) rate = preset.MaxRate;
            }

            ClipAssignment a = new ClipAssignment();
            a.Note = note;
            a.Clip = clip;
            a.SemitoneShift = semitones;
            a.PlaybackRate = rate;
            a.LengthSeconds = Math.Max(0.01, note.DurationSeconds);
            output.Add(a);
        }
        return output;
    }

    private ClipInfo Pick(NoteEventData note)
    {
        ClipInfo best = clips[0];
        double bestScore = Double.MinValue;
        for (int i = 0; i < clips.Count; i++)
        {
            ClipInfo clip = clips[i];
            double pitch = note.Note >= clip.LowNote && note.Note <= clip.HighNote ? 1.0 : 0.38;
            double duration = 1.0 / (1.0 + Math.Abs(note.DurationSeconds - Math.Min(note.DurationSeconds, clip.DurationSeconds)) * 4.0);
            double energy = 1.0 - Math.Abs(note.Velocity - clip.Energy);
            double channel = note.Channel == clip.ChannelHint ? 0.10 : 0.0;
            double score = pitch * preset.PitchWeight + duration * preset.DurationWeight + energy * preset.EnergyWeight + channel + random.NextDouble() * preset.RandomAmount;
            if (score > bestScore)
            {
                bestScore = score;
                best = clip;
            }
        }
        return best;
    }

    private ClipInfo ReadClip(string path, int index)
    {
        ClipInfo info = new ClipInfo();
        info.Path = path;
        info.DurationSeconds = 1.0;
        info.Energy = 0.35 + (index % 6) * 0.10;
        info.LowNote = 36 + (index % 5) * 8;
        info.HighNote = info.LowNote + 18;
        info.ChannelHint = index % 16;
        try
        {
            Media media = new Media(path);
            info.DurationSeconds = Math.Max(0.01, media.Length.ToMilliseconds() / 1000.0);
        }
        catch
        {
            info.DurationSeconds = 1.0;
        }
        return info;
    }
}

public class TimelineBuilder
{
    private Vegas vegas;
    private Preset preset;
    private Dictionary<int, VideoTrack> tracks = new Dictionary<int, VideoTrack>();
    private VideoTrack singleTrack;
    private EffectsEngine effects;

    public TimelineBuilder(Vegas vegasInstance, Preset selectedPreset)
    {
        vegas = vegasInstance;
        preset = selectedPreset;
        effects = new EffectsEngine(vegas, preset);
    }

    public void RemoveGeneratedTracks()
    {
        List<Track> remove = new List<Track>();
        foreach (Track track in vegas.Project.Tracks)
        {
            if (track.Name != null && track.Name.StartsWith("YTPMVGen V2", StringComparison.OrdinalIgnoreCase)) remove.Add(track);
        }
        for (int i = 0; i < remove.Count; i++) vegas.Project.Tracks.Remove(remove[i]);
    }

    public void AddAudioReference(string path)
    {
        try
        {
            AudioTrack audioTrack = new AudioTrack();
            audioTrack.Name = "YTPMVGen V2 - Reference Audio";
            vegas.Project.Tracks.Add(audioTrack);
            Media media = new Media(path);
            MediaStream stream = media.GetAudioStreamByIndex(0);
            AudioEvent audioEvent = new AudioEvent(Timecode.FromSeconds(0), media.Length);
            audioTrack.Events.Add(audioEvent);
            audioEvent.Takes.Add(new Take(stream));
        }
        catch
        {
            // Reference audio is helpful but not required for timeline generation.
        }
    }

    public void Build(List<ClipAssignment> assignments, AnalysisResult analysis)
    {
        for (int i = 0; i < assignments.Count; i++) AddEvent(assignments[i], i);
        if (preset.Visualization) AddVisualization(assignments);
    }

    private void AddEvent(ClipAssignment assignment, int index)
    {
        VideoTrack track = GetTrack(assignment.Note.Channel);
        VideoEvent ev = new VideoEvent(Timecode.FromSeconds(assignment.Note.StartSeconds), Timecode.FromSeconds(assignment.LengthSeconds));
        ev.Name = "YTPMVGen V2 ch" + assignment.Note.Channel.ToString(CultureInfo.InvariantCulture) + " note " + assignment.Note.Note.ToString(CultureInfo.InvariantCulture);
        ev.PlaybackRate = assignment.PlaybackRate;
        ev.Loop = true;
        track.Events.Add(ev);

        Media media = new Media(assignment.Clip.Path);
        MediaStream stream = media.GetVideoStreamByIndex(0);
        ev.Takes.Add(new Take(stream));
        effects.Apply(ev, assignment, index);
    }

    private VideoTrack GetTrack(int channel)
    {
        if (preset.TrackMode == "SingleTrack")
        {
            if (singleTrack == null)
            {
                singleTrack = new VideoTrack();
                singleTrack.Name = "YTPMVGen V2 - Generated";
                vegas.Project.Tracks.Add(singleTrack);
            }
            return singleTrack;
        }

        int id = channel;
        if (!tracks.ContainsKey(id))
        {
            VideoTrack track = new VideoTrack();
            track.Name = "YTPMVGen V2 - Channel " + id.ToString(CultureInfo.InvariantCulture);
            vegas.Project.Tracks.Add(track);
            tracks[id] = track;
        }
        return tracks[id];
    }

    private void AddVisualization(List<ClipAssignment> assignments)
    {
        for (int i = 0; i < assignments.Count; i++)
        {
            ClipAssignment a = assignments[i];
            string label = "ch" + a.Note.Channel.ToString(CultureInfo.InvariantCulture) + " n" + a.Note.Note.ToString(CultureInfo.InvariantCulture) + " shift " + a.SemitoneShift.ToString(CultureInfo.InvariantCulture);
            try
            {
                vegas.Project.Markers.Add(new Marker(Timecode.FromSeconds(a.Note.StartSeconds), label));
            }
            catch
            {
                // Some versions restrict marker creation from scripts; generation still succeeds.
            }
        }
    }
}

public class EffectsEngine
{
    private Vegas vegas;
    private Preset preset;
    private Random random;

    public EffectsEngine(Vegas vegasInstance, Preset selectedPreset)
    {
        vegas = vegasInstance;
        preset = selectedPreset;
        random = new Random(preset.RandomSeed + 811);
    }

    public void Apply(VideoEvent ev, ClipAssignment assignment, int index)
    {
        if (preset.FrameSliceEnabled && random.NextDouble() < preset.FrameSliceProbability)
        {
            double frameSeconds = 1.0 / 29.97;
            ev.Length = Timecode.FromSeconds(Math.Max(frameSeconds, frameSeconds * Math.Max(1, preset.FrameSliceFrames)));
            ev.Loop = true;
        }

        if (preset.StutterEnabled && random.NextDouble() < preset.StutterProbability)
        {
            ev.Length = Timecode.FromSeconds(Math.Max(0.01, preset.StutterSliceSeconds * Math.Max(1, preset.StutterRepeats)));
            ev.Loop = true;
        }

        if (preset.CookieCutterEnabled)
        {
            AddEffect(ev, "Cookie Cutter", preset.CookieCutterPreset);
            AddEffect(ev, "Sony Cookie Cutter", preset.CookieCutterPreset);
        }

        if (preset.TransformEnabled)
        {
            AddEffect(ev, "Pan/Crop", "");
            AddEffect(ev, "Sony Pan/Crop", "");
        }
    }

    private void AddEffect(VideoEvent ev, string name, string presetName)
    {
        try
        {
            PlugInNode plug = vegas.VideoFX.GetChildByName(name);
            if (plug == null) return;
            Effect effect = new Effect(plug);
            ev.Effects.Add(effect);
            if (presetName != null && presetName.Length > 0)
            {
                try { effect.Preset = presetName; }
                catch { }
            }
        }
        catch
        {
            // Effects vary by Vegas version and installed plug-ins.
        }
    }
}


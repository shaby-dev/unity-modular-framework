namespace ModularFramework
{
    public sealed class SequenceRound
    {
        public static readonly string[] Signals = { "Sun", "Moon", "Star" };
        private readonly string[][] rounds = {
            new[] { "Sun", "Moon", "Star" },
            new[] { "Moon", "Star", "Sun" },
            new[] { "Star", "Sun", "Moon" }
        };
        private Objectives objectives = new Objectives("Sun", "Moon", "Star");
        public int Round { get; private set; }
        public int Errors { get; private set; }
        public int Progress => objectives.Progress;
        public bool Won => Round == rounds.Length;
        public string Hint => Won ? "Complete" : string.Join("  >  ", rounds[Round]);
        public void Submit(string signal)
        {
            if (Won) return;
            if (!objectives.Submit(signal))
            {
                Errors++;
                objectives.Reset();
                return;
            }
            if (!objectives.Completed) return;
            Round++;
            if (!Won) objectives = new Objectives(rounds[Round]);
        }
    }
}

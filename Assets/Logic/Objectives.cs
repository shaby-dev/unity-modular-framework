using System;
using System.Collections.Generic;

namespace ModularFramework
{
    public sealed class Objectives
    {
        private readonly string[] steps;
        public int Progress { get; private set; }
        public bool Completed => Progress == steps.Length;
        public string Current => Completed ? null : steps[Progress];
        public event Action<int> Changed;

        public Objectives(params string[] ids)
        {
            if (ids == null || ids.Length == 0) throw new ArgumentException("Supply at least one objective.", nameof(ids));
            var unique = new HashSet<string>(StringComparer.Ordinal);
            foreach (string id in ids)
                if (string.IsNullOrWhiteSpace(id) || !unique.Add(id))
                    throw new ArgumentException("Objective IDs must be nonempty and unique.", nameof(ids));
            steps = (string[])ids.Clone();
        }

        public bool Submit(string id)
        {
            if (Completed || !string.Equals(id, Current, StringComparison.Ordinal)) return false;
            Progress++;
            Changed?.Invoke(Progress);
            return true;
        }

        public void Reset()
        {
            if (Progress == 0) return;
            Progress = 0;
            Changed?.Invoke(Progress);
        }
    }
}

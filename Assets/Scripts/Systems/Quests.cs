using System.Collections.Generic;
using UnityEngine;

namespace VerdantHollow
{
    /// <summary>
    /// The vow: four promises the warden made to this valley. They are small, physical jobs
    /// - light the ridge fire, rebuild the crossing, know five species, raise the marker.
    /// </summary>
    public class Quests : MonoBehaviour
    {
        public const int SpeciesTarget = 5;

        public bool SignalDone;
        public bool CrossingDone;
        public bool CairnDone;
        public bool VowComplete;

        public readonly HashSet<string> Species = new HashSet<string>();

        public static readonly Dictionary<string, string> Catalog = new Dictionary<string, string>
        {
            { "Bilberry", "Vaccinium myrtillus - low shrub, sweet blue-black berries, safe." },
            { "Chanterelle", "Cantharellus cibarius - apricot scent, blunt ridges instead of gills." },
            { "False chanterelle", "Hygrophoropsis aurantiaca - true thin gills, orange all through. Emetic." },
            { "Porcini", "Boletus edulis - fat white stalk, sponge under the cap. The best of the lot." },
            { "Sphagnum moss", "Sphagnum - holds twenty times its weight in water, and it is antiseptic." },
            { "Hard fern", "Blechnum spicant - evergreen fronds, deer browse it in hard winters." },
            { "Red deer", "Cervus elaphus - hinds in small groups, stags solitary in summer." },
            { "Carrion crow", "Corvus corone - all black, square tail, never far from the trail." },
            { "Brown trout", "Salmo trutta - holds in the cold riffles, rises at dusk." }
        };

        public int SpeciesCount { get { return Species.Count; } }

        public bool JournalDone { get { return Species.Count >= SpeciesTarget; } }

        public void LogSpecies(string name)
        {
            if (string.IsNullOrEmpty(name)) return;
            if (!Species.Add(name)) return;

            if (Game.Director != null) Game.Director.Notify("Journal: " + name);
            Check();
        }

        public void CompleteSignal()
        {
            if (SignalDone) return;
            SignalDone = true;
            if (Game.Director != null) Game.Director.Notify("The ridge fire burns again.");
            Check();
        }

        public void CompleteCrossing()
        {
            if (CrossingDone) return;
            CrossingDone = true;
            Check();
        }

        public void CompleteCairn()
        {
            if (CairnDone) return;
            CairnDone = true;
            Check();
        }

        void Check()
        {
            if (VowComplete) return;
            if (!SignalDone || !CrossingDone || !CairnDone || !JournalDone) return;
            VowComplete = true;
            if (Game.Director != null) Game.Director.OnVowKept();
        }

        public List<string> ObjectiveLines()
        {
            List<string> lines = new List<string>();
            lines.Add((SignalDone ? "[x] " : "[ ] ") + "Light the signal fire on the ridge");
            lines.Add((CrossingDone ? "[x] " : "[ ] ") + "Rebuild the river crossing");
            lines.Add((JournalDone ? "[x] " : "[ ] ") + "Enter " + SpeciesTarget + " species in the journal (" + Species.Count + "/" + SpeciesTarget + ")");
            lines.Add((CairnDone ? "[x] " : "[ ] ") + "Raise the warden's marker on the north cairn");
            return lines;
        }

        public List<string> JournalEntries()
        {
            List<string> lines = new List<string>();
            foreach (string s in Species)
            {
                string note;
                lines.Add(Catalog.TryGetValue(s, out note) ? s + "  -  " + note : s);
            }
            lines.Sort();
            return lines;
        }

        public void RestoreState(List<string> species, bool signal, bool crossing, bool cairn)
        {
            Species.Clear();
            if (species != null)
                for (int i = 0; i < species.Count; i++) Species.Add(species[i]);
            SignalDone = signal;
            CrossingDone = crossing;
            CairnDone = cairn;
            VowComplete = SignalDone && CrossingDone && CairnDone && JournalDone;
        }
    }
}

using System;
using UnityEngine;

namespace Demolition.Levels
{
    /// <summary>How many of each pickup a level hands out.</summary>
    [Serializable]
    public sealed class PickupBudget
    {
        public int dynamite = 3;
        public int axe = 1;
        public int wreckingBall = 1;
        /// <summary>Only placed in co-op.</summary>
        public int resurrect = 1;
    }

    /// <summary>
    /// A level as data (roadmap §5.2), read from <c>Assets/Content/&lt;Theme&gt;/Levels/*.json</c>.
    /// The pacing lists segment types left to right; <see cref="LevelGrammar"/> turns
    /// spec + seed into the same <see cref="LevelLayout"/> on every machine.
    /// </summary>
    [Serializable]
    public sealed class LevelSpec
    {
        public string id = "level";
        public string name = "LEVEL";
        public string theme = "Town";
        public int seed;
        /// <summary>Seconds; finishing faster earns the speed bonus. 0 = the time the camera
        /// takes to auto-scroll from spawn to finish, times <see cref="LevelLayout.ParShare"/> (see <see cref="LevelLayout.Par"/>).</summary>
        public float parTime;
        /// <summary>Camera auto-scroll speed (units/s) once pushed.</summary>
        public float scrollSpeed = 1.5f;
        /// <summary>Segment tokens: start, street, cluster:n, terrace:n, islands:n, yard:n,
        /// tower, gap, hill, plateau, sewer, gate, plated, high, breather, finish.</summary>
        public string[] pacing = { "start", "street", "cluster:2", "finish" };
        public PickupBudget pickups = new PickupBudget();
        /// <summary>Archetype ids allowed in this level; empty = all of the theme's.</summary>
        public string[] archetypes = new string[0];
        /// <summary>Breakable street props: crate, car, barrel, container. Empty = crate, car, barrel.</summary>
        public string[] props = new string[0];
        /// <summary>Job-sheet objectives pinned by id (<c>Objectives.Id</c>); the seed picks the rest.</summary>
        public string[] objectives = new string[0];
        /// <summary>The level's first so many buildings (props not counted) carry a spray-painted X on
        /// their weak point (<see cref="LevelLayout.WeakMark"/>): the campaign's first levels, for
        /// players who don't know yet that one hit can drop a building. 0 = none.</summary>
        public int weakMarks;

        public static LevelSpec FromJson(string json) => JsonUtility.FromJson<LevelSpec>(json);

        /// <summary>The same level with another seed (daily challenge, endless reroll).</summary>
        public LevelSpec WithSeed(int newSeed, string newId)
        {
            LevelSpec copy = FromJson(JsonUtility.ToJson(this));
            copy.seed = newSeed;
            copy.id = newId;
            copy.objectives = new string[0]; // pinned for the original's seed: a new seed picks its own sheet
            copy.weakMarks = 0; // paint is for a campaign level as written: never a daily, a ranked run, a reroll
            return copy;
        }
    }
}

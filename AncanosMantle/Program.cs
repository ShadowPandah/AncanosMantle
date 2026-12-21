// AI-generated Skyrim Special Edition Synthesis patcher.
using Mutagen.Bethesda;
using Mutagen.Bethesda.Plugins;
using Mutagen.Bethesda.Plugins.Records;
using Mutagen.Bethesda.Skyrim;
using Mutagen.Bethesda.Synthesis;

namespace AncanosMantle;

internal static class Program
{
    public static async Task<int> Main(string[] args)
    {
        if (args.Length == 0 || args[0] is "--help" or "-h")
        {
            Console.WriteLine("Ancano’s Mantle | Run from Synthesis for Skyrim Special Edition. See README.md.");
            return args.Length == 0 ? 2 : 0;
        }
        return await SynthesisPipeline.Instance.AddPatch<ISkyrimMod, ISkyrimModGetter>(Run)
            .SetTypicalOpen(GameRelease.SkyrimSE, "AncanosMantle.esp").Run(args);
    }

    static void Run(IPatcherState<ISkyrimMod, ISkyrimModGetter> state)
    {
        var mods = state.LoadOrder.ListedOrder.Where(x => x.Enabled && x.Mod != null && x.Mod.ModKey != state.PatchMod.ModKey)
            .Select(x => x.Mod!).ToArray();
        Apply(state.PatchMod, mods);
    }

    internal static int Apply(ISkyrimMod output, ISkyrimModGetter[] mods)
    {
        // Never change the format chosen by other patchers in a shared output.
        if (output.ModKey.ToString().Equals("AncanosMantle.esp", StringComparison.OrdinalIgnoreCase)
            && !output.EnumerateMajorRecords().Any(x => x.FormKey.ModKey == output.ModKey))
            output.IsSmallMaster = true;
        var donorIndex = Array.FindIndex(mods, m => Name(m).Equals(DonorName, StringComparison.OrdinalIgnoreCase));
        if (donorIndex < 0)
        {
            Console.WriteLine($"Skipped: {DonorName} is not enabled.");
            return 0;
        }
        var donorMod = mods[donorIndex];
        int written = 0, skipped = 0;
        foreach (var donor in donorMod.Npcs.Records)
        {
            var key = donor.FormKey;
            if (key != FormKey.Factory("01E7D7:Skyrim.esm")) continue;
            var history = mods.Where(m => m.Npcs.ContainsKey(key)).ToArray();
            var winnerMod = history[^1];
            int donorSlot = Array.IndexOf(history, donorMod);
            if (donorSlot <= 0 || !Competitors.Contains(Name(winnerMod)))
            {
                skipped++;
                continue;
            }
            var earlier = history.Take(donorSlot).ToArray();
            var later = history.Skip(donorSlot + 1).ToArray();
            if (earlier.Any(m => !Baselines.Contains(Name(m))) || later.Any(m => !Competitors.Contains(Name(m))))
            {
                skipped++;
                continue;
            }
            var baseline = earlier[^1].Npcs[key];
            var winner = winnerMod.Npcs[key];
            INpcGetter starting = output.Npcs.TryGetValue(key, out var previous) ? previous : winner;
            if (!MatchesIdentity(winner, starting) || !MatchesIdentity(donor, baseline) || later.Any(m => !MatchesIdentity(donor, m.Npcs[key])))
            {
                skipped++;
                continue;
            }
            var flags = new Dictionary<string, bool>();
            foreach (var (field, mask) in Fields)
            {
                bool allowed = !NpcMixIn.Equals(donor, baseline, mask) && NpcMixIn.Equals(starting, baseline, mask)
                    && later.All(m => NpcMixIn.Equals(m.Npcs[key], baseline, mask) || NpcMixIn.Equals(m.Npcs[key], donor, mask));
                flags.Add(field, allowed);
            }
            if (!flags.ContainsValue(true)) { skipped++; continue; }
            var selected = Mask(flags, false);
            var retained = Mask(flags, true);
            var before = starting.DeepCopy();
            var patched = output.Npcs.GetOrAddAsOverride(winner);
            patched.DeepCopyIn(donor, selected);
            if (!NpcMixIn.Equals(patched, donor, selected) || !NpcMixIn.Equals(patched, before, retained))
                throw new InvalidDataException($"Field verification failed for {key}.");
            written++;
        }
        Console.WriteLine($"Wrote {written} NPC override(s). Skipped {skipped} donor record(s).");
        return written;
    }

    const string DonorName = "CollegeOfWinterholdImmersive.esp";
    static readonly HashSet<string> Baselines = new(StringComparer.OrdinalIgnoreCase)
    {
        "Skyrim.esm", "Update.esm", "Dawnguard.esm", "HearthFires.esm", "Dragonborn.esm", "Unofficial Skyrim Special Edition Patch.esp"
    };
    static readonly HashSet<string> Competitors = new(StringComparer.OrdinalIgnoreCase)
    {
        "Cloaks&Capes.esp"
    };
    static string Name(ISkyrimModGetter mod) => mod.ModKey.ToString();

    static bool MatchesIdentity(INpcGetter x, INpcGetter y) =>
        !x.IsDeleted && !y.IsDeleted &&
        x.Template.FormKey.IsNull && y.Template.FormKey.IsNull &&
        x.Race.FormKey == y.Race.FormKey && x.WornArmor.FormKey == y.WornArmor.FormKey &&
        (((uint)x.Configuration.Flags ^ (uint)y.Configuration.Flags) & 1u) == 0;

    static readonly (string Name, Npc.TranslationMask Mask)[] Fields =
    [
        ("Configuration", new Npc.TranslationMask(false) { Configuration = true }),
        ("ActorEffect", new Npc.TranslationMask(false) { ActorEffect = true }),
        ("Perks", new Npc.TranslationMask(false) { Perks = true }),
        ("AIData", new Npc.TranslationMask(false) { AIData = true }),
        ("Packages", new Npc.TranslationMask(false) { Packages = true }),
        ("Class", new Npc.TranslationMask(false) { Class = true }),
        ("PlayerSkills", new Npc.TranslationMask(false) { PlayerSkills = true }),
    ];

    static Npc.TranslationMask Mask(Dictionary<string, bool> flags, bool remaining) => new(remaining)
    {
        Configuration = flags["Configuration"] != remaining,
        ActorEffect = flags["ActorEffect"] != remaining,
        Perks = flags["Perks"] != remaining,
        AIData = flags["AIData"] != remaining,
        Packages = flags["Packages"] != remaining,
        Class = flags["Class"] != remaining,
        PlayerSkills = flags["PlayerSkills"] != remaining,
    };
}

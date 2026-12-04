using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class SpellReworkCheck
{
    const string Output = "Verification/SpellRework";
    const float Tick = 1f / 120;
    static string Number(float value) => value.ToString("F3", CultureInfo.InvariantCulture);

    public static void Check()
    {
        var spells = AssetDatabase.FindAssets("t:BulletPattern", new[] { "Assets/STG/Data/Spells" })
            .Select(id => AssetDatabase.LoadAssetAtPath<BulletPattern>(AssetDatabase.GUIDToAssetPath(id)))
            .Where(spell => !spell.nonSpell).OrderBy(spell => spell.name).ToArray();
        if (spells.Length != 17 || spells.Select(spell => spell.design.mechanism).Distinct().Count() != 17)
            throw new Exception("Each of the 17 formal spell cards must own a distinct core mechanism.");

        var registry = AssetDatabase.LoadAssetAtPath<DanmakuRegistry>("Assets/STG/Data/Danmaku/Registry.asset");
        Directory.CreateDirectory(Output);
        var rows = new List<string>{"spell,maxSecondsBetweenPulses,firstContactLeft,firstContactCenter,firstContactRight,types,peak"};
        foreach (var spell in spells)
        {
            var design = spell.design;
            var phrase = design.timeline;
            if (!phrase || !phrase.HasPhrases || phrase.sections.Length < 3 || phrase.sections[1].start > 3.1f ||
                phrase.sections.Any(section => section.exitRule != SpellExitRule.Natural) ||
                !registry.types.Any(type => type.id == design.primaryType && type.sprite) ||
                !registry.types.Any(type => type.id == design.secondaryType && type.sprite))
                throw new Exception("Invalid phrase, transition or projectile registry: " + spell.name);

            float gap = 0;
            int peak = 0;
            var contacts = new List<string>();
            var types = new SortedSet<string>();
            bool falling = false, held = false, returned = false, warning = false, fired = false;
            foreach (float x in new[]{-2.75f, 0, 2.75f})
            {
                var world = new DanmakuWorld();
                Vector2 position = new Vector2(x, -3.7f);
                world.Reset(design, design.Level(DanmakuDifficulty.Normal), registry);
                float last = 0;
                float firstContact = -1;
                while (world.time < spell.duration)
                {
                    int oldPulses = world.emitted;
                    world.Step(Tick, position);
                    if (world.emitted > oldPulses)
                    {
                        gap = Mathf.Max(gap, world.time - last);
                        last = world.time;
                    }
                    if (firstContact < 0 && world.Clearance(position, position, .07f) < 0)
                        firstContact = world.time;
                    peak = Mathf.Max(peak, world.shots.Count);
                    if (world.shots.Count > phrase.maxShots || DanmakuWorld.ShotArea(world.shots) > phrase.maxThreatArea + .001f)
                        throw new Exception("Phrase exceeded configured budgets: " + spell.name);
                    foreach (var shot in world.shots)
                    {
                        types.Add(shot.type.id);
                        if (shot.motion != DanmakuMotion.Recall) continue;
                        falling |= shot.velocity.y < -.2f;
                        held |= shot.age >= shot.turnDelay && shot.age < shot.turnDelay + .35f && shot.velocity.magnitude < .001f;
                        returned |= shot.velocity.y > .2f;
                    }
                    foreach (var beam in world.beams)
                    {
                        types.Add("Laser");
                        if (beam.warning < 1.4f) throw new Exception("Short laser warning: " + spell.name);
                        warning |= !beam.Live;
                        fired |= beam.Live;
                    }
                }
                gap = Mathf.Max(gap, world.time - last);
                contacts.Add(firstContact < 0 ? "NONE" : Number(firstContact));
            }
            rows.Add(string.Join(",", spell.name, Number(gap), string.Join(",",contacts),
                string.Join("|",types), peak));
            if (design.mechanism == DanmakuMechanism.SecondMoon && !(falling && held && returned && warning && fired))
                throw new Exception("The second moon must descend, hold, return, warn and fire.");
        }
        File.WriteAllLines(Path.Combine(Output,"cadence.csv"),rows);
        if (rows.Skip(1).Any(row => float.Parse(row.Split(',')[1],CultureInfo.InvariantCulture) > 1.55f))
            throw new Exception("A Normal phrase has more than 1.55 seconds between actual emissions.");
        Debug.Log("SPELL_REWORK_CONTENT_OK");
    }

    public static void Retest()
    {
        Check();
        CurtainRouteCheck.Run(Output + "/Retest", "Campus_2", "Extra_1", "Temple_2");
    }

    public static void RetestVariety()=>CurtainRouteCheck.Run("Verification/Variety/Retest","Mountain_2","Lake_1","Campus_1","Final_2","Extra_1","Extra_3","Lake_2");

    public static void SearchVariety()=>CurtainRouteCheck.Run("Verification/Variety");

    public static void Search()
    {
        Check();
        CurtainRouteCheck.Run(Output);
    }
}


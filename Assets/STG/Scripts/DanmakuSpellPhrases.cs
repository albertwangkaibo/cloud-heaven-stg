using UnityEngine;

public partial class DanmakuWorld
{
    // Each card owns its phrase. Only the clock, shot creation and collision code are shared.
    int PhraseBeat => volley % design.timeline.pulseSpacing.Length;
    int PhraseNumber => volley / design.timeline.pulseSpacing.Length;
    int Bank => (PhraseNumber + (seed & 1)) % 2 == 0 ? 1 : -1;

    void StepPhrase(float dt, Vector2 player)
    {
        var timeline = design.timeline;
        currentPlayer = player;
        time += dt;
        int section = timeline.Section(time);
        if (sectionIndex >= 0 && section != sectionIndex && timeline.sections[sectionIndex].exitRule == SpellExitRule.Clear)
            ClearShots();
        sectionIndex = section;
        var movement = timeline.sections[section];
        bossAmplitude = movement.moveAmplitude;
        bossFrequency = movement.moveFrequency;
        boss = BossAt(time);

        birthBudget = Mathf.Max(0, timeline.maxShots - shots.Count);
        birthAreaBudget = Mathf.Max(0, timeline.maxThreatArea - ShotArea(shots));
        if (time >= nextFire)
        {
            nextFire += Mathf.Max(.2f, timeline.pulseSpacing[PhraseBeat] * level.interval * movement.pulseStretch);
            if (primary && permitFire && design.primaryEnabled) PerformPhrase();
            volley++;
        }
        AdvanceShots(dt);
        peak = Mathf.Max(peak, shots.Count);
    }

    void PerformPhrase()
    {
        int before = shots.Count + beams.Count;
        switch (design.mechanism)
        {
            case DanmakuMechanism.LastBell: LastBell(); break;
            case DanmakuMechanism.LoopCorridor: LoopCorridor(); break;
            case DanmakuMechanism.BambooEcho: BambooEcho(); break;
            case DanmakuMechanism.Switchback: Switchback(); break;
            case DanmakuMechanism.SecondMoon: SecondMoon(); break;
            case DanmakuMechanism.MirrorParallax: MirrorParallax(); break;
            case DanmakuMechanism.FailedExperiment: FailedExperiment(); break;
            case DanmakuMechanism.Elixir: Elixir(); break;
            case DanmakuMechanism.Upstream: Upstream(); break;
            case DanmakuMechanism.RainPools: RainPools(); break;
            case DanmakuMechanism.NineSeals: NineSeals(); break;
            case DanmakuMechanism.Seam: Seam(); break;
            case DanmakuMechanism.HomeLetter: HomeLetter(); break;
            case DanmakuMechanism.RiverMemory: RiverMemory(); break;
            case DanmakuMechanism.LastHand: LastHand(); break;
            case DanmakuMechanism.SlowAlley: SlowAlley(); break;
            case DanmakuMechanism.FacingBanks: FacingBanks(); break;
        }
        if (shots.Count + beams.Count > before) emitted++;
    }

    float Heading(Vector2 from, Vector2 to)
    {
        var delta = to - from;
        return Mathf.Atan2(delta.y, delta.x) * Mathf.Rad2Deg;
    }

    void Tone(Vector2 from, float angle, float speedFactor = 1, bool accent = false,
        DanmakuMotion motion = DanmakuMotion.Linear, float turn = 0, float delay = 1.2f, int burst = 0)
    {
        if (accent && (!secondary || !design.secondaryEnabled)) return;
        Add(from, angle, level.speed * speedFactor,
            accent ? design.secondaryType : design.primaryType,
            accent ? design.secondaryColor : design.primaryColor, motion, delay, turn, burst);
    }

    void Spray(Vector2 from, float angle, int count, float spacing, float speed = 1, bool accent = false)
    {
        for (int i = 0; i < count; i++)
            Tone(from, angle + (i - (count - 1) * .5f) * spacing, speed, accent);
    }

    bool Gate(float x, float center) => Mathf.Abs(x - center) < level.gap * .5f;
    float OscillatingGate(float amplitude, float rate) =>
        amplitude * Mathf.Sin(time * rate + (seed % 17) * .077f);
    float Column(int index, int count, float extent = 4.15f) =>
        Mathf.Lerp(-extent, extent, index / (float)(count - 1));

    void Refraction(Vector2 origin, Vector2 direction)
    {
        if (!secondary || !design.secondaryEnabled || beams.Count != 0 || Vector2.Distance(origin,currentPlayer) < .75f) return;
        beams.Add(new DanmakuBeam
        {
            origin = origin,
            dir = direction.normalized,
            warning = Mathf.Max(1.4f, level.warning) + 1f / 120,
            active = .38f,
            width = .09f
        });
    }

    // A radial petal is laid out around its emission point; it has no screen-wide row.
    void Rosette(Vector2 from, int petals, float phase, float spread, float radius, string tip,
        bool drift = false)
    {
        for (int i = 0; i < level.count; i++)
        {
            float angle = Column(i, level.count, spread);
            float lobe = .56f + .44f * Mathf.Cos(petals * angle * Mathf.Deg2Rad + phase);
            Vector2 origin = from + Dir(angle - 90) * (radius * lobe);
            if (lobe > .87f && secondary)
                Add(origin, -90 + angle, level.speed * (1.02f + lobe * .13f), tip, design.secondaryColor);
            else
                Tone(origin, -90 + angle, .69f + lobe * .31f, false,
                    drift ? DanmakuMotion.Drift : DanmakuMotion.Linear, Bank * 12, 1.6f);
        }
    }

    // Emit discrete curved arms. The hollow between two arms can be crossed.
    void SpiralArms(Vector2 origin, int arms, float phase, float speed, string tip)
    {
        for (int arm = 0; arm < arms; arm++)
        {
            float heading = phase + 360f * arm / arms;
            for (int bead = 0; bead < 3; bead++)
            {
                float angle = heading + Bank * bead * 10f;
                Vector2 point = origin + Dir(heading) * (.17f + bead * .22f);
                if (bead == 2 && secondary)
                    Add(point, angle, level.speed * speed * 1.08f, tip, design.secondaryColor);
                else
                    Tone(point, angle, speed * (.8f + bead * .11f), false,
                        DanmakuMotion.Drift, Bank * (12 + bead * 4), 1.5f);
            }
        }
    }

    void LastBell()
    {
        int beat = PhraseBeat;
        float hand = Bank * (24 - beat * 18);
        if (sectionIndex == 2) hand *= -1;
        Vector2 tower = new Vector2(Bank * (sectionIndex == 0 ? .72f : 1.35f), 3.75f);
        if (beat == 2)
            Spray(tower, Heading(tower, currentPlayer), 1 + 2 * level.aimedCount, 7, 1.24f, true);
        else
        {
            Spray(tower, -90 + hand, level.count, 7f, .91f);
            if (sectionIndex > 0) Tone(tower, -90 - hand, .68f);
        }
    }

    void LoopCorridor()
    {
        int side = (PhraseBeat + PhraseNumber) % 2 == 0 ? -1 : 1;
        Vector2 arch = new Vector2(side * (sectionIndex == 0 ? 1.68f : 2.25f), 3.8f);
        if (PhraseBeat == 2)
        {
            Spray(arch, Heading(arch, currentPlayer), 3, 13, .98f, true);
            return;
        }
        Rosette(arch, 3, side * (.7f + sectionIndex * .43f), 59, .55f, design.secondaryType, true);
    }

    void BambooEcho()
    {
        if (PhraseBeat == 2)
        {
            Vector2 node = new Vector2(sectionIndex == 0 ? 0 : Bank * 1.45f, 3.6f);
            Spray(node, Heading(node, currentPlayer), 1 + 2 * level.aimedCount, 5, 1.08f, true);
            return;
        }
        float gate = OscillatingGate(sectionIndex == 0 ? .8f : 1.25f, sectionIndex == 2 ? .66f : .44f) + (PhraseBeat == 0 ? -.24f : .24f);
        for (int i = 0; i < level.count; i++)
        {
            float x = Column(i, level.count);
            if (Gate(x, gate) || Mathf.Abs(Mathf.Abs(x - gate) - 2.85f) < .42f) continue;
            float y = 4.7f - .24f * Mathf.Abs(x - gate) - (i % 2) * .2f;
            Tone(new Vector2(x, y), -90 + Mathf.Sign(x - gate) * level.spread, PhraseBeat == 0 ? 1 : .94f);
        }
    }

    void Switchback()
    {
        int side = (PhraseBeat == 1 ? -Bank : Bank);
        if (PhraseBeat == 2)
        {
            Vector2 ridge = new Vector2(-side * 3.5f, 3.0f);
            Spray(ridge, -90 - side * (27 + sectionIndex * 5), 2 + level.aimedCount, 10, 1.25f, true);
            return;
        }
        for (int i = 0; i < level.count; i++)
        {
            float x = Column(i, level.count);
            if (Gate(x, side * 1.4f)) continue;
            float slope = side * x;
            float y = 4.62f - .25f * Mathf.Floor((4.3f + slope) * .72f);
            Tone(new Vector2(x, y), -90 + side * (8 + sectionIndex * 2), .93f + i % 3 * .047f);
        }
    }

    void SecondMoon()
    {
        int beat = PhraseBeat;
        if (beat == 2 && sectionIndex > 0)
        {
            Vector2 shore = new Vector2(Bank * 3.25f, 4.1f);
            Vector2 target = currentPlayer + Vector2.right * (sectionIndex == 2 ? -.22f * Bank : 0);
            Refraction(shore, target - shore);
            return;
        }
        float side = beat == 1 ? -Bank : Bank;
        Vector2 center = new Vector2(side * (sectionIndex == 0 ? 1.35f : 2.1f), 3.48f);
        for (int i = 0; i < level.count; i++)
        {
            float sweep = Mathf.Lerp(-58, 58, i / (float)(level.count - 1));
            if (Mathf.Abs(sweep - side * 14f) < 10) continue;
            Vector2 origin = center + Dir(-90 + sweep)*.85f;
            if (beat==1 && i%4==0 && secondary)
                Add(origin,-90+sweep*.76f,level.speed*.82f,"Ice",design.secondaryColor,
                    DanmakuMotion.Recall,2.38f+.11f*(i%3));
            else Tone(origin, -90+sweep*.76f, beat==1?.95f:1.08f,
                false, DanmakuMotion.Recall, delay: 2.38f+.11f*(i%3));
        }
    }

    void MirrorParallax()
    {
        int side = PhraseBeat == 0 ? Bank : -Bank;
        Vector2 surface = new Vector2(side * (sectionIndex == 0 ? 1.65f : 2.15f), 3.78f);
        if (PhraseBeat == 2)
        {
            Spray(surface, sectionIndex == 2 ? Heading(surface, new Vector2(0, -3.7f)) : -90 - side * 15,
                3 + sectionIndex * 2, 12, 1.11f, true);
            return;
        }
        Rosette(surface, 2, side * (PhraseBeat == 0 ? .86f : -1.11f), 57, .55f, "DewDrop", sectionIndex > 0);
    }

    void FailedExperiment()
    {
        int beat = PhraseBeat;
        float blank = Bank * (sectionIndex == 0 ? .95f : 1.52f);
        Vector2 stand = new Vector2(beat == 0 ? -1.75f : 1.75f, 3.55f);
        if (beat == 2)
        {
            Spray(stand, Heading(stand, currentPlayer), 1 + 2 * level.aimedCount, 10, 1.14f, true);
            return;
        }
        for (int i = 0; i < level.count; i++)
        {
            float x = Column(i, level.count);
            if (Gate(x, blank)) continue;
            bool unstable = (i + beat) % 3 == 0;
            float angle = Heading(stand, new Vector2(x, -2.8f));
            Tone(stand, angle, unstable ? .84f : 1.05f, false,
                unstable ? DanmakuMotion.Curve : DanmakuMotion.Linear,
                Mathf.Sign(x - blank) * (sectionIndex < 2 ? 17 : 25), 1.12f);
        }
    }

    void Elixir()
    {
        int beat = PhraseBeat;
        if (beat == 1 || beat == 3)
        {
            Vector2 vent = new Vector2((beat == 1 ? Bank : -Bank) * 2.45f, 3.82f);
            Spray(vent, -90 + (beat == 1 ? -Bank : Bank) * 24, level.count, 8, 1.04f, true);
            if (beat == 3 && sectionIndex > 0)
                Tone(vent, Heading(vent, new Vector2(2.75f * (PhraseNumber % 3 - 1), -3.7f)), 1.23f, true);
            return;
        }
        int mothers = sectionIndex == 0 ? 2 : 3;
        for (int i = 0; i < mothers; i++)
        {
            float angle = -90 + Column(i, mothers, 41) + Bank * (beat == 0 ? 8 : -11);
            Tone(boss, angle, .81f, false, DanmakuMotion.Burst, delay: beat == 0 ? 1.38f : 1.8f,
                burst: Mathf.Clamp(level.burstCount, 3, 6));
        }
    }

    void Upstream()
    {
        float path = OscillatingGate(1.62f, sectionIndex == 0 ? .48f : .68f);
        if (PhraseBeat == 2)
        {
            Vector2 head = new Vector2(path, 3.72f);
            Tone(head, Heading(head, currentPlayer), 1.24f, true);
            Tone(head + Vector2.right * .48f, -90, 1.17f, true);
            return;
        }
        int side = PhraseBeat == 0 ? -1 : 1;
        SpiralArms(new Vector2(path + side * 1.15f, 3.75f), level.count >= 14 ? 5 : 4,
            -90 + side * (14 + sectionIndex * 13) + PhraseNumber * 13, .94f, "JadeArrow");
    }

    void RainPools()
    {
        if (PhraseBeat == 2)
        {
            float x = Bank * (sectionIndex == 0 ? 2.65f : 1.75f);
            Tone(new Vector2(x, 4.1f), -90, 1, true, DanmakuMotion.Burst,
                delay: 1.55f, burst: Mathf.Clamp(level.burstCount, 3, 6));
            if (sectionIndex > 0) Tone(new Vector2(-x, 4.55f), -90, .93f, true,
                DanmakuMotion.Burst, delay: 1.95f, burst: 4);
            return;
        }
        for (int i = 0; i < level.count; i++)
        {
            float x = Column(i, level.count);
            float trough = OscillatingGate(1.44f, .60f) + (PhraseBeat == 0 ? .31f : -.31f);
            if (Mathf.Abs(x-trough) < level.gap*.58f) continue;
            bool drop = i % 4 == 0 && secondary;
            if (drop) Add(new Vector2(x, 4.8f), -86 - Bank * 4, level.speed * 1.06f, "DewDrop", design.secondaryColor);
            else Tone(new Vector2(x, 4.8f - (i % 4) * .22f), -86 - Bank * 4, 1 + .033f * (i % 4));
        }
    }

    void NineSeals()
    {
        if (PhraseBeat == 2)
        {
            Vector2 seal = boss + Vector2.right * Bank * 1.32f;
            Spray(seal, Heading(seal, currentPlayer) + Bank * 10, 5, 11, 1.09f, true);
            return;
        }
        int lobeCount = sectionIndex == 2 ? 5 : 3;
        Rosette(boss + Vector2.right * Bank * (PhraseBeat == 0 ? 1.0f : -1.0f),
            lobeCount, PhraseNumber * .46f + PhraseBeat * 1.17f, 78, .79f, "BronzeCoin", true);
    }

    void Seam()
    {
        int beat = PhraseBeat;
        float offset = (beat == 1 ? -Bank : Bank) * .85f + OscillatingGate(.61f, .48f);
        if (beat == 2 && sectionIndex > 0)
        {
            float landing = (sectionIndex == 2 ? 2.75f : 2.15f) * Mathf.Sin(PhraseNumber * Mathf.PI / 4f);
            Refraction(new Vector2(offset, 4.8f), new Vector2(landing-offset,-8.5f));
            return;
        }
        int side = beat == 0 ? Bank : -Bank;
        Vector2 bank = new Vector2(side * 2.85f, 3.92f);
        for (int i = 0; i < level.count; i++)
        {
            if (i % 6 == 3 || i % 6 == 4) continue;
            float heading = -90 - side * 24 + Column(i, level.count, 51);
            Tone(bank + Vector2.up * ((i % 3) * .14f), heading,
                i % 2 == 0 ? 1.07f : .8f, i % 2 != 0, DanmakuMotion.Drift,
                side * (sectionIndex == 0 ? 10 : 16), 1.8f);
        }
    }

    void HomeLetter()
    {
        if (PhraseBeat == 2)
        {
            Vector2 sender = new Vector2(-Bank * 2.7f, 4);
            Spray(sender, Heading(sender, currentPlayer) + (sectionIndex == 0 ? Bank * 8 : 0), 3 + level.aimedCount, 9, 1.3f, true);
            return;
        }
        float lane = OscillatingGate(1.53f, .42f);
        int count = PhraseBeat == 0 ? Mathf.Clamp(level.count / 2, 3, 6) : Mathf.Clamp(level.count - 3, 4, 9);
        for (int i = 0; i < count; i++)
        {
            float x = Column(i, count, 3.7f) + Bank * .17f;
            if (Gate(x, lane)) continue;
            Tone(new Vector2(x, 4.65f - Mathf.Abs(x - lane) * .15f), -90 + (PhraseBeat == 0 ? 0 : Bank * 6),
                PhraseBeat == 0 ? .60f : .94f, PhraseBeat != 0,
                PhraseBeat != 0 && sectionIndex > 0 ? DanmakuMotion.Curve : DanmakuMotion.Linear,
                (sectionIndex == 2 ? Mathf.Sign(x - lane) : Bank) * 16, 1.35f);
        }
    }

    void RiverMemory()
    {
        int side = PhraseBeat == 1 ? -Bank : Bank;
        Vector2 curve = new Vector2(side * 2.72f, 3.55f + .27f * PhraseBeat);
        if (PhraseBeat == 2 && sectionIndex > 0)
        {
            float wakeAngle = sectionIndex == 2 ? Heading(curve, new Vector2(0,-3.7f)) : -90 - side * 34;
            Spray(curve, wakeAngle, 3 + level.aimedCount, 10, 1.07f, true);
            return;
        }
        Rosette(curve, 3, side * (PhraseNumber * .52f + sectionIndex * .8f),
            56, .9f, "DewDrop", true);
    }

    void LastHand()
    {
        int beat = PhraseBeat;
        int side = beat == 1 || beat == 3 ? -Bank : Bank;
        Vector2 seat = new Vector2(side * (beat == 2 ? 3.7f : 2.9f), 4.1f - beat * .36f);
        if (beat == 3)
        {
            Spray(seat, Heading(seat, currentPlayer), 3 + level.aimedCount, 6, 1.25f, true);
            return;
        }
        for (int i = 0; i < level.count; i++)
        {
            float angle = -90 - side * (beat == 2 ? 39 : 21) + Column(i, level.count, 41);
            if (Mathf.Abs(angle + 90 + side * 13) < level.gap * 7) continue;
            Tone(seat, angle, .91f + ((i + beat) % 3) * .07f, beat == 2,
                sectionIndex == 2 && beat == 2 ? DanmakuMotion.Curve : DanmakuMotion.Linear, -side * 14);
        }
    }

    void SlowAlley()
    {
        if (PhraseBeat == 2)
        {
            Vector2 entrance = new Vector2(-Bank * 2.8f, 4.2f);
            float bell = sectionIndex == 2 ? Heading(entrance, new Vector2(0,-3.7f)) : -90 + Bank * 22;
            Spray(entrance, bell, 3 + level.aimedCount, 10, 1.25f, true);
            return;
        }
        int count = Mathf.Clamp(level.count / 2, 5, 10);
        int side = PhraseBeat == 0 ? Bank : -Bank;
        Vector2 alley = new Vector2(side * (sectionIndex == 2 ? 2.45f : 1.7f), 4.14f);
        for (int i = 0; i < count; i++)
        {
            float angle = -90 - side * 28 + Column(i, count, 49);
            if (i % 5 == 2) continue;
            Tone(alley + Dir(angle) * (.34f + (i % 3) * .19f), angle,
                .91f + (i % 3) * .06f, false, DanmakuMotion.HoldRelease);
        }
    }

    void FacingBanks()
    {
        int side = PhraseBeat % 2 == 0 ? Bank : -Bank;
        Vector2 edge = new Vector2(side * 3.65f, 3.66f - (PhraseBeat == 2 ? .55f : 0));
        float saddle = -90 - side * (PhraseBeat == 2 ? 28 : 37);
        if (PhraseBeat == 2 && sectionIndex > 0)
            Tone(new Vector2(-side * 2.75f, 4.38f),-90,1.14f,true);
        for (int i = 0; i < level.count; i++)
        {
            float arc = Column(i, level.count, 43);
            if (Mathf.Abs(arc - Bank * 13) < level.gap * 6.5f) continue;
            Tone(edge + Vector2.up * (.4f * Mathf.Cos(arc * Mathf.Deg2Rad * 2)), saddle + arc,
                .85f + .2f * Mathf.Cos(arc * Mathf.Deg2Rad * 2), PhraseBeat == 2, DanmakuMotion.Curve,
                side * (15 + sectionIndex * 6), PhraseBeat == 1 ? .95f : 1.48f);
        }
    }
}


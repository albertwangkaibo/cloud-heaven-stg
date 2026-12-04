using UnityEngine;

public partial class CloudHeaven
{
    enum CombatCue { ReimuShot, MarisaShot, Graze, Pickup, EnemyDown, Miss, Declaration, Capture, ReimuBomb, MarisaBomb, PowerUp, TimeWarning, HeavyDown }

    AudioClip[] combatClips;
    float grazeCueAt, pickupCueAt, enemyCueAt;

    void LoadCombatAudio()
    {
        var names = System.Enum.GetNames(typeof(CombatCue));
        combatClips = new AudioClip[names.Length];
        for (int i = 0; i < names.Length; i++)
            combatClips[i] = Resources.Load<AudioClip>("STG/Audio/Combat/" + names[i]);
    }

    void ResetCombatAudio()
    {
        grazeCueAt = pickupCueAt = enemyCueAt = 0;
        sfx.Stop();
    }

    void CombatSound(CombatCue cue, float volume)
    {
        var clip = combatClips[(int)cue];
        if (clip) sfx.PlayOneShot(clip, volume);
    }

    void CombatSound(CombatCue cue, float volume, ref float next, float interval)
    {
        if (simulationTime < next) return;
        next = simulationTime + interval;
        CombatSound(cue, volume);
    }
}

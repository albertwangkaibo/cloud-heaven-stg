using System;
using UnityEngine;
public enum SpellExitRule { Natural, Clear }
[Serializable]public class SpellEmitterCue {
 public string name;public DanmakuDesign pattern;public float start,stop=100,phase,angle;public Vector2 offset;
 public float period=5,onTime=3,delay,acceleration,activationDelay,secondTurnDelay,secondTurnAngle;public bool secondary;public int budget=80;
}
[Serializable]public class SpellSection {
 public string name,dodge;public float start;public int[] emitters;public SpellExitRule exitRule;
 public float moveAmplitude=1,moveFrequency=.45f,pulseStretch=1;
}
[CreateAssetMenu(menuName="Cloud Heaven/符卡内部时间轴")]
public class SpellTimeline:ScriptableObject {
 public float[] pulseSpacing;
 public bool HasPhrases=>pulseSpacing!=null&&pulseSpacing.Length>0;
 public SpellSection[] sections;public SpellEmitterCue[] emitters;public int maxShots=130;public float maxThreatArea=4;
 public int Section(float time){int index=0;for(int i=0;i<sections.Length;i++)if(time>=sections[i].start)index=i;return index;}
}

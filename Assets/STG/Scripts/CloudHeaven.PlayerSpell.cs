using UnityEngine;
public partial class CloudHeaven {
 public void HidePlayerSpellCutin(){if(cutin)cutin.SetActive(false);}
 public float InvincibilityRemaining=>invincibleUntil-simulationTime;
 public PlayerSpellController playerSpell;public bool PlayerSpellCanDamage=>!phaseTransition;
 public void CancelPlayerSpell(){if(playerSpell!=null&&playerSpell.active){playerSpell.Cancel();if(cutin)cutin.SetActive(false);invincibleUntil=Mathf.Min(invincibleUntil,simulationTime+.45f);}bombUntil=simulationTime;if(deathRing)deathRing.SetActive(false);}
 public void ErasePlayerSpellBullets(PlayerSpellController spell){EraseStagePlayerSpell(spell);foreach(var b in bullets)if(b.active&&!b.friendly&&!b.external&&spell.Covers(b.pos,b.radius)){spell.Erase(b.pos);b.Hide();}if(danmakuWorld!=null)EraseWorld(danmakuWorld,spell);foreach(var beam in beams)if(beam.go.activeSelf&&(spell.Covers(beam.origin)||spell.age<.35f))beam.go.SetActive(false);}
 void EraseWorld(DanmakuWorld world,PlayerSpellController spell){if(world.layers!=null){foreach(var child in world.layers)EraseWorld(child,spell);return;}foreach(var b in world.shots)if(b.alive&&spell.Covers(b.pos,b.radius+b.halfLength)){spell.Erase(b.pos);b.alive=false;}foreach(var b in world.beams)if(b.Alive&&(spell.Covers(b.origin)||spell.age<.35f))b.age=b.warning+b.active;}
}

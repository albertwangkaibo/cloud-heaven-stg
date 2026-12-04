using System;
using UnityEngine;
[Serializable] public class ArtEntry {public string key;public Sprite sprite;public string source;}
[CreateAssetMenu(menuName="Cloud Heaven/Art Catalogue")]
public class ArtCatalog : ScriptableObject {
 public ArtEntry[] entries;
 public Sprite Get(string key){if(entries==null)return null;foreach(var e in entries)if(e.key==key)return e.sprite;return null;}
}

using UnityEngine;
public class TitleChallengeLink:MonoBehaviour {
 public CloudHeaven game;public GameObject link;
 void Update(){if(link)link.SetActive(game.state=="Select"&&game.practice&&!game.IsSpellPractice);}
}

using UnityEngine;
using UnityEngine.EventSystems;
public class TitlePointer:MonoBehaviour,IPointerEnterHandler,IPointerClickHandler {
 public TitleScreen screen;public int index;
 public void OnPointerEnter(PointerEventData e){screen.Select(index,true);}
 public void OnPointerClick(PointerEventData e){if(e.button==PointerEventData.InputButton.Left){screen.Select(index,false);screen.Activate(index);}}
}

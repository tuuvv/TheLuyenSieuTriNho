using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public void playbutton(){
		Application.LoadLevel ("NameInput");//dieu huong qua screen nhap ten 
	}
	 public void guidebutton(){
		Application.LoadLevel ("Guide");//dieu huong qua screen guide 
	}
}
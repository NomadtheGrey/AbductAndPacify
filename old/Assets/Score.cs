using UnityEngine;
using System.Collections;

public class Score : MonoBehaviour {

    public int score;
    GUIText guiScore;
	// Use this for initialization
	void Start () {
        guiScore = gameObject.guiText;
	}
	
	// Update is called once per frame
	void Update () {
        guiScore.text = "Score: " + score.ToString();
	}

}

using UnityEngine;
using System.Collections;

public class Scorable : MonoBehaviour {

	public int scoreValue;
	// Use this for initialization
	void Start () {
		
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnDestroy()
	{
		Score currentScore = FindObjectOfType<Score>();
		if (currentScore == null) return;
		currentScore.score += scoreValue;
	}
}

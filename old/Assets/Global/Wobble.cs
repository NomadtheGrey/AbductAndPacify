using UnityEngine;
using System.Collections;

public class Wobble : MonoBehaviour {

	public float wobbleAmount;
	public Vector3 oldWobble;
	public Vector3 newWobble;

	// Use this for initialization
	void Start () {
	
	}

    
	// Update is called once per frame
	void Update () {
        
        newWobble = wobbleAmount * new Vector3(Mathf.PerlinNoise(Time.time, 0),
            Mathf.PerlinNoise(0,Time.time),
			0);
		gameObject.transform.position +=  newWobble - oldWobble;
        oldWobble = newWobble;
	}
}

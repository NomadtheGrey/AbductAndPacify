using UnityEngine;
using System.Collections;

public class AbductionBeam : MonoBehaviour {


	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

    void OnCollisionEnter(Collision coll)
    {
        Debug.Log("Detected collision with: " + coll.gameObject.name);
    }

    void OnTriggerEnter(Collider coll)
    {
        Debug.Log("Detected trigger-collision with: " + coll.gameObject.name);
    }
}

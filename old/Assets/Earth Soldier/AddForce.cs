using UnityEngine;
using System.Collections;

public class AddForce : MonoBehaviour {

    public float forceApplied;
	// Use this for initialization
	void Start () {
        rigidbody.AddForce(transform.forward * forceApplied);
	}
	
	// Update is called once per frame
	void Update () {
	
	}
}

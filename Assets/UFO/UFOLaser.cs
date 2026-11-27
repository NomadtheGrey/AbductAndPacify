using UnityEngine;
using System.Collections;

public class UFOLaser : MonoBehaviour {

	public Vector3 velocity;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update()
	{
		transform.position += velocity * Time.deltaTime;
	}

	void OnCollisionEnter(Collision coll)
	{
		Debug.Log("Detected collision with: " + coll.gameObject.name);
		
	}

}

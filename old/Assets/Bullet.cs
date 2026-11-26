using UnityEngine;
using System.Collections;

public class Bullet : MonoBehaviour {

	public float velocity;

	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
		transform.position += velocity * transform.forward * Time.deltaTime;
	}

    void OnCollisionEnter(Collision coll)
    {
        Destroy(gameObject);
    }
}

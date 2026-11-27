using UnityEngine;
using System.Collections;

public class CauseExplosion : MonoBehaviour {

	public GameObject explosion;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}
	void OnCollisionEnter(Collision coll)
	{
		//coll.gameObject.transform.position;

		if (explosion != null)
		{
			GameObject tempExplosion = (GameObject)Instantiate(explosion, gameObject.transform.position, Quaternion.identity);
			/*
			Vector3 center = tempExplosion.collider.bounds.center;
			Vector3 pos = tempExplosion.transform.position - center;
			tempExplosion.transform.position = pos;
			*/
		}
		//Destroy(gameObject);
	}
}

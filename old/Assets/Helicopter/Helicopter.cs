using UnityEngine;
using System.Collections;

public class Helicopter : MonoBehaviour {
	
	public float speed;
	public Vector3 direction = new Vector3(-1, 0, 0);
	public Vector3 wayPoint;

	public float absoluteLeft;
	
	// Use this for initialization
	void Start()
	{
		absoluteLeft = GameObject.FindObjectOfType<UFOMove>().absoluteLeft - 8;
	}
	
	// Update is called once per frame
	void Update () {
		Vector3 moveDistance = direction * speed * Time.deltaTime;
		
		/*
		if ((wayPoint - moveDistance).x > (moveDistance-transform.position).x){
			transform.position = new Vector3((moveDistance-transform.position).x,transform.position.y,transform.position.z);
			return;
		}
		*/
		transform.position += moveDistance;
		if (transform.position.x <= absoluteLeft)
		{
			GetComponent<Scorable>().scoreValue = 0;
			Destroy(gameObject);
		}

	}
}

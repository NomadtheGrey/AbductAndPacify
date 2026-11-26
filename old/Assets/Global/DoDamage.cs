using UnityEngine;
using System.Collections;

public class DoDamage : MonoBehaviour {

	public int damage;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
	
	}

	void OnCollisionEnter(Collision coll)
	{
        TakeDamage otherObject = coll.gameObject.GetComponent<TakeDamage>();
        if (otherObject==null){
            //Debug.Log("No <TakeDamage> Component: " + coll.gameObject.name);            
            return;
        }
        otherObject.TakeDamageAmount(damage);
		
	}
}

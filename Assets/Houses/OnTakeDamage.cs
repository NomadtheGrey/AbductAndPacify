using UnityEngine;
using System.Collections;

[RequireComponent(typeof(TakeDamage))]
public class OnTakeDamage : MonoBehaviour {

    public TakeDamage damageable;
    public GameObject produceOnDamage;
    public Transform locationToProduce;

    public int damagePrevious;
    public int damageCurrent;
    public bool mustDestroy;

	// Use this for initialization
	void Start () {
	    damageable = GetComponent<TakeDamage>();
	}
	
	// Update is called once per frame
	void Update () {
        damageCurrent = damageable.health;
        
        if ((damageCurrent < damagePrevious && !mustDestroy) || (damageCurrent <= 0 && mustDestroy))
        {        
            Instantiate(produceOnDamage, locationToProduce.position, Quaternion.identity);
        }
        damagePrevious = damageCurrent;
	}
}

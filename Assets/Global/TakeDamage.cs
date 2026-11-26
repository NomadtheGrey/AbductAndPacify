using UnityEngine;
using System.Collections;

public class TakeDamage : MonoBehaviour {

	public int health;
	public int maxHealth;

    public float startScale;
	public GradientColorKey colorKey;

	public GameObject healthBar;
	// Use this for initialization
	void Start () {
        health = maxHealth;
        if (healthBar == null) return;
        startScale = healthBar.transform.localScale.x;
        
	}
	
	// Update is called once per frame
	void Update () {
		if (health <= 0)
		{
			Destroy(gameObject);
			return;
		}
        if (healthBar == null) return;
		healthBar.transform.localScale = new Vector3(startScale* health / maxHealth, healthBar.transform.localScale.y, healthBar.transform.localScale.z);
	}

    public void TakeDamageAmount(int damage)
    {
        health -= damage;
    }
}

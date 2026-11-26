using UnityEngine;
using System.Collections;

[ExecuteInEditMode]
public class AutoGround : MonoBehaviour {

    public GameObject groundObject;
    public Vector3 colliderCenter;
    public Vector3 colliderExtents;
    public float offsetY;
    public float absoluteY;
	// Use this for initialization
	void Start () {
	
	}
	
	// Update is called once per frame
	void Update () {
        colliderCenter = collider.bounds.center;
        colliderExtents = collider.bounds.extents;
        //distance between object and collider center
        offsetY = transform.position.y - (collider.bounds.center.y - colliderExtents.y);
        
        absoluteY = groundObject.transform.position.y +  offsetY + groundObject.collider.bounds.extents.y *2;
        transform.position = new Vector3(transform.position.x,
                                         absoluteY,
                                         transform.position.z);    
	}
}

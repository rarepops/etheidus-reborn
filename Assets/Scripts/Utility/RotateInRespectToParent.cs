using UnityEngine;
using System.Collections;

public class RotateInRespectToParent : MonoBehaviour
{
	public bool rotateR = false;
	public float rpmR = 30;
	public bool rotateF = false;
	public float rpmF = 30;
	public bool rotateU = false;
	public float rpmU = 30;
	public float radius;
	public float radiusSpeed;
	

	void Update ()
    {
        Vector3 desiredPosition = transform.position;
        if(transform.parent != null)
        {
            if(rotateR)
            {
                transform.RotateAround(transform.parent.position, transform.parent.right, rpmR * 6 * Time.deltaTime);
            }
            if(rotateF)
            {
                transform.RotateAround(transform.parent.position, transform.parent.forward, rpmF * 6 * Time.deltaTime);
            }
            if(rotateU)
            {
                transform.RotateAround(transform.parent.position, transform.parent.up, rpmU * 6 * Time.deltaTime);
            }
            desiredPosition = (transform.position - transform.parent.position).normalized * radius + transform.parent.position;
        }
        else
        {
            if(rotateR)
            {
                transform.RotateAround(transform.position, transform.right, rpmR * 6 * Time.deltaTime);
            }
            if(rotateF)
            {
                transform.RotateAround(transform.position, transform.forward, rpmF * 6 * Time.deltaTime);
            }
            if(rotateU)
            {
                transform.RotateAround(transform.position, transform.up, rpmU * 6 * Time.deltaTime);
            }
        }


		transform.position = Vector3.MoveTowards(transform.position, desiredPosition, Time.deltaTime * radiusSpeed);
	}
}

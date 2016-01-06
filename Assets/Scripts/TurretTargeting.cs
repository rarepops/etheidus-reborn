using UnityEngine;
using System.Collections;

public class TurretTargeting : MonoBehaviour
{
    public float range;
    public Transform gun;
    public bool fire;
	public float fireRate;

	void Start ()
    {
        fire = false;
		StartCoroutine(Fire());
	}


    void Update ()
    {
        RaycastHit hit;
        Ray targetRay = new Ray(gun.position, gun.forward * range);

        Debug.DrawRay(gun.position, gun.forward * range, Color.red);
        if(Physics.Raycast(targetRay, out hit, range))
        {
            if(hit.collider.tag != "Player")
            {
                if(hit.collider.gameObject != null)
                {
                    fire = true;
                }
                else
                {
                    fire = false;
                }
            }
        }
    }

	IEnumerator Fire ()
	{
		while(true)
		{
			if(fire)
			{

			}


			yield return new WaitForSeconds(60 / fireRate);
		}
	}
}

using UnityEngine;
using System.Collections;

public class Turret : MonoBehaviour
{
	public GameObject projectile;
	public GameObject target;

	public bool fireAllBarrels;
	public float fireRate;
	[Range(1, 20)]
	public int bulletCount;

	[Range(1, 179)]
	public float angle;
	public float baseRange;
	public bool advancedTargeting;


	void Start ()
	{

	}
	
	void Update ()
	{

	}
}

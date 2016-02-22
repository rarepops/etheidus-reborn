using UnityEngine;
using System.Collections.Generic;

public class Scanner : MonoBehaviour
{
	public Radar radar;
	public SphereCollider sphereCollider;
	public List<Collider> triggerList = new List<Collider>();

	void Awake ()
	{
		if (sphereCollider == null)
		{
			SphereCollider sc = GetComponent<SphereCollider>();
			if (sc == null)
			{
				sc = gameObject.AddComponent<SphereCollider>();
			}
			sphereCollider = sc;
		}
	}

	void OnTriggerEnter (Collider col)
	{
		if (!triggerList.Contains(col))
		{
			triggerList.Add(col);
		}
	}
	
	void OnTriggerExit (Collider col)
	{
		if (triggerList.Contains(col))
		{
			triggerList.Remove(col);
		}
	}
}

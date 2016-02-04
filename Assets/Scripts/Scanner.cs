using UnityEngine;
using System.Collections.Generic;

public class Scanner : MonoBehaviour
{
	public SphereCollider sphereCollider;
	public List<Collider> triggerList = new List<Collider>();
	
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

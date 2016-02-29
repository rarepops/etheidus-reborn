using UnityEngine;
using System.Collections.Generic;

public class DamageManager : MonoBehaviour
{
	public Dictionary<GameObject, float> damageDictionary=new Dictionary<GameObject, float>();
	public float cyclesPerSecond = 2;

	private bool isCleaning;


	void OnEnable ()
	{
		InvokeRepeating("Cleanup", 0, 1 / cyclesPerSecond);
	}

	void OnDisable ()
	{
		CancelInvoke("Cleanup");
	}

	public void AddToDictionary (GameObject obj, float amount)
	{
		if (obj != null)
		{
			if (damageDictionary.ContainsKey(obj))
			{
				damageDictionary[obj] += amount;
			}
			else
			{
				damageDictionary.Add(obj, amount);
			}
		}
	}

	void Cleanup ()
	{
		if (!isCleaning)
		{
			isCleaning = true;
			int n = 0;
			List<GameObject> tmpList = new List<GameObject>(damageDictionary.Count);
			foreach (GameObject tmp in damageDictionary.Keys)
			{
				if (tmp == null)
				{
					tmpList.Add(tmp);
					++n;
				}
			}
			for (int i = n - 1; i >= 0; i--)
			{
				damageDictionary.Remove(tmpList[i]);
			}
			isCleaning = false;
		}
	}
}

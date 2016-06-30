using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Manages the damage that is dealt to the object in question.
/// </summary>
/// TODO: 1) Implement a way to change standing towards an entity if fired upon (% based)
/// TODO: 2) Implement a way to monitor damage taken from collisions
public class DamageManager : MonoBehaviour
{
	private SystemsManager _sm;
	public SystemsManager sm
	{
		get
		{
			return _sm;
		}
		set
		{
			_sm = value;
		}
	}

	private Dictionary<GameObject, float> damageDictionary=new Dictionary<GameObject, float>();

	[SerializeField()]
	private float _cyclesPerSecond = 2;
	public float cyclesPerSecond
	{
		get
		{
			return _cyclesPerSecond;
		}
		set
		{
			_cyclesPerSecond = value;
		}
	}

	private bool _isCleaning;


	void OnEnable ()
	{
		InvokeRepeating("Cleanup", 0, 1 / _cyclesPerSecond);
	}

	void OnDisable ()
	{
		CancelInvoke("Cleanup");
	}

	public void MonitorDamage (GameObject obj, float amount)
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
		if (!_isCleaning)
		{
			_isCleaning = true;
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
			_isCleaning = false;
		}
	}
}

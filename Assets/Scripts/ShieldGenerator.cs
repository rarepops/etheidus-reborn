using UnityEngine;
using UnityEngine.UI;

[System.Serializable()]
public class ShieldGenerator : MonoBehaviour
{
	[SerializeField()]
	public ShieldGeneratorC shieldGenerator;

	[SerializeField()]
	private float _deltaUnitsPerSecond;
	public float deltaUnitsPerSecond
	{
		get
		{
			return _deltaUnitsPerSecond;
		}
		set
		{
			_deltaUnitsPerSecond = value;
		}
	}

	public float calculatedUnitsPerSecond
	{
		get
		{
			return shieldGenerator.baseUnitsPerSecond + deltaUnitsPerSecond;
		}
	}

	[SerializeField()]
	private float _regenTimeDisabled;
	public float regenTimeDisabled
	{
		get
		{
			return _regenTimeDisabled;
		}
		set
		{
			_regenTimeDisabled = value;
		}
	}

	public bool isRegenDisabled
	{
		get
		{
			return regenTimeDisabled > 0 ? true : false;
		}
	}

	private float _tmpUnits;

	private bool _wasDisabled;

	void Update ()
	{
		if (shieldGenerator.currentCapacity <= 0 && !_wasDisabled)
		{
			DisableRegen(5);
		}

		if (isRegenDisabled)
		{
			regenTimeDisabled -= Time.deltaTime;
		}
		else
		{
			if (_wasDisabled == true)
			{
				EnableRegen();
			}
			AddUnits(calculatedUnitsPerSecond * Time.deltaTime);
		}
	}

	public void EnableRegen ()
	{
		regenTimeDisabled = 0;
		AddUnits(_tmpUnits);
		_tmpUnits = 0;
		_wasDisabled = false;
	}

	public void DisableRegen (float time)
	{
		if (shieldGenerator.currentCapacity < 0)
		{
			shieldGenerator.currentCapacity = 0;
		}
		regenTimeDisabled = time;
		_tmpUnits = time * shieldGenerator.maxCapacity / 120;
		_wasDisabled = true;
	}

	public void AddUnits (float units)
	{
		shieldGenerator.currentCapacity += units;
		if (shieldGenerator.currentCapacity > shieldGenerator.maxCapacity)
		{
			shieldGenerator.currentCapacity = shieldGenerator.maxCapacity;
		}
	}

	public void RemoveUnits (float units)
	{
		if (HasCapacity(units))
		{
			shieldGenerator.currentCapacity -= units;
		}
		else
		{
			shieldGenerator.currentCapacity = 0;
			DisableRegen(5);
		}
	}

	public bool HasCapacity (float units)
	{
		if (shieldGenerator.currentCapacity - units > 0)
		{
			return true;
		}
		return false;
	}

	//public float maxCapacity;
	//[SerializeField()]
	//private float currentCapacity;
	//[SerializeField()]
	//private float currentMaxCapacity;

	//public float restartTimer;
	//public float unitsPerSecond;
	//public float powerDrain;
	//private IEnumerator restartTimed;
	//private float extraDisableTime;

	//void Start ()
	//{
	//	restartTimed = RestartAfterSeconds();
	//	currentCapacity = 0;
	//	currentMaxCapacity = maxCapacity;
	//}

	//void Update ()
	//{
	//	if (!IsDisabled() && extraDisableTime != 0)
	//	{
	//		StartCoroutine(DisableSeconds(extraDisableTime));
	//	}
	//	if (currentCapacity < 0)
	//	{
	//		currentCapacity = 0;
	//		if (IsUpdating() && (!IsRestarting() || !IsDisabled()))
	//		{
	//			restartTimed = RestartAfterSeconds();
	//			StartCoroutine(restartTimed);
	//		}
	//	}
	//	if (currentCapacity != 0 && IsDisabled())
	//	{
	//		currentCapacity = 0;
	//	}
	//}

	//void OnEnable ()
	//{
	//	StartAddUnitCycle();
	//}

	//void OnDisable ()
	//{
	//	StopAddUnitCycle();
	//}

	//public void AddUnitCycle ()
	//{
	//	if (IsDisabled() || IsRestarting() || IsRechargeDisabled())
	//	{
	//		return;
	//	}
	//	float unitsPerCycle = unitsPerSecond / sm.cyclesPerSecond;
	//	if (IsRechargeDisabled())
	//	{
	//		unitsPerCycle = 0;
	//	}
	//	AddUnits(unitsPerCycle);
	//	SetUpdating(true);
	//}

	//void RestartImmediate ()
	//{
	//	StopAddUnitCycle();
	//	StartAddUnitCycle();
	//}

	//IEnumerator RestartAfterSeconds ()
	//{
	//	SetRestarting(true);
	//	StopAddUnitCycle();
	//	yield return new WaitForSeconds(restartTimer);
	//	if (!IsDisabled())
	//	{
	//		StartAddUnitCycle();
	//	}
	//	SetRestarting(false);
	//}

	//IEnumerator DisableSeconds (float timeDisable)
	//{
	//	extraDisableTime = 0;
	//	SetDisabled(true);
	//	StopAddUnitCycle();
	//	float savedCapacity = currentCapacity;
	//	currentCapacity = 0;
	//	yield return new WaitForSeconds(timeDisable);
	//	AddUnits(savedCapacity);
	//	StartAddUnitCycle();
	//	SetDisabled(false);
	//}

	//public void AddUnits (float units)
	//{
	//	currentCapacity += units;
	//	if (currentCapacity > currentMaxCapacity)
	//	{
	//		currentCapacity = currentMaxCapacity;
	//	}
	//}

	//public void RemoveUnits (float units)
	//{
	//	if (HasCapacity(units))
	//	{
	//		currentCapacity -= units;
	//	}
	//	else
	//	{
	//		currentCapacity = -1;
	//	}
	//}

	//void StartAddUnitCycle ()
	//{
	//	if (!IsUpdating())
	//	{
	//		SetUpdating(true);
	//	}
	//}

	//void StopAddUnitCycle ()
	//{
	//	if (IsUpdating())
	//	{
	//		SetUpdating(false);
	//	}
	//}

	//public bool HasCapacity (float units)
	//{
	//	if (currentCapacity - units > 0)
	//	{
	//		return true;
	//	}
	//	return false;
	//}

	//public float Level ()
	//{
	//	return currentCapacity;
	//}

	//public float Percentage ()
	//{
	//	return currentCapacity / maxCapacity;
	//}


	////TESTING METHODS

	//public void AddBattery ()
	//{
	//	float power = 200f;
	//	if (currentCapacity < currentMaxCapacity && !IsDisabled())
	//	{
	//		if (IsRestarting())
	//		{
	//			SetRestarting(false);
	//			StopCoroutine(restartTimed);
	//			RestartImmediate();
	//		}
	//		AddUnits(power);
	//	}
	//}

	//public void DisableFor4Seconds ()
	//{
	//	if (IsDisabled())
	//	{
	//		extraDisableTime += 4;
	//	}
	//	else
	//	{
	//		StartCoroutine(DisableSeconds(4));
	//	}
	//	//return true;
	//}
}

using UnityEngine;

public class TurretRotation : MonoBehaviour
{
	public TurretManager TM;

	private Quaternion qForward;
	private Quaternion qGunStart;
	
	private float startingGunAngle;


	void Awake ()
	{
		TM = GetComponent<TurretManager>();
	}

	void Start ()
	{
		float tmpAngle = TM.gun.transform.localEulerAngles.x;
		if (tmpAngle > 0)
		{
			startingGunAngle = tmpAngle - 360;
		}
		else
		{
			startingGunAngle = tmpAngle;
		}
		qGunStart = TM.gun.transform.localRotation;
	}

	void Update ()
	{
		if (TM.isAttached)
		{
			if (TM.target != null)
			{
				LookAtTarget(TM.target);
#if UNITY_EDITOR
				Debug.DrawRay(TM.gun.transform.position, TM.target.transform.position - TM.gun.transform.position, new Color(1f, 0.5f, 0f, 0.5f));
#endif
			}
			else
			{
				ParkTurret();
				ParkGun();
			}
		}
	}

	public bool CanTurretLook (GameObject target, out Quaternion qTurret)
	{
		float uodT = Vector3.Dot(transform.parent.up, target.transform.position - transform.position); //up or down in respect to the turret

		qForward = Quaternion.LookRotation(transform.parent.forward, transform.parent.up);
		Vector3 planePoint = target.transform.position - transform.up * uodT;
		qTurret = Quaternion.LookRotation(planePoint - transform.position, transform.up);
		if (Quaternion.Angle(qTurret, qForward) <= TM.maxTurretAngle)
		{
			return true;
		}
		return false;
	}

	public bool CanGunLook (GameObject target, float uodG, out Quaternion qGun)
	{
		// TODO: Find out why the rotation of the Gun won't go past +-90 *
		float fobG = Vector3.Dot(transform.parent.forward, target.transform.position - TM.gun.transform.position); //front or back in respect to the gun

		Vector3 planePoint = target.transform.position - transform.up * uodG;
		Vector3 relativeTargetPositionGun = new Vector3(0.0f, uodG, (planePoint - TM.gun.transform.position).magnitude);
		qGun = Quaternion.LookRotation(relativeTargetPositionGun);
		if (Quaternion.Angle(qGun, qGunStart) <= TM.turret.maxGunAngle)
		{
			return true;
		}
		return false;
	}

	private void LookAtTarget (GameObject target)
	{
		RotateTurret(target);
		RotateGun(target);
	}

	private void RotateTurret (GameObject target)
	{
		Quaternion qTurret;

		float lorT = Vector3.Dot(transform.parent.right, target.transform.position - transform.position); //left or right in respect to the turret


		if (CanTurretLook(target, out qTurret))
		{
			transform.rotation = Quaternion.RotateTowards(transform.rotation, qTurret, TM.turret.turretDegreesPerSecond * Time.deltaTime);
		}
		else
		{
			Quaternion qClampBase;
			if (lorT > 0)
			{
				qClampBase = Quaternion.AngleAxis(TM.maxTurretAngle, Vector3.up);
			}
			else
			{
				qClampBase = Quaternion.AngleAxis(-TM.maxTurretAngle, Vector3.up);
			}
			transform.localRotation = Quaternion.RotateTowards(transform.localRotation, qClampBase, TM.turret.turretDegreesPerSecond * Time.deltaTime);
		}
	}

	private void RotateGun (GameObject target)
	{
		Quaternion qGun;

		float uodG = Vector3.Dot(transform.parent.up, target.transform.position - TM.gun.transform.position); //up or down in respect to the gun


		if (CanGunLook(target, uodG, out qGun))
		{
			TM.gun.transform.localRotation = Quaternion.RotateTowards(TM.gun.transform.localRotation, qGun, TM.turret.gunDegreesPerSecond * Time.deltaTime);
		}
		else
		{
			Quaternion qClampGun;
			if (uodG > 0)
			{
				qClampGun = Quaternion.AngleAxis(startingGunAngle - TM.turret.maxGunAngle, Vector3.right); //max angle (up)
			}
			else
			{
				qClampGun = Quaternion.AngleAxis(startingGunAngle + TM.turret.maxGunAngle, Vector3.right); //min angle (down)
			}
			TM.gun.transform.localRotation = Quaternion.RotateTowards(TM.gun.transform.localRotation, qClampGun, TM.turret.gunDegreesPerSecond * Time.deltaTime);
		}
	}

	private void ParkTurret ()
	{
		transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.identity, TM.turret.gunDegreesPerSecond * Time.deltaTime);
	}

	private void ParkGun ()
	{
		TM.gun.transform.localRotation = Quaternion.RotateTowards(TM.gun.transform.localRotation, Quaternion.identity, TM.turret.gunDegreesPerSecond * Time.deltaTime);
	}
}
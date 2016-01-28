using UnityEngine;
using System.Collections;

public class TurretRotation : MonoBehaviour
{
	public Turret turret;

	private Quaternion qTurret;
	private Quaternion qTurretStart;
	private Quaternion qGun;
	private Quaternion qGunStart;

	private Quaternion qTurretStartL;

	[Range(1, 180)]
	public float maxTurretAngle;
	private Vector3 planePoint;
	private float startingGunAngle;

	void Start ()
	{
		float tmpAngle = turret.gun.transform.localEulerAngles.x;
		if (tmpAngle > 0)
		{
			startingGunAngle = tmpAngle - 360;
		}
		else
		{
			startingGunAngle = tmpAngle;
		}
		qGunStart = turret.gun.transform.localRotation;
		qTurretStart = transform.rotation;
		qTurretStartL = transform.localRotation;
	}

	void Update ()
	{
		if (turret.target != null)
		{
			float uodT = Vector3.Dot(transform.parent.up, turret.target.transform.position - transform.position); //up or down in respect to the turret
			float uodG = Vector3.Dot(transform.parent.up, turret.target.transform.position - turret.gun.transform.position); //up or down in respect to the gun
			float lor = Vector3.Dot(transform.parent.right, turret.target.transform.position - transform.position); //left or right in respect to the turret's right vector
																													//float fob = Vector3.Dot(transform.parent.forward, turret.target.transform.position - transform.position); //front or back in respect to the turret's front vector

			planePoint = turret.target.transform.position - transform.up * uodT;

			qTurret = Quaternion.LookRotation(planePoint - transform.position, transform.up);

			//print(Quaternion.Angle(qTurret, qTurretStart));
			//print(Quaternion.Angle(qTurret, qTurretStartL));
			//print(Quaternion.Angle(qTurret, qTurretStartP));

			if (Quaternion.Angle(qTurret, qTurretStart) <= maxTurretAngle)
			{
				//transform.rotation = Quaternion.RotateTowards(transform.rotation, qTurret, turret.degreesPerSecond * Time.deltaTime);
			}
			else
			{
				Quaternion qClampBase;
				if (lor > 0)
				{
					qClampBase = Quaternion.AngleAxis(maxTurretAngle, transform.parent.up);
				}
				else
				{
					qClampBase = Quaternion.AngleAxis(-maxTurretAngle, transform.parent.up);
				}
				Debug.DrawRay(transform.position, transform.parent.up * 5, Color.red);
				//transform.rotation = Quaternion.RotateTowards(transform.rotation, qClampBase, turret.degreesPerSecond * Time.deltaTime);
			}

			Vector3 v3 = new Vector3(0.0f, uodG, (planePoint - transform.position).magnitude);
			qGun = Quaternion.LookRotation(v3);

			//print(Quaternion.Angle(qGunStart, qGun));
			if (Quaternion.Angle(qGunStart, qGun) <= turret.maxGunAngle)
			{
				turret.gun.transform.localRotation = Quaternion.RotateTowards(turret.gun.transform.localRotation, qGun, turret.degreesPerSecond * Time.deltaTime);
			}
			else
			{
				Quaternion qClampGun;
				if (uodG > 0)
				{
					qClampGun = Quaternion.AngleAxis(-turret.maxGunAngle + startingGunAngle, Vector3.right); //max angle (up)
				}
				else
				{
					qClampGun = Quaternion.AngleAxis(turret.maxGunAngle + startingGunAngle, Vector3.right); //min angle (down)
				}
				turret.gun.transform.localRotation = Quaternion.RotateTowards(turret.gun.transform.localRotation, qClampGun, turret.degreesPerSecond * Time.deltaTime);
			}
		}
		else
		{
			//turret.gun.transform.localRotation = Quaternion.RotateTowards(turret.gun.transform.localRotation, Quaternion.identity, turret.degreesPerSecond * Time.deltaTime);
			transform.localRotation = Quaternion.RotateTowards(transform.localRotation, qTurretStart, turret.degreesPerSecond * Time.deltaTime);
		}
	}

	float CrossDot (Vector3 fwd, Vector3 targetDir, Vector3 up)
	{
		Vector3 perp = Vector3.Cross(fwd, targetDir);
		return Vector3.Dot(perp, up);
		;
	}
}
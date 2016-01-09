using UnityEngine;
using System.Collections;

public class TurretRotation : MonoBehaviour
{
    public Turret turret;

	private Quaternion qTurret;
    private Quaternion qGun;
    private Quaternion qGunStart;
    private Transform trans;

	void Start ()
    {
        trans = transform;
        qGunStart = turret.gun.transform.transform.localRotation;
    }

    void Update ()
    {
        if(turret.target != null)
        {
            float distanceToPlane = Vector3.Dot(trans.up, turret.target.transform.position - trans.position);
            Vector3 planePoint = turret.target.transform.position - trans.up * distanceToPlane;

            qTurret = Quaternion.LookRotation(planePoint - trans.position, transform.up);
            transform.rotation = Quaternion.RotateTowards(transform.rotation, qTurret, turret.degreesPerSecond * Time.deltaTime);
			distanceToPlane = Vector3.Dot(trans.up, turret.target.transform.position - turret.gun.transform.position);
			var v3 = new Vector3(0.0f, distanceToPlane, (planePoint - transform.position).magnitude);
            qGun = Quaternion.LookRotation(v3);

            if(Quaternion.Angle(qGunStart, qGun) <= turret.maxGunAngle)
            {
                turret.gun.transform.localRotation = Quaternion.RotateTowards(turret.gun.transform.localRotation, qGun, turret.degreesPerSecond * Time.deltaTime);
            }

        }
        else
        {
			turret.gun.transform.localRotation = Quaternion.RotateTowards(turret.gun.transform.localRotation, Quaternion.identity, turret.degreesPerSecond * Time.deltaTime);
        }
    }
}

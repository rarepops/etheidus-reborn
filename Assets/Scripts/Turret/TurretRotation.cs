using UnityEngine;
using System.Collections;

public class TurretRotation : MonoBehaviour
{
    public TurretSystemsManager TSM;

    private Quaternion qTurret;
    private Quaternion qGun;
    private Quaternion qGunStart;

    private Vector3 planePoint;
    private float startingGunAngle;

    void Start ()
    {
        float tmpAngle = TSM.gun.transform.localEulerAngles.x;
        if(tmpAngle > 0)
        {
            startingGunAngle = tmpAngle - 360;
        }
        else
        {
            startingGunAngle = tmpAngle;
        }
        qGunStart = TSM.gun.transform.localRotation;
    }

    void Update ()
    {
        if(TSM.target != null)
        {
            float uodT = Vector3.Dot(transform.parent.up, TSM.target.transform.position - transform.position); //up or down in respect to the turret
            float uodG = Vector3.Dot(transform.parent.up, TSM.target.transform.position - TSM.gun.transform.position); //up or down in respect to the gun
            float lor = Vector3.Dot(transform.parent.right, TSM.target.transform.position - transform.position); //left or right in respect to the turret's right vector
                                                                                                                 //float fob = Vector3.Dot(transform.parent.forward, turret.target.transform.position - transform.position); //front or back in respect to the turret's front vector

            planePoint = TSM.target.transform.position - transform.up * uodT;

            qTurret = Quaternion.LookRotation(planePoint - transform.position, transform.up);
            Quaternion qForward = Quaternion.LookRotation(transform.parent.forward, transform.parent.up);

            if(Quaternion.Angle(qTurret, qForward) <= TSM.turret.maxTurretAngle)
            {
                transform.rotation = Quaternion.RotateTowards(transform.rotation, qTurret, TSM.turret.turretDegreesPerSecond * Time.deltaTime);
            }
            else
            {
                Quaternion qClampBase;
                if(lor > 0)
                {
                    qClampBase = Quaternion.AngleAxis(TSM.maxTurretAngle, Vector3.up);
                }
                else
                {
                    qClampBase = Quaternion.AngleAxis(-TSM.maxTurretAngle, Vector3.up);
                }
                transform.localRotation = Quaternion.RotateTowards(transform.localRotation, qClampBase, TSM.turret.turretDegreesPerSecond * Time.deltaTime);
            }

            Vector3 v3 = new Vector3(0.0f, uodG, (planePoint - transform.position).magnitude);
            qGun = Quaternion.LookRotation(v3);

            if(Quaternion.Angle(qGunStart, qGun) <= TSM.turret.maxGunAngle)
            {
                TSM.gun.transform.localRotation = Quaternion.RotateTowards(TSM.gun.transform.localRotation, qGun, TSM.turret.gunDegreesPerSecond * Time.deltaTime);
            }
            else
            {
                Quaternion qClampGun;
                if(uodG > 0)
                {
                    qClampGun = Quaternion.AngleAxis(-TSM.turret.maxGunAngle + startingGunAngle, Vector3.right); //max angle (up)
                }
                else
                {
                    qClampGun = Quaternion.AngleAxis(TSM.turret.maxGunAngle + startingGunAngle, Vector3.right); //min angle (down)
                }
                TSM.gun.transform.localRotation = Quaternion.RotateTowards(TSM.gun.transform.localRotation, qClampGun, TSM.turret.gunDegreesPerSecond * Time.deltaTime);
            }
            if(TSM.debugDraw)
            {
                Debug.DrawRay(TSM.gun.transform.position, TSM.target.transform.position - TSM.gun.transform.position, new Color(1, 0.5f, 0));
            }
        }
        else
        {
            TSM.gun.transform.localRotation = Quaternion.RotateTowards(TSM.gun.transform.localRotation, Quaternion.identity, TSM.turret.gunDegreesPerSecond * Time.deltaTime);
            transform.localRotation = Quaternion.RotateTowards(transform.localRotation, Quaternion.identity, TSM.turret.gunDegreesPerSecond * Time.deltaTime);
        }
    }

    float CrossDot (Vector3 fwd, Vector3 targetDir, Vector3 up)
    {
        Vector3 perp = Vector3.Cross(fwd, targetDir);
        return Vector3.Dot(perp, up);
        ;
    }
}
using UnityEngine;
using System.Collections;

public class Turret : Weapon
{
    private float fireRate;
    private int bulletCount;
    private WeaponType weaponType;
    private WeaponShotType shotType;
    private float baseEnergyRequired;
    private float spreadAngle;
    private float baseForce;
    private float turretdegreesPerSecond;
    private float gunDegreesPerSecond;

    public Turret () : base()
    {
        fireRate = 1;
        bulletCount = 1;
        weaponType = WeaponType.Undefined;
        shotType = WeaponShotType.Undefined;
        baseEnergyRequired = 0;
        spreadAngle = 1;
        baseForce = 1;
        turretdegreesPerSecond = 1;
        gunDegreesPerSecond = 1;
    }
}

using UnityEngine;
using System.Collections;

public class TurretC : WeaponC
{
    private float _fireRate;
    public float fireRate
    {
        get
        {
            return _fireRate;
        }
        set
        {
            _fireRate = value;
        }
    }

    private float _fireRateErrorPercent;
    public float fireRateErrorPercent
    {
        get
        {
            return _fireRateErrorPercent;
        }
        set
        {
            _fireRateErrorPercent = value;
        }
    }

    private int _bulletCount;
    public int bulletCount
    {
        get
        {
            return _bulletCount;
        }
        set
        {
            _bulletCount = value;
        }
    }

    private int _weaponTypeID;
    public WeaponType weaponType
    {
        get
        {
            return (WeaponType) _weaponTypeID;
        }
        set
        {
            _weaponTypeID = (int) value;
        }
    }

    private int _shotTypeID;
    public WeaponShotType shotType
    {
        get
        {
            return (WeaponShotType) _shotTypeID;
        }
        set
        {
            _shotTypeID = (int) value;
        }
    }

    private float _baseEnergyRequired;
    public float baseEnergyRequired
    {
        get
        {
            return _baseEnergyRequired;
        }
        set
        {
            _baseEnergyRequired = value;
        }
    }

    private float _spreadAngle;
    public float spreadAngle
    {
        get
        {
            return _spreadAngle;
        }
        set
        {
            _spreadAngle = value;
        }
    }

    private float _baseForce;
    public float baseForce
    {
        get
        {
            return _baseForce;
        }
        set
        {
            _baseForce = value;
        }
    }

    private float _turretDegreesPerSecond;
    public float turretDegreesPerSecond
    {
        get
        {
            return _turretDegreesPerSecond;
        }
        set
        {
            _turretDegreesPerSecond = value;
        }
    }

    private float _gunDegreesPerSecond;
    public float gunDegreesPerSecond
    {
        get
        {
            return _gunDegreesPerSecond;
        }
        set
        {
            _gunDegreesPerSecond = value;
        }
    }

    private float _maxTurretAngle;
    public float maxTurretAngle
    {
        get
        {
            return _maxTurretAngle;
        }
        set
        {
            _maxTurretAngle = value;
        }
    }

    private float _maxGunAngle;
    public float maxGunAngle
    {
        get
        {
            return _maxGunAngle;
        }
        set
        {
            _maxGunAngle = value;
        }
    }


    public TurretC () : base()
    {
        fireRate = 1;
        bulletCount = 1;
        weaponType = WeaponType.Undefined;
        shotType = WeaponShotType.Undefined;
        baseEnergyRequired = 0;
        spreadAngle = 1;
        baseForce = 1;
        turretDegreesPerSecond = 1;
        gunDegreesPerSecond = 1;
    }

    public TurretC (TurretC turretC) : base(turretC)
    {
        this.fireRate = turretC.fireRate;
        this.bulletCount = turretC.bulletCount;
        this.weaponType = turretC.weaponType;
        this.shotType = turretC.shotType;
        this.baseEnergyRequired = turretC.baseEnergyRequired;
        this.spreadAngle = turretC.spreadAngle;
        this.baseForce = turretC.baseForce;
        this.turretDegreesPerSecond = turretC.turretDegreesPerSecond;
        this.gunDegreesPerSecond = turretC.gunDegreesPerSecond;
    }
}

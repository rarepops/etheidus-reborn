using UnityEngine;
using System.Collections;

public class WeaponTest : MonoBehaviour
{
    public Turret[] weapons;

    void Start ()
    {
        weapons = new Turret[8];
        for(int i = 0, j = 0; i < 8; i++)
        {
            if(ItemDatabase.ID.ContainsItem(i))
            {
                if(ItemDatabase.ID.FindItem(i).type == ItemType.Weapon)
                {
                    weapons[j] = ItemDatabase.ID.FindItem(i) as Turret;
                    ++j;
                }
            }
        }
    }
}

using System;
using UnityEngine;

[Serializable]
public class Stat_OffsenseGroup
{
    public Stat damage;
    public Stat critPower;
    public Stat critChance;
    public Stat armorReduction;

    //Elemental damage
    public Stat fireDamage;
    public Stat iceDamage;
    public Stat lightingDamage;
}

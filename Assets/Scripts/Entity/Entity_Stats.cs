using UnityEngine;


public class Entity_Stats : MonoBehaviour
{
   
    public Stat maxHp;
    public Stat_MajorGroup major;
    public Stat_OffsenseGroup offsense;
    public Stat_DefenseGroup defense;

    public float GetElementalDamage(out ElementType elementType, float scaleFactor)
    {
        float fireDamage = offsense.fireDamage.GetValue();
        float iceDamage = offsense.iceDamage.GetValue();   
        float lightningDamage = offsense.lightingDamage.GetValue();
        float bonusElementalDamage = major.intellegence.GetValue();

        float highestDamage = fireDamage;
        elementType = ElementType.Fire;

        if(iceDamage > highestDamage)
        {
            highestDamage = iceDamage;
            elementType = ElementType.Ice;
        }
        if(lightningDamage > highestDamage)
        {
            highestDamage = lightningDamage;
            elementType = ElementType.Lightning;
        }
        if(highestDamage <= 0)
        {
            elementType = ElementType.None;
            return 0;
        }

        float bonusFire = (fireDamage == highestDamage) ? 0 : fireDamage * .5f;
        float bonusIce = (iceDamage == highestDamage) ? 0 : iceDamage * .5f;
        float bonusLightning = (lightningDamage == highestDamage) ? 0 : lightningDamage * .5f;
        float weakerElementalDamage = bonusFire + bonusIce + bonusLightning;

        float finalDamage = highestDamage + weakerElementalDamage + bonusElementalDamage;

        return finalDamage * scaleFactor;
    }

    public float GetElementalResistance(ElementType element)
    {
        float baseResistance = 0;
        float bonusResistance = major.intellegence.GetValue() * .5f;

        switch(element)
        {
            case ElementType.Fire:
                baseResistance = defense.fireRes.GetValue();
                break;
            case ElementType.Ice:
                baseResistance = defense.iceRes.GetValue();
                break;
            case ElementType.Lightning:
                baseResistance = defense.lightningRes.GetValue();
                break;
            
        }

        float resistance = baseResistance + bonusResistance;
        float resistanceCap = 75f;
        float finalResistance = Mathf.Clamp(resistance,0,resistanceCap);

        return finalResistance;
    }

    public float GetPhysicalDamage(out bool isCrit, float scaleFactor = 1)
    {
        float baseDamage = offsense.damage.GetValue();
        float bonusDamage = major.strength.GetValue();
        float totalBaseDamage = baseDamage + bonusDamage;

        float baseCritChance = offsense.critChance.GetValue();
        float bonusCritChance = major.agility.GetValue() * 0.3f;
        float critChance = baseCritChance + bonusCritChance;

        float baseCritPower = offsense.critPower.GetValue();
        float bonusCritPower = major.strength.GetValue() * 0.5f;
        float critPower = (baseCritChance + bonusCritChance)/ 100;

        isCrit = Random.Range(0,100) < critChance;
        float damageResult = isCrit ? totalBaseDamage * critPower : totalBaseDamage;

        return damageResult * scaleFactor;
    }

    public float GetMaxHealth()
    {
        float baseHp = maxHp.GetValue();
        float bonusHp = major.vitality.GetValue() * 5;

        return baseHp + bonusHp;
    }

    public float GetArmorMitagation(float armorReduction)
    {
        float baseArmor = defense.armor.GetValue();
        float bonusArmor = major.vitality.GetValue();
        float totalArmor = baseArmor + bonusArmor;

        float reductionMutipler =Mathf.Clamp(1-armorReduction,0,1);
        float effectiveArmor = totalArmor * reductionMutipler;

        float mitigation = effectiveArmor / (effectiveArmor + 100);
        float mitigationCap = .85f;

        float finalMitigation = Mathf.Clamp(mitigation, 0, mitigationCap);
        return finalMitigation;
    }

    public float GetArmorReduction()
    {
        float finalReduction = offsense.armorReduction.GetValue()/100;

        return finalReduction;
    }
    public float GetEvasion()
    {
        float baseEvasion = defense.evasion.GetValue();
        float bonusEvasion = major.agility.GetValue()* 0.5f;

        float totalEvasion = baseEvasion + bonusEvasion;
        float evasionCap = 85f;

        float finalEvasion = Mathf.Clamp(totalEvasion, 0, evasionCap);
        return finalEvasion;

    }
}

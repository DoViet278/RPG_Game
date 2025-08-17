using System.Collections;
using UnityEngine;
using UnityEngine.UIElements;

public class Entity_StatusHandler : MonoBehaviour
{   

    private Entity_Stats stats;
    private Entity entity;  
    private Entity_VFX entityVFX;
    private Entity_Health entityHealth;
    public ElementType currentEffect = ElementType.None;

    [Header(" Electric effect detail")]
    [SerializeField] private GameObject lightningStrikeVfx;
    [SerializeField] private float currentCharge;
    [SerializeField] private float maximumCharge = 1;


    private void Awake()
    {
        entity = GetComponent<Entity>();
        entityVFX = GetComponent<Entity_VFX>();
        entityHealth = GetComponent<Entity_Health>();
        stats = GetComponent<Entity_Stats>();
    }

    public void ApplyElectricEffect(float duration, float damage, float charge)
    {
        currentCharge += charge;

        if(currentCharge >= maximumCharge)
        {
            DoLightningStrike(damage);
        }
    }

    private void DoLightningStrike(float damage)
    {
        Instantiate(lightningStrikeVfx, transform.position, Quaternion.identity);
        entityHealth.ReduceHp(damage);
    }

    public void ApplyBurnEffect(float duration, float fireDamage)
    {
        float fireResistance = stats.GetElementalResistance(ElementType.Fire);
        float finalDamage = fireDamage * (1 - fireResistance);

        StartCoroutine(BurnEffect(duration,finalDamage));
    }

    private IEnumerator BurnEffect(float duration, float totalDamage)
    {
        currentEffect = ElementType.Fire;
        entityVFX.PlayOnStatusVfx(duration, ElementType.Fire);

        int tickPerSecond = 2;
        int tickCount = Mathf.RoundToInt(duration * tickPerSecond);

        float damagePerTick = totalDamage / tickCount;
        float tickInterval = 1 / tickPerSecond;

        for(int i = 0;  i < tickCount; i++)
        {
            entityHealth.ReduceHp(damagePerTick);
            yield return new WaitForSeconds(tickInterval);
        }

        currentEffect = ElementType.None;
    }

    public void ApplyChilledEffect(float duration, float slowMutiplier)
    {
        float iceResistance = stats.GetElementalResistance(ElementType.Ice);
        float finalDuration = duration * (1-iceResistance);

        StartCoroutine(ChilledEffect(finalDuration, slowMutiplier));
    }

    private IEnumerator ChilledEffect(float duration, float slowMutiplier)
    {
        entity.SlowDownEntityBy(duration, slowMutiplier);
        currentEffect = ElementType.Ice;
        entityVFX.PlayOnStatusVfx(duration, currentEffect);
        yield return new WaitForSeconds(duration);

        currentEffect = ElementType.None;
    }

    public bool CanBeApplied(ElementType element)
    {
        if(element == ElementType.Lightning && currentEffect == ElementType.Lightning)
        {
            return true;
        }

        return currentEffect == ElementType.None;
    }
}

using System.Collections;
using UnityEngine;

public class Entity_VFX : MonoBehaviour
{
    private SpriteRenderer sr;
    private Entity entity;

    [SerializeField] private Material mat;
    [SerializeField] private float vfx_duration = 0.15f;

    private Material originalMat;
    [Header("On Damage VFX")]
    [SerializeField] private GameObject onHitVFX;
    [SerializeField] private GameObject onCritHitVFX;
    [SerializeField] private Color hitVFXColor = Color.white;
    [SerializeField] private Color chillVfx = Color.cyan;
    [SerializeField] private Color burnVfx = Color.red;
    [SerializeField] private Color electrifyVfx = Color.yellow;

    private Color originVfx;

    private void Awake()
    {
        entity = GetComponent<Entity>();
        sr = GetComponentInChildren<SpriteRenderer>();
        originalMat = sr.material;
        originVfx = hitVFXColor;
    }


    public void PlayOnStatusVfx(float duration, ElementType element)
    {
        if(element == ElementType.Ice)
        {
            StartCoroutine(PlayStatusVfx(duration, chillVfx));
        }
        if(element == ElementType.Fire)
        {
            StartCoroutine(PlayStatusVfx(duration, burnVfx));
        }
        if(element == ElementType.Lightning)
        {
            StartCoroutine(PlayStatusVfx(duration,electrifyVfx));
        }
    }

    public void StopAllVfx()
    {
        StopAllCoroutines();
        sr.color = Color.white;
        sr.material = originalMat;
    }

    private IEnumerator PlayStatusVfx(float duration, Color effectColor)
    {
        float tickInterval = .25f;
        float timer = 0;

        Color lightColor = effectColor * 1.2f;
        Color darkColor = effectColor * 0.8f;

        bool toggle = false;
        while(timer < duration)
        {
            sr.color = toggle ? lightColor : darkColor;
            toggle = !toggle;

            yield return new WaitForSeconds(tickInterval);
            timer += tickInterval;
        }

        sr.color = Color.white;
    }

    public void PlayOnDamageVfx()
    {
        StartCoroutine(OnDamageVFX());
    }

    public void CreateOnHitVFX(Transform target, bool isCrit)
    {
        GameObject hitPrefab = isCrit ? onCritHitVFX : onHitVFX;
        GameObject vfx = Instantiate(hitPrefab, target.position, Quaternion.identity);

        vfx.GetComponentInChildren<SpriteRenderer>().color = hitVFXColor;

        if(entity.facingDir == -1 && isCrit)
        {
            vfx.transform.Rotate(0, 180, 0);
        }
    }

    public void UpdateOnHitColor(ElementType element)
    {
        if(element == ElementType.Ice)
        {
            hitVFXColor = chillVfx;
        }
        if(element == ElementType.Fire)
        {
            hitVFXColor = originVfx;
        }
    }

    private IEnumerator OnDamageVFX()
    {
        sr.material = mat;
        yield return new WaitForSeconds(vfx_duration);
        sr.material = originalMat;

    }
}

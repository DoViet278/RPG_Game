using UnityEngine;

public class Enemy_VFX : Entity_VFX
{
    [Header("Counter Attack Window")]
    [SerializeField] private GameObject atkAlert;
    
    public void EnableAtkAlert(bool enabled) => atkAlert.SetActive(enabled);
}

using UnityEngine;

public class Player_Combat : Entity_Combat
{
    [SerializeField] private float counterRecovery = 0.1f;

    public bool CounterAttackPerformed()
    {
        bool HasCounteredSomebody = false;  

        foreach(var target in GetDetectionColliders())
        {
            ICounterable counterable = target as ICounterable;

            if(counterable == null)
            {
                continue;
            }

            if (counterable.canBeCountered)
            {
                counterable.HandleCounter();
                HasCounteredSomebody = true;
            }
        }

        return HasCounteredSomebody;   
    }

    public float GetCounterRecovery() => counterRecovery;
}

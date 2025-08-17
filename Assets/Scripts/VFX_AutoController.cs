using UnityEngine;

public class VFX_AutoController : MonoBehaviour
{
    [SerializeField] private bool auto_Destroy = false;
    [SerializeField] private float destroyDelay = 1;

    [SerializeField] private bool randomOffSet = true;
    [SerializeField] private bool randomRotation = true;

    [SerializeField] private float minRotation = 0;
    [SerializeField] private float maxRotation = 360;

    [SerializeField] private float xMinOffset = -0.3f;
    [SerializeField] private float xMaxOffset = 0.3f;
    [SerializeField] private float yMinOffset = -0.3f;
    [SerializeField] private float yMaxOffset = 0.3f;

    private void Start()
    {
        ApplyRandomOffset();
        ApplyRandomRotation();

        if(auto_Destroy)
            Destroy(gameObject, destroyDelay);
    }

    private void ApplyRandomOffset()
    {
        if (randomOffSet == false) return;
        float xOffset = Random.Range(xMinOffset, xMaxOffset);
        float yOffset = Random.Range(xMaxOffset, yMaxOffset);

        transform.position += new Vector3(xOffset, yOffset);
    }

    private void ApplyRandomRotation()
    {
        if(randomRotation == false) return;

        float zRotation = Random.Range(minRotation, maxRotation);
        transform.Rotate(0,0,zRotation);
    }
}

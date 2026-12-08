using UnityEngine;

public class PlayerVisibility : MonoBehaviour
{
    [SerializeField] private Transform[] measurePoints;
    [SerializeField] private LayerMask mask;
    private float value;
    public float Value => value;

    void Update()
    {
        value = 0f;
        foreach (var point in measurePoints)
        {
            value = Mathf.Max(LightQuery.At(point.position, mask), value);
        }
        Debug.Log(value);
    }
}

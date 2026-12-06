using Scopa;
using UnityEngine;

[RequireComponent(typeof(Light))]
public class MapLight : MonoBehaviour, IScopaEntityImport
{
    public void OnEntityImport(ScopaEntityData data)
    {
        var light = GetComponent<Light>();

        if (data.TryGetFloatScaled("light", out var range))
        {
            light.range = range;
        }
    }
}

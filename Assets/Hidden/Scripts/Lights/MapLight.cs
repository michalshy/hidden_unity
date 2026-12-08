using Scopa;
using UnityEngine;

[RequireComponent(typeof(Light), typeof(GameplayLight))]
public class MapLight : MonoBehaviour, IScopaEntityImport
{
    public void OnEntityImport(ScopaEntityData data)
    {
        var light = GetComponent<Light>();
        var gameplayLight = GetComponent<GameplayLight>();

        var range = data.TryGetFloatScaled("light", out var r) ? r : light.range;
        light.range = range;
        gameplayLight.Radius = range;
    }
}

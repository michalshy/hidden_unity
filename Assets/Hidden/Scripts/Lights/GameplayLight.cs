using System.Collections.Generic;
using UnityEngine;

public class GameplayLight : MonoBehaviour
{
    static readonly List<GameplayLight> all = new();
    public static IReadOnlyList<GameplayLight> All => all;

    [SerializeField] float radius;
    [SerializeField] float intensity = 1f;

    void OnEnable() => all.Add(this);
    void OnDisable() => all.Remove(this);

    public float Radius                
    {
        get => radius;
        set => radius = value;
    }

    public float Intensity
    {
        get => intensity;
        set => intensity = value;
    }

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void ResetStatics() => all.Clear();
}

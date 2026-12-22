using System.Collections.Generic;
using UnityEngine;

public struct Noise
{
    public float radius;
    public Vector3 position;
}

public interface INoiseListener
{
    public void OnNoise(Noise noise);
}

public class NoiseSystem : MonoBehaviour
{
    [SerializeField] private LayerMask listenerMask;
    private readonly Collider[] hits = new Collider[32];

    // debug
    [SerializeField] private float debugDuration = 1f;
    private readonly List<(Noise noise, float time)> debugNoises = new();

    public static NoiseSystem Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Debug.LogError($"Second NoiseSystem on {name}, ignoring it.", this);
            return;
        }
        Instance = this;
    }

    void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PushNoise(Noise noise)
    {
#if UNITY_EDITOR
        debugNoises.Add((noise, Time.time));
#endif

        int count = Physics.OverlapSphereNonAlloc(noise.position, noise.radius, hits, listenerMask);
        for (int i = 0; i < count; i++)
        {
            if (hits[i].TryGetComponent(out INoiseListener l))
            {
                l.OnNoise(noise);
            }
        }
    }

    void OnDrawGizmos()
    {
        debugNoises.RemoveAll(n => Time.time - n.time > debugDuration);
        foreach (var (noise, time) in debugNoises)
        {
            float t = (Time.time - time) / debugDuration;
            Gizmos.color = new Color(1f, 0.5f, 0f, 1f - t);
            Gizmos.DrawWireSphere(noise.position, noise.radius);
        }
    }
}

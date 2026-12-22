using StarterAssets;
using UnityEngine;

public class FootstepNoise : MonoBehaviour
{
    [SerializeField] private NoiseData noise;
    private StepController steps;
    private FirstPersonController controller;
    void Awake()
    {
        steps = GetComponent<StepController>();
        controller = GetComponent<FirstPersonController>();
    }

    void OnEnable() 
    {
        steps.Stepped += OnStepped;
        controller.Landed += OnLanded;
    }
    void OnDisable()
    {
        steps.Stepped -= OnStepped;
        controller.Landed -= OnLanded;
    }

    void OnStepped(MoveState state)
    {
        if (NoiseSystem.Instance == null)
        {
            return;
        }

        Noise noise;
        noise.position = transform.position;
        noise.radius = DetermineLoudness(state);
        NoiseSystem.Instance.PushNoise(noise);
    }

    void OnLanded(float speed)
    {
        Noise noise;
        noise.position = transform.position;
        noise.radius = -1 * speed / 2; // we fell down
        NoiseSystem.Instance.PushNoise(noise);
    }

    private float DetermineLoudness(MoveState state)
    {
        return state switch
        {
            MoveState.WALK => noise.WalkNoise,
            MoveState.RUN => noise.RunNoise,
            MoveState.CROUCH => noise.CrouchNoise,
            _ => 0,
        };
    }
}

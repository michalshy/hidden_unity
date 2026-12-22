using System;
using StarterAssets;
using UnityEngine;

[RequireComponent(typeof(FirstPersonController))]
public class StepController : MonoBehaviour
{
    [SerializeField] private StepData data;

    private FirstPersonController controller;
    private float phase;
    private Vector3 lastPos;
    public event Action<MoveState> Stepped;
    public float Phase => phase;

    void Start()
    {
        controller = GetComponent<FirstPersonController>();
        lastPos = transform.position;
    }

    // Update is called once per frame
    void Update()
    {
        if (!controller.IsGrounded)
        {
            lastPos = transform.position;
            return;
        }

        phase += DetermineDistance() / DetermineStrideLength();
        if (phase > 1.0)
        {
            Stepped?.Invoke(controller.GetMoveState);
            phase = 0;
        }
    }

    void OnEnable()  => controller.Landed += OnLanded;
    void OnDisable() => controller.Landed -= OnLanded;

    private void OnLanded(float speed)
    {
        phase = 0.0f;
    }

    private float DetermineStrideLength()
    {
        return controller.GetMoveState switch
        {
            MoveState.WALK => data.WalkStride,
            MoveState.RUN => data.RunStride,
            MoveState.CROUCH => data.CrouchStride,
            _ => 0,
        };
    }

    private float DetermineDistance()
    {
        Vector3 dist = transform.position - lastPos;
        Vector3 dist_flat = new(dist.x, 0.0f, dist.z);
        lastPos = transform.position;
        return dist_flat.magnitude;
    }
}

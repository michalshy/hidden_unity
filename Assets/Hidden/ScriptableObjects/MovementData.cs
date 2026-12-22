using System.Runtime.CompilerServices;
using UnityEngine;

[CreateAssetMenu(menuName = "Data/PlayerMovement")]
public class PlayerMovement : ScriptableObject
{
    public float MoveSpeed;
    public float SprintSpeed;
    public float CrouchSpeed;
    public float RotationSpeed;
    public float SpeedChangeRate;
    [Space(10)]
    public float JumpHeight;
    public float Gravity;
    public float JumpTimeout;
    public float FallTimeout;
    public float LandThreshold;
    [Space(10)]
    public float CrouchHeight;
    public float CrouchEyeHeight;
    public float EyeHeightSpeed;
    [Space(10)]
    public float LeanSpeed;
    public float MaxLeanOffset;
    public float MaxLeanAngle;
    [Space(10)]
    public float TopClamp;
    public float BottomClamp;
}

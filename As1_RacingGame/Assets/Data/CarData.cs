using UnityEngine;

[CreateAssetMenu(fileName = "CarConfig", menuName = "Data/CarData", order = 0)]
public class CarData : ScriptableObject
{
    [SerializeField] private float _maxTorque = 0;
    [SerializeField] private float _maxSteerAngle = 0;
    [SerializeField] private float _spoilerRatio = 0;
    [SerializeField] private float _tireRPM = 0;
    [SerializeField] private float _brakingTorque = 0;
    [SerializeField] private float _maxSpeed = 0;
    [SerializeField] private float _handBrakeSidewayStiffness = 0;
    [SerializeField] private float _handBrakeForwardStiffness = 0;
    [SerializeField] private float _slipThreshold = 0;
    [SerializeField] private float _placementOffset = 0;
    [SerializeField] private float _waypointDistance = 0;
    [SerializeField] private float _brakingDistance = 0;
    [SerializeField] private float _brakingOffset = 0;
    [SerializeField] private float _spacingDistance = 0;
    [SerializeField] private float _spacingOffset = 0;
    [SerializeField] private float _brakingMultiplyAmount = 0;
    [SerializeField] private int _numberOfGears = 0;
    [SerializeField] private Vector3 _centerOfMassOffset = Vector3.zero;
    [SerializeField] private float _maxReverseSpeed = 30f;
    [SerializeField] private float _brakeForce = 1500f;


    public float MaxTorque => _maxTorque;
    public float MaxSteerAngle => _maxSteerAngle;
    public float SpoilerRatio => _spoilerRatio;
    public float TireRPM => _tireRPM;
    public float BrakingTorque => _brakingTorque;
    public float MaxSpeed => _maxSpeed;
    public float HandBrakeSidewayStiffness => _handBrakeSidewayStiffness;
    public float HandBrakeForwardStiffness => _handBrakeForwardStiffness;
    public float SlipThreshold => _slipThreshold;
    public float PlacementOffset => _placementOffset;
    public float WaypointDistance => _waypointDistance;
    public float BrakingDistance => _brakingDistance;
    public float BrakingOffset => _brakingOffset;
    public float SpacingDistance => _spacingDistance;
    public float SpacingOffset => _spacingOffset;
    public float BrakingMultiplyAmount => _brakingMultiplyAmount;
    public int NumberOfGears => _numberOfGears;
    public Vector3 CenterOfMassOffset => _centerOfMassOffset;
    public float MaxReverseSpeed => _maxReverseSpeed;
    public float BrakeForce => _brakeForce;




}

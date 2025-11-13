using UnityEngine;


[RequireComponent(typeof(Rigidbody))]
public class Car : MonoBehaviour
{
    [SerializeField] protected CarData _carConfig = null;
    [SerializeField] protected Transform[] _wheelMeshes = null;
    [SerializeField] protected WheelCollider[] _wheelColliders = null;
    [SerializeField] protected Rigidbody _rigidbody = null;
    [SerializeField] private Transform _steeringWheel = null;
    [SerializeField] private float _steeringWheelRotationMultiplier = 4f;
    [SerializeField] protected Transform _speedometerNeedle;
    [SerializeField] protected float _minNeedleAngle = 40f;
    [SerializeField] protected float _maxNeedleAngle = -220f;
    [SerializeField] protected float _maxDisplaySpeed = 200f;
    [SerializeField] protected float _needleSmoothSpeed = 6f;
    [SerializeField] protected Transform _rpmNeedle;
    [SerializeField] protected float _minRpmNeedleAngle;
    [SerializeField] protected float _maxRpmNeedleAngle;
    [SerializeField] protected float _maxDisplayRpm = 8000f;
    [SerializeField] protected float _rpmNeedleSmoothSpeed = 6f;



    protected float _accelerationInput;
    protected float _steeringInput;
    protected float _appliedBrakeForce;
    protected float _currentSpeed;
    protected float _revolution;
    protected bool _braking;
    protected float _reversing;
    protected float _handBraking;
    protected float _brakeForceChanged;
    protected int _currentGear;

    private const float KMH = 3.6f;
    private const float MPH = 2.23f;
    private const float FRONT_WHEELS = 2;
    protected const float WHEEL_STIFFNESS = 1.0f;

    private void Start()
    {
        _revolution = 800f;
    }
    protected void Update()
    {
        for (int i = 0; i < FRONT_WHEELS; i++)
        {
            _wheelColliders[i].steerAngle = _steeringInput * _carConfig.MaxSteerAngle;
        }

        UpdateSpeed();
        UpdateRevolution();
        RotateWheels();

        if (_steeringWheel != null)
        {
            float targetRotation = _steeringInput * _carConfig.MaxSteerAngle * _steeringWheelRotationMultiplier;


            float smoothZ = Mathf.LerpAngle(_steeringWheel.localEulerAngles.z, -targetRotation, Time.deltaTime * 8f);

            _steeringWheel.localRotation = Quaternion.Euler(0f, 0f, smoothZ);
        }


    }

    private void UpdateSpeed()
    {
        var localVelocity = transform.InverseTransformDirection(_rigidbody.linearVelocity);

        // Convert from m/s to km/h
        _currentSpeed = localVelocity.z * KMH;

        //Brakinglogic
        if (_braking)
        {
            for (int i = 0; i < _wheelColliders.Length; i++)
            {
                _wheelColliders[i].brakeTorque = _carConfig.BrakeForce;
                //Debug.Log("breaking");

            }
            return;
        }
        else
        {
            for (int i = 0; i < _wheelColliders.Length; i++)
            {
                _wheelColliders[i].brakeTorque = 0;
            }
        }

        //rvrs Logic
        if (_accelerationInput < 0)
        {
            if (_currentSpeed > -_carConfig.MaxReverseSpeed)
            {
                for (int i = 0; i < 2; i++)
                {
                    _wheelColliders[i].motorTorque = _accelerationInput * _carConfig.MaxTorque;
                    //Debug.Log("reversing");
                }
            }
            else
            {
                for (int i = 0; i < 2; i++)
                {
                    _wheelColliders[i].motorTorque = 0;
                }
            }
            return;
        }

        //frwd Logic
        if (_currentSpeed < _carConfig.MaxSpeed)
        {
            for (int i = 0; i < 2; i++)
            {
                _wheelColliders[i].motorTorque = _accelerationInput * _carConfig.MaxTorque;
            }
        }
        else
        {
            for (int i = 0; i < 2; i++)
            {
                _wheelColliders[i].motorTorque = 0;
            }
        }
    }


    private void RotateWheels()
    {
        for (int i = 0; i < _wheelMeshes.Length; i++)
        {
            var rotationThisFrame = _wheelColliders[i].rpm * Time.deltaTime * _carConfig.TireRPM;
            _wheelMeshes[i].Rotate(rotationThisFrame, 0, 0);
        }

        for (int i = 0; i < FRONT_WHEELS; i++)
        {
            _wheelMeshes[i].localEulerAngles = new Vector3(_wheelMeshes[i].localEulerAngles.x, _wheelColliders[i].steerAngle - _wheelMeshes[i].localEulerAngles.z, _wheelMeshes[i].localEulerAngles.z);
        }

    }

    private void UpdateRevolution()
    {

        float totalRpm = 0f;
        int driveWheels = 2;

        for (int i = 0; i < driveWheels; i++)
        {
            totalRpm += Mathf.Abs(_wheelColliders[i].rpm);
        }

        float averageRpm = totalRpm / driveWheels;
        float idleRpm = 0f;
        float gearRatio = 1.2f;
        float targetRpm = Mathf.Max(idleRpm, averageRpm * gearRatio);

        targetRpm += Mathf.Max(0f, _accelerationInput) * 2000f;
        _revolution = Mathf.Lerp(_revolution, targetRpm, Time.deltaTime * 5f);
        _revolution = Mathf.Clamp(_revolution, idleRpm, _maxDisplayRpm);
    }

}
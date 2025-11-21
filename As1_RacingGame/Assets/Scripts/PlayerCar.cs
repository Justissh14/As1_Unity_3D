
using UnityEngine;
using UnityEngine.InputSystem;


public class PlayerCar : Car
{
    [SerializeField] private Material _black;
    [SerializeField] private Material _blue;
    [SerializeField] private Material _green;
    [SerializeField] private Material _grey;
    [SerializeField] private Material _orange;
    [SerializeField] private Material _yellow;
    [SerializeField] private Material _purple;
    [SerializeField] private Material _red;
    [SerializeField] private Material _pink;
    [SerializeField] private Material _white;

    [SerializeField] private MeshRenderer[] interiorParts;

    private void Apply(Material mat)
    {
        foreach (MeshRenderer r in interiorParts)
        {
            r.material = mat;
        }
    }
    private void Awake()
    {
        int colorIndex = PlayerPrefs.GetInt("InteriorColor", 0);

        switch (colorIndex)
        {
            case 0: Apply(_black); break;
            case 1: Apply(_blue); break;
            case 2: Apply(_green); break;
            case 3: Apply(_grey); break;
            case 4: Apply(_orange); break;
            case 5: Apply(_yellow); break;
            case 6: Apply(_purple); break;
            case 7: Apply(_red); break;
            case 8: Apply(_pink); break;
            case 9: Apply(_white); break;
        }
    }

    //Update called once per frame
    new private void Update()
    {
        base.Update();

        bool disable = _currentSpeed <= 50f;
        Physics.IgnoreLayerCollision(
            LayerMask.NameToLayer("Player"),
            LayerMask.NameToLayer("Traffic"),
            disable);


        if (_speedometerNeedle != null)
        {
            float normalizedSpeed = Mathf.Clamp01(_currentSpeed / _maxDisplaySpeed);
            float targetAngle = Mathf.Lerp(_minNeedleAngle, _maxNeedleAngle, normalizedSpeed);

            _speedometerNeedle.localRotation = Quaternion.Lerp(
                _speedometerNeedle.localRotation,
                Quaternion.Euler(0f, 0f, targetAngle),
                Time.deltaTime * _needleSmoothSpeed
            );
        }

        if (_rpmNeedle != null)
        {
            float normalizedRpm = Mathf.Clamp01(_revolution / _maxDisplayRpm);
            float targetRpmAngle = Mathf.LerpAngle(_minRpmNeedleAngle, _maxRpmNeedleAngle, normalizedRpm);
            float currentZ = _rpmNeedle.localEulerAngles.z;
            if (currentZ > 180f) currentZ -= 360f;
            float newZ = Mathf.LerpAngle(currentZ, targetRpmAngle, Time.deltaTime * _rpmNeedleSmoothSpeed);
            _rpmNeedle.localRotation = Quaternion.Euler(0f, 0f, newZ);
        }


    }

    public void OnMove(InputValue value)
    {
        Vector2 input = value.Get<Vector2>();
        _accelerationInput = input.y;
        _steeringInput = input.x;


        if (_accelerationInput < -0.1f && _currentSpeed > 0)
        {
            _braking = true;
        }
        else
        {
            _braking = false;
        }
    }

    public void OnBrake(InputValue value)
    {
        _braking = value.isPressed;
        //Debug.Log("braking");
    }

    public void OnFlip(InputValue value)
    {
        if (value.isPressed)
        {
            //cooldown so I dont keep accidentally pressing the fricken button mid race
            if (Vector3.Dot(transform.up, Vector3.down) > 0.5f)
            {
                FlipCar();
            }
        }
    }

    private void FlipCar()
    {
        Rigidbody rb = GetComponent<Rigidbody>();

        rb.isKinematic = true;
        transform.position += Vector3.up * 2f;
        Vector3 euler = transform.rotation.eulerAngles;
        transform.rotation = Quaternion.Euler(0f, euler.y, 0f);
        rb.isKinematic = false;

        //Debug.Log("carfliped");
    }

    


}

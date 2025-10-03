using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{

    [Header("Input Actions")]
    [SerializeField] InputAction thrustAction;
    [SerializeField] InputAction rotationAction;
    
    // components
    Rigidbody _rb;
    AudioSource _audioSource;

    [SerializeField] AudioClip thrustClip;
    [SerializeField] ParticleSystem propulsionPS;
    [SerializeField] ParticleSystem leftThrustPS;
    [SerializeField] ParticleSystem rightThrustPS;

    // multipliers
    [SerializeField] private float thrustStrength = 100f;
    [SerializeField] private float rotationStrength = 100f;
    private void Start()
    {
        _rb = GetComponent<Rigidbody>();
        _audioSource = GetComponent<AudioSource>();

    }

    private void OnEnable()
    {
        thrustAction.Enable();
        rotationAction.Enable();
    }

    private void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }

    private void ProcessThrust()
    {
        if (thrustAction.IsPressed())
        {
            StartThrusting();
        }
        else
        {
            StopThrusting();
        }
    }
    private void StartThrusting()
    {
        _rb.AddRelativeForce(Vector3.up * Time.deltaTime * thrustStrength, ForceMode.Impulse);

        if (!_audioSource.isPlaying)
        {
            _audioSource.PlayOneShot(thrustClip);
        }

        if (!propulsionPS.isPlaying)
        {
            propulsionPS.Play();
        }
    }
    private void StopThrusting()
    {
        _audioSource.Stop();
        propulsionPS.Stop();
    }
    private void ProcessRotation()
    {
        float rotationInput = rotationAction.ReadValue<float>();
        if (rotationInput < 0)
        {
            RotateLeft();
        }
        else if (rotationInput > 0)
        {
            RotateRight();
        }
        else
        {
            StopRotation();
        }
    }
    private void RotateRight()
    {
        ApplyRotation(-rotationStrength);

        if (!rightThrustPS.isPlaying)
        {
            leftThrustPS.Stop();
            rightThrustPS.Play();
        }
    }
    private void RotateLeft()
    {
        ApplyRotation(rotationStrength);

        if (!leftThrustPS.isPlaying)
        {
            rightThrustPS.Stop();
            leftThrustPS.Play();
        }
    }
    private void StopRotation()
    {
        leftThrustPS.Stop();
        rightThrustPS.Stop();
    }
    private void ApplyRotation(float rotationThisFrame)
    {
        _rb.freezeRotation = true;
        transform.Rotate(Vector3.forward * rotationThisFrame * Time.deltaTime);
        _rb.freezeRotation = false;
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    public InputAction spaceBar;
    Rigidbody rigidBody; 

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rigidBody = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            rigidBody.AddForce(Vector3.up * 5, ForceMode.Impulse);
        }
    }

    private void OnEnable()
    {
        spaceBar.Enable();
    }
}

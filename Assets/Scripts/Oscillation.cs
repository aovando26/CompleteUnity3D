using Unity.VisualScripting;
using UnityEngine;

public class Oscillation : MonoBehaviour
{
    Vector3 startPos;
    Vector3 endPos;
    float movementFactor;

    [SerializeField]
    Vector3 movementVec;

    [SerializeField]
    float speed; 

    private void Start()
    {
        startPos = gameObject.transform.position;
        endPos = startPos + movementVec;
    }

    private void Update()
    {
        movementFactor = Mathf.PingPong(Time.time * speed, 1);
        transform.position = Vector3.Lerp(startPos, endPos, movementFactor);
    }
}

using UnityEngine;
using UnityEngine.InputSystem;

public class JetpackController : MonoBehaviour
{
    private Rigidbody rb;
    private InputAction clickAction;
    [SerializeField] private float jetpackForce;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        clickAction = InputSystem.actions.FindAction("Click");
    }

    // Update is called once per frame
    void Update()
    {
        if (clickAction.IsPressed())
        {
            rb.AddForce(Vector3.up * jetpackForce, ForceMode.Acceleration);
        }
    }
}

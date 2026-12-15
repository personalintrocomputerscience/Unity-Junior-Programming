using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public float rotationSpeed = 150f;
    private InputSystem_Actions controls;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        controls = new InputSystem_Actions();
    }

    private void OnEnable()
    {
        controls.Player.Enable;
    }

    // Update is called once per frame
    private void Update()
    {
        Vector2 moveInput = controls.Player.Move.ReadValue<Vector2>();

        float forwardInput = moveInput.y;

        transform.Rotate(Vector3.up, forwardInput * rotationSpeed * Time.deltaTime);
    }
}

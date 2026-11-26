using FishNet.Object;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : NetworkBehaviour
{
    public float moveSpeed = 5f;
    private Vector2 _currentMovementInput;

    public override void OnStartClient(){
        if (IsOwner) GetComponent<PlayerInput>().enabled = true;
    }

    public void OnMove(InputValue value){
        _currentMovementInput = value.Get<Vector2>();
        Debug.Log("Movement input received: " + _currentMovementInput);
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (!IsOwner) return;
        Vector3 moveDirection = new Vector3(_currentMovementInput.x, 0f, _currentMovementInput.y);
        if (moveDirection.sqrMagnitude > 1f) moveDirection.Normalize();
        transform.position += moveSpeed * Time.deltaTime * moveDirection;
    }
}

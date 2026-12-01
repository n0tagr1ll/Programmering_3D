using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInputController : MonoBehaviour
{
    public Vector2 MovementInputVector { get; private set; }

    public Vector2 LookInputVector { get; private set; }

    public bool JumpPressed { get; private set; }

    private void OnMove(InputValue inputValue)
    {
        MovementInputVector = inputValue.Get<Vector2>();
    }

    private void OnLook(InputValue inputValue)
    {
        LookInputVector += inputValue.Get<Vector2>();
    }

    private void OnJump(InputValue inputValue)
    {
        if (inputValue.isPressed)
        {
            JumpPressed = true;
        }
    }

    public Vector2 ConsumeLookInput()
    {
        Vector2 input = LookInputVector;
        LookInputVector = Vector2.zero;
        return input;
    }

    public void ConsumeJumpInput()
    {
        JumpPressed = false;
    }

}

using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using static GameInputAction;
public class InputManager : MonoBehaviour, IPlayerActions
{
    // Variable untuk menyimpan reference object input action 
    private GameInputAction _inputAction;
    private void Awake()
    {
        // Membuat object GameInputAction dan menyimpan reference nya 
        // ke variable _inputAction 
        _inputAction = new GameInputAction();
        // Mengaktifkan input action 
        _inputAction.Enable();
        // Mengaktifkan action map Player 
        _inputAction.Player.Enable();
        // Memberi tahu bahwa kelas ini akan mendeteksi input dari 
        // action map Player 
        _inputAction.Player.SetCallbacks(this);
    }
    public UnityEvent OnInteractInput;
    public void OnInteract(InputAction.CallbackContext context)
    {
        // contect.performed digunakan untuk mengecek apakah input ditekan 
        if (context.performed)
        {
            // Memunculkan log interact di console  
            // ketika input interact ditekan 
            OnInteractInput?.Invoke();
        }
    }

    public UnityEvent<Vector2> OnMoveInput;

    public void OnMove(InputAction.CallbackContext context)
    {
        // Memanggil on move input ketika input move ditekan dan dilepas 
        // Event akan mengirimkan data arah input 
        OnMoveInput?.Invoke(context.ReadValue<Vector2>());

        Vector2 movement = context.ReadValue<Vector2>();    


        OnMoveInput?.Invoke(movement);
    }

    public UnityEvent<bool> OnSprintInput;
    public void OnSprint(InputAction.CallbackContext context)
    {
        // Mengecek apakah input ditekan 
        if (context.performed)
        {
            // Jika input ditekan maka trigger event OnSprintInput 
            // Mengirim data true 
            OnSprintInput?.Invoke(true);
        }
        // Mengecek apakah input dilepas 
        if (context.canceled)
        {
            // Jika input dilepas maka trigger event OnSprintInput 
            // Mengirim data false 
            OnSprintInput?.Invoke(false);
        }
    }

    public UnityEvent<bool> OnCrouchInput;
    public void OnCrouch(InputAction.CallbackContext context)
    {
        // Mengecek apakah input ditekan 
        if (context.performed)
        {
            // Jika input ditekan maka trigger event OnSprintInput 
            // Mengirim data true 
            OnCrouchInput?.Invoke(true);
        }
        // Mengecek apakah input dilepas 
        if (context.canceled)
        {
            // Jika input dilepas maka trigger event OnSprintInput 
            // Mengirim data false 
            OnCrouchInput?.Invoke(false);
        }
    }

    public UnityEvent<bool> OnJumpInput;
    public void OnJump(InputAction.CallbackContext context)
    {
        // Mengecek apakah input ditekan 
        if (context.performed)
        {
            // Jika input ditekan maka trigger event OnSprintInput 
            // Mengirim data true 
            OnJumpInput?.Invoke(true);
        }
        // Mengecek apakah input dilepas 
        if (context.canceled)
        {
            // Jika input dilepas maka trigger event OnSprintInput 
            // Mengirim data false 
            OnJumpInput?.Invoke(false);
        }
    }

    public UnityEvent<bool> OnFlashLightInput;
    public void OnFlashLight(InputAction.CallbackContext context)
    {
        // Mengecek apakah input ditekan 
        if (context.performed)
        {
            // Jika input ditekan maka trigger event OnSprintInput 
            // Mengirim data true 
            OnFlashLightInput?.Invoke(true);
        }
        // Mengecek apakah input dilepas 
        if (context.canceled)
        {
            // Jika input dilepas maka trigger event OnSprintInput 
            // Mengirim data false 
            OnFlashLightInput?.Invoke(false);
        }
    }
}
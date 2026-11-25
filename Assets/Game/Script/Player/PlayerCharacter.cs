using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{

    [SerializeField]
    private PlayerCharacterMovement _movement;
    [SerializeField]
    private PlayerCharacterStamina _stamina;
    [SerializeField]
    private InventoryManager _invetory;
    [SerializeField]
    private CameraManager _camera;
    [SerializeField]
    private InteractDetector _interactDetector;
    [SerializeField]
    private InputManager _inputManager;
    [SerializeField]
    private FlashLight _flashLight;

    public PlayerCharacterMovement Movement => _movement;
    public PlayerCharacterStamina Stamina => _stamina;
    public InventoryManager Inventory => _invetory;
    public CameraManager Camera => _camera;
    public InteractDetector InteractDetector => _interactDetector;
    public FlashLight FlashLight => _flashLight;

    public InputManager Input => _inputManager;
    public bool Ishiding { get; private set; }

    public void SetIsHiding(bool isHiding)
    {
        isHiding = isHiding;
    }
}

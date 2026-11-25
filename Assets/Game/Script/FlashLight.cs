using UnityEngine;

public class FlashLight : MonoBehaviour
{
    [SerializeField]
    private Light _light;
    [SerializeField]    
    private PlayerCharacter _owner;
    [SerializeField]
    private float _initialBattreyLevel = 100;
    [SerializeField]
    private float _battreyDrainRate = 1;

    private float _battreyLevel;

    public bool HasBattrey => _battreyLevel > 0;

    public bool HasFlashLight => _owner.Inventory.CheckItem("Flashlight_id");

    private void Awake()
    {
        _battreyLevel = _initialBattreyLevel;
    }
    public void UseFlashLight()
    {
        if(HasFlashLight && _light != null)
        {
            if(HasBattrey)
            {
                _light.enabled = !_light.enabled;
            } else
            {
                _light.enabled = false;
            }

        }
    }

    private void Update()
    {
        UpdateFlashLightRotation();
        UpdateBatteryLevel();
    }

    private void UpdateFlashLightRotation()
    {
        _light.transform.rotation = Camera.main.transform.rotation;
    }

    public void AddBattreyLevel(float battreyLevel)
    {
        _battreyLevel = _battreyLevel + battreyLevel;
        _battreyLevel = Mathf.Clamp(_battreyLevel, 0, _initialBattreyLevel);
    }

    private void UpdateBatteryLevel()
    {
        if(_light != null && _light.enabled == true)
        {
            if(HasBattrey == true)
            {
                _battreyLevel = _battreyLevel - _battreyDrainRate * Time.deltaTime;
            } else
            {
                _battreyLevel = 0;
                _light.enabled = false;
            }
        }
    }
}

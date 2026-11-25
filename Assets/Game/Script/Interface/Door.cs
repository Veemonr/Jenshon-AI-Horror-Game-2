using UnityEngine;
using UnityEngine.Events;

public class Door : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name;

    public string Name => name;

    [SerializeField]
    protected Transform _doorTransform;
    // Variable untuk menentukan durasi animasi membuka dan menutup pintu
    [SerializeField]
    protected float _duration = 1f;
    // Variable untuk menentukan apakah pintu dikunci atau tidak
    [SerializeField]
    protected bool _isLocked;
    // Variable untuk menentukan id kunci untuk membuka pintu
    [SerializeField]
    protected string _keyID;
    // Variable untuk menentukan apakah pintu sedang dianimasikan untuk terbuka
    // dan tertutup
    protected bool _isAnimating;
 
    // Variable untuk menentukan apakah pintu sedang terbuka atau tertutup
    protected bool _isOpen;
    // Property untuk mendapatkan variable _isAnimating
    public bool IsAnimating => _isAnimating;

    // Membuat event yang akan dipanggil ketika pintu terbuka
    public UnityEvent OnDoorOpen;
    // Membuat event yang akan dipanggil ketika pintu tertutup
    public UnityEvent OnDoorClose;
    public void Interact(PlayerCharacter character)
    {
        // Mengecek apakah pintu sedang terbuka
        Debug.Log("Door Interact Called!"); 
        if( _isLocked == true )
        {
            Debug.Log("lockeeed");
            bool _hasKey = character.Inventory.CheckItem(_keyID);
            if(_hasKey)
            {
                _isLocked = false;
                Open();
            }
        }
        else
        {
            if (_isOpen == true)
            {
                // Jika pintu terbuka maka tutup pintu
                Close();
            }
            else
            {
                // Jika pintu tertutup maka buka pintu
                Open();
            }
        }

    }

    // Function untuk membuka pintu
    public virtual void Open()
    {
        
        // Mengubah status pintu menjadi terbuka
        _isOpen = true;
        Debug.Log("Door is OPEN. Closing...");
        // Memanggil event untuk memberitahu class lain bahwa pintu telah dibuka
        OnDoorOpen?.Invoke();
    }

    // Function untuk menutup pintu
    public virtual void Close()
    {
        // Mengubah status pintu menjadi tertutup
        _isOpen = false;
        // Memanggil event untuk memberitahu class lain bahwa pintu telah ditutup
        OnDoorClose?.Invoke();
    }


}

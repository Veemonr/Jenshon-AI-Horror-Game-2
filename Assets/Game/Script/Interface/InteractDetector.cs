using UnityEngine;

public class InteractDetector : MonoBehaviour
{
    [SerializeField]
    private PlayerCharacter _owner;
    [SerializeField]
    private float _detectorDistance;
    [SerializeField]
    private Vector3 _detectorBoxSize = Vector3.one;
    [SerializeField]
    private LayerMask _interableLayer;

    private GameObject _detectedInteracble;

    private bool _isInteracting;

    private IInteractable _detectedInterable;

    public bool Enabled { get; private set; } = true;

    public void SetEnabled(bool isEnabled)
    {
        Enabled = isEnabled;
    }

    private void Update()
    {
        UpdateDetection();
    }

    private void UpdateDetection()
    {
        if(_isInteracting)
        {
            _isInteracting = false;
            return;
        }
        if(Enabled)
        {
            Transform cameraTransform = Camera.main.transform;
            bool isDetectinginteractable = Physics.BoxCast(cameraTransform.position, _detectorBoxSize * 0.5f, cameraTransform.forward, out RaycastHit hit, Quaternion.identity, _detectorDistance, _interableLayer);
            if (isDetectinginteractable)
            {
                IInteractable interactable = hit.collider.gameObject.GetComponent<IInteractable>();
                if (interactable != null)
                {
                    _detectedInterable = interactable;
                }
            }
        }
       
    }

    public void Interact()
    {
        if(_detectedInterable != null && Enabled)
        {
            _detectedInterable.Interact(_owner);
            _detectedInterable = null;
            _isInteracting = true;
        }
    }

    private void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Transform cameraTransform = Camera.main.transform;
        if(Enabled)
        {
            bool isDetectinginteractable = Physics.BoxCast(cameraTransform.position, _detectorBoxSize * 0.5f, cameraTransform.forward, out RaycastHit hit, Quaternion.identity, _detectorDistance, _interableLayer);
            if (isDetectinginteractable)
            {
                Gizmos.color = Color.green;
                Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * hit.distance);
                Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * hit.distance, _detectorBoxSize);
            }
            else
            {
                Gizmos.color = Color.red;
                Gizmos.DrawLine(cameraTransform.position, cameraTransform.position + cameraTransform.forward * _detectorDistance);
                Gizmos.DrawWireCube(cameraTransform.position + cameraTransform.forward * _detectorDistance, _detectorBoxSize);
            }
        } 
    }
}

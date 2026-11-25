using UnityEngine;
using System.Collections;

public class HiddingCloset : MonoBehaviour, IInteractable
{
    [SerializeField]
    private string _name;
    [SerializeField]
    private Transform _hidePosition;
    [SerializeField]
    private Transform _unhidePoisition;
    [SerializeField]
    private float _duration;
    [SerializeField]
    private Door _door;

    private PlayerCharacter _hidingCharacter;

    public Coroutine _hideCorutione;
    public Coroutine _unhideCorutione;

    public string Name => _name;

    public void Interact(PlayerCharacter character)
    {
        if(_hidePosition != null && _unhidePoisition != null && _door != null)
        {
            _hidingCharacter = character;
            if(_hideCorutione != null )
            {
                StopCoroutine(_hideCorutione);
            }
            _hideCorutione = StartCoroutine(Hide());
        }
        _hidingCharacter = character;
    }

    public IEnumerator Hide()
    {
        _hidingCharacter.Camera.ResetCameraPoition();
        _hidingCharacter.Camera.SetCameraInputEnabled(false);
        _door.Open();
        _hidingCharacter.Movement.SetEnabled(false);
        _hidingCharacter.InteractDetector.SetEnabled(false);
        _hidingCharacter.SetIsHiding(true);
        yield return new WaitWhile(() => _door.IsAnimating);

        float time = 0;
        Vector3 startPosition = _hidingCharacter.transform.position;
        float startRotation = _hidingCharacter.Camera.PanAxis;
        while (time < _duration)
        {
            time = time + Time.deltaTime;
            // animasi posisi
            _hidingCharacter.transform.position = Vector3.Lerp(startPosition, _hidePosition.position, time / _duration);
            float panAxis = Mathf.Lerp(_hidingCharacter.Camera.PanAxis, _hidePosition.eulerAngles.y, time / _duration);
            _hidingCharacter.Camera.SetPanAxisValue(panAxis);
            yield return null;
        }

        _hidingCharacter.transform.position = _hidePosition.position;
        _hidingCharacter.transform.rotation = _hidePosition.rotation;

        _door.Close();

        yield return new WaitWhile(() => _door.IsAnimating);
        _hidingCharacter.Input.OnInteractInput.AddListener(StopHiding);
    }

    public void StopHiding()
    {
        if(_unhideCorutione != null)
        {
            StopCoroutine(_unhideCorutione);
        }
        StartCoroutine(Unhide());
    }

    public IEnumerator Unhide()
    {
        _hidingCharacter.Input.OnInteractInput.RemoveListener(StopHiding);
        _door.Open();
        yield return new WaitWhile(() => _door.IsAnimating);

        float time = 0;
        Vector3 startPosition = _hidingCharacter.transform.position;
        float startRotation = _hidingCharacter.Camera.PanAxis;
        while (time < _duration)
        {
            time = time + Time.deltaTime;
            // animasi posisi
            _hidingCharacter.transform.position = Vector3.Lerp(startPosition, _unhidePoisition.position, time / _duration);
            float panAxis = Mathf.Lerp(_hidingCharacter.Camera.PanAxis, _unhidePoisition.eulerAngles.y, time / _duration);
            _hidingCharacter.Camera.SetPanAxisValue(panAxis);
            yield return null;
        }

        _hidingCharacter.transform.position = _unhidePoisition.position;
        _hidingCharacter.transform.rotation = _unhidePoisition.rotation;
        _door.Close();

        _hidingCharacter.Movement.SetEnabled(true);
        _hidingCharacter.InteractDetector.SetEnabled(true);

        _hidingCharacter.Camera.SetCameraInputEnabled(true);
        _hidingCharacter.SetIsHiding(false);
        _hidingCharacter = null;

        yield return new WaitWhile(() => _door.IsAnimating);
    }

}

using UnityEngine;
using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using UnityEngine.UI;

[RequireComponent(typeof(GrabInteractable))]
[RequireComponent(typeof(Rigidbody))]
public class ConfigurableGrabbable : MonoBehaviour
{
    [Header("UI Settings")]
    public GameObject configUIPrefab;
    public float uiOffset = 0.2f;
    
    [Header("Interaction Settings")]
    public Button finishButton;
    public float releaseDistance = 0.1f;
    
    [Header("Scale Settings")]
    public Vector3 minScale = new Vector3(0.1f, 0.1f, 0.1f);
    public Vector3 maxScale = new Vector3(2f, 2f, 2f);
    
    private GameObject _uiInstance;
    private GrabInteractable _grabInteractable;
    private Rigidbody _rigidbody;
    private Vector3 _originalScale;

    private void Awake()
    {
        _grabInteractable = GetComponent<GrabInteractable>();
        _rigidbody = GetComponent<Rigidbody>();
        _originalScale = transform.localScale;

        // Configure grab settings
        _grabInteractable.InjectOptionalReleaseDistance(releaseDistance);
        _grabInteractable.WhenPointerEventRaised += HandlePointerEvent;
    }

    private void OnDestroy()
    {
        _grabInteractable.WhenPointerEventRaised -= HandlePointerEvent;
    }

    private void HandlePointerEvent(PointerEvent evt)
    {
        if (evt.Type == PointerEventType.Select && _uiInstance == null)
        {
            ShowConfigurationUI();
        }
    }

    private void ShowConfigurationUI()
    {
        _uiInstance = Instantiate(configUIPrefab);
        _uiInstance.transform.position = transform.position + transform.forward * uiOffset;
        _uiInstance.transform.LookAt(Camera.main.transform);
        _uiInstance.transform.Rotate(0, 180, 0);

        // Setup scale slider
        var scaleSlider = _uiInstance.GetComponentInChildren<Slider>();
        if (scaleSlider != null)
        {
            scaleSlider.value = Mathf.InverseLerp(
                minScale.magnitude, 
                maxScale.magnitude, 
                transform.localScale.magnitude);
            scaleSlider.onValueChanged.AddListener(OnScaleChanged);
        }

        // Setup gravity toggle
        var gravityToggle = _uiInstance.GetComponentInChildren<Toggle>();
        if (gravityToggle != null)
        {
            gravityToggle.isOn = _rigidbody.useGravity;
            gravityToggle.onValueChanged.AddListener(OnGravityChanged);
        }

        // Setup finish button
        var finishBtn = _uiInstance.GetComponentInChildren<Button>();
        if (finishBtn != null)
        {
            finishBtn.onClick.AddListener(HideConfigurationUI);
        }
    }

    private void HideConfigurationUI()
    {
        if (_uiInstance != null)
        {
            Destroy(_uiInstance);
            _uiInstance = null;
        }
    }

    private void OnScaleChanged(float value)
    {
        float scaleFactor = Mathf.Lerp(minScale.magnitude, maxScale.magnitude, value);
        transform.localScale = _originalScale * scaleFactor;
    }

    private void OnGravityChanged(bool useGravity)
    {
        _rigidbody.useGravity = useGravity;
        if (!useGravity)
        {
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }
    }

    private void Update()
    {
        if (_uiInstance != null)
        {
            // Keep UI positioned relative to the object
            _uiInstance.transform.position = transform.position + transform.forward * uiOffset;
            _uiInstance.transform.LookAt(Camera.main.transform);
            _uiInstance.transform.Rotate(0, 180, 0);
        }
    }
}
using UnityEngine;
using UnityEngine.InputSystem;
using static UnityEngine.InputSystem.InputAction;
 
public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public InputActionReference MouseClick;
    public void OnEnable()
    {
        MouseClick.action.performed += OnClick;
    }
 
    public void OnDisable()
    {
        MouseClick.action.performed -= OnClick;
    }
 
    public void OnClick(CallbackContext context)
    {
        Debug.Log("oui");
    }
    void Start()
    {

 
    }
    // Update is called once per frame
    void Update()
    {
    }
}
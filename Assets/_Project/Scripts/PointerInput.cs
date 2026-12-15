using UnityEngine;
using UnityEngine.InputSystem;

public class PointerInput : MonoBehaviour
{
    public bool IsDown => Pointer.current?.press.isPressed ?? false;
    public Vector2 PointerPosition => Pointer.current?.position.ReadValue() ?? Vector2.zero;


   

}

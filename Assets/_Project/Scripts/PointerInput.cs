using UnityEngine;
using UnityEngine.InputSystem;

public static class PointerInput
{
    public static bool IsDown => Pointer.current?.press.isPressed ?? false;
    public static Vector2 PointerPosition => Pointer.current?.position.ReadValue() ?? Vector2.zero;


   

}

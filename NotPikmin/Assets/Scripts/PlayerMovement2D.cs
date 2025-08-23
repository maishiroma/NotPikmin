using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    public class PlayerMovement2D : MonoBehaviour
    {

        bool isGrounded = false;

        public void OnHorizontalMove(InputAction.CallbackContext context)
        {
            print(context.ReadValue<Vector2>());
        }

        public void OnJump(InputAction.CallbackContext context)
        {
            print(context.ReadValue<float>());
        }

    }
}
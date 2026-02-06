using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UIElements;

public class PlayerMove : MonoBehaviour
{
    [SerializeField]
    private float moveSpeed;

    private Vector3 moveVector;

    private void Update()
    {
        transform.position += moveVector.normalized * moveSpeed * Time.deltaTime;
    }

    public void Move(InputAction.CallbackContext ctx)
    {
		moveVector = new Vector3(ctx.ReadValue<Vector2>().x, 0, ctx.ReadValue<Vector2>().y);
    }
}

using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InputManager : MonoBehaviour
{
    public Vector3 MovementInput {get; private set;} = Vector3.zero;
    public bool DashInput {get; private set;} = false;

    public bool InteractInput {get; private set;} = false;

    void Update()
    {
        MovementInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0, Input.GetAxisRaw("Vertical"));
        DashInput = Input.GetButtonDown("Dash");
        InteractInput = Input.GetButtonDown("Interact");
    }
}

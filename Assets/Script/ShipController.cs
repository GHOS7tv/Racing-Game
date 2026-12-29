using UnityEngine;
using UnityEngine.InputSystem;

public class ShipController : MonoBehaviour
{
    [SerializeField]
    Transform model;

    [SerializeField]
    float maxSpeed = 50f;

    [SerializeField]
    float turnSpeed = 100f;

    float speed = 0f;
    float lean = 0f;

    void Update()
    {
        float gas = 0f;
        float brake = 0f;
        float turn = 0f;

        Gamepad pad = Gamepad.current;
        Keyboard keyboard = Keyboard.current;

        if (pad != null)
        {
            gas = pad.rightTrigger.ReadValue();
            brake = pad.leftTrigger.ReadValue();
            turn = pad.leftStick.x.ReadValue();
        }
        else if (keyboard != null)
        {
            if (keyboard.wKey.isPressed)
            {
                gas = 1f;
            }
            if (keyboard.sKey.isPressed)
            {
                brake = 1f;
            }
            if (keyboard.aKey.isPressed)
            {
                turn = -1f;
            }
            if (keyboard.dKey.isPressed)
            {
                turn = 1f;
            }
        }

        // velocità
        speed += gas * 20f * Time.deltaTime;
        speed -= brake * 40f * Time.deltaTime;
        if (gas == 0f)
        {
            speed -= 5f * Time.deltaTime;
        }
        if (speed > maxSpeed)
        {
            speed = maxSpeed;
        }
        if (speed < 0f)
        {
            speed = 0f;
        }

        // movimento
        transform.Rotate(0f, turn * turnSpeed * Time.deltaTime, 0f);
        transform.Translate(0f, 0f, speed * Time.deltaTime);

        // oscillazione destra e sinistra
        float newLean = Mathf.MoveTowards(lean, -30f * turn, 65f * Time.deltaTime);
        model.Rotate(0f, 0f, newLean - lean);
        lean = newLean;
    }
}

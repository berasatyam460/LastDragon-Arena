using UnityEngine;
using UnityEngine.InputSystem;

public class InputManager : MonoBehaviour
{
    public static PlayerInput playerInput;

    public static Vector2 moveInput;
    public static bool isFireAttackPressed;
    public static bool isTailAttackPressed;
    public static bool isFlyAttackPreesed;


    private InputAction moveAction;
    private InputAction fireAttackAction;
    private InputAction tailAttackAction;
    private InputAction flyAttackAction;

    void Awake()
    {
        playerInput=GetComponent<PlayerInput>();
        

        moveAction=playerInput.actions["Move"];
        fireAttackAction=playerInput.actions["FireAttack"];
        tailAttackAction=playerInput.actions["TailAttack"];
        flyAttackAction=playerInput.actions["FlyAttack"];

    }


    void Update()
    {
        moveInput=moveAction.ReadValue<Vector2>();


        isFireAttackPressed=fireAttackAction.WasPressedThisFrame();
        isTailAttackPressed=tailAttackAction.WasPressedThisFrame();
        isFlyAttackPreesed=flyAttackAction.WasPerformedThisFrame();
    }


}

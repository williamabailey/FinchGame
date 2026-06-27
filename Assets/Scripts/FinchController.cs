using System;
using Unity.VisualScripting;
using UnityEngine;
//This game is using Unity's new Input System.
//Configuration for the new system is an asset in Assets/Settings/FinchActions
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;

public class FinchController : MonoBehaviour
{

    [Header("Settings")]
    [SerializeField] private float _speed = 5f;
    [SerializeField] private float _extraFlyingSpeed = 1.5f;

    //public and static so the gamemanager can read it.
    public static bool _isFlying = false;

    [SerializeField] private float _Timer;

    [Header("Debug")]
    //cannot die
    [SerializeField] private bool _godMode = false;

    [Header("Inputs")]
    //In the new Input System, you have to declare your different actions as inputaction references variables. 

    //InputActionReference for flying is the equivalent to calling a reference to the input manager that has "Flying" as Shift key in Input Manager.
    [SerializeField] private InputActionReference Flying;
    //InputActionReference for moving is the equivalent to Input.GetAxis("Horizontal"); and Input.GetAxis("Vertical");
    //and declaring the arrow keys in Input Manager.
    [SerializeField] private InputActionReference Move;

    [Header("Audio")]
    [SerializeField] private AudioSource _sfxSource; //the audio source that manages finch's death and victory sounds.
    [SerializeField] private AudioClip _deathSFX; //Plays when you dieee!!!!
    [SerializeField] private AudioClip _victorySFX; //Plays when you win the game.

    [Header("Collisions")]
    [SerializeField] private TilemapCollider2D _waterCollision;

    private Rigidbody2D _rigidbody2D;
    public static Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private Vector2 _moveInput;
    private Vector2 _lastmoveInput;
    private bool _inWater;


    //in animation tree. constant strings are imported from the aseprite importer.
    private const string _horizontalParameter = "Horizontal";
    private const string _verticalParameter = "Vertical";
    private const string _lasthorizontalParameter = "LastHorizontal";
    private const string _lastverticalParameter = "LastVertical";
    private const string _isFlyingParameter = "IsFlying";

    private void Start()
    {

        _rigidbody2D = GetComponent<Rigidbody2D>();
        _animator = GetComponentInChildren<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _waterCollision = GetComponent<TilemapCollider2D>();
        _lastmoveInput.y = -1;
        SetCharToFront();

    }

    private void Update()
    {
        GetInput();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        //OnTriggerEnter will only check if the player is walking in the water once...
        //so I made _inWater bool that turns on and off when the player leaves and exits the water.
        if (other.CompareTag("Water")) _inWater = true;
        //Play Victory SFX when we have reached the victory point and won the game.
        if (other.CompareTag("Victory")) PlayVictorySFX();
    }

    private void PlayVictorySFX()
    {
        //plays victory sound
        if (_sfxSource) //if sfx source exists (declared in Unity)
        {
            if (_victorySFX) //if victory sfx exists (declared in Unity)
            {
                _sfxSource.clip = _victorySFX; //assigning victory sfx clip to play on jukebox
                _sfxSource.Play(); //plays the sfx in-game.
            }
            else Debug.LogError("Victory SFX not configured. Hook it up in the editor."); //If the victory sfx wasn't declared
        }
        else Debug.LogError("SFX source not configured. Hook it up in the editor."); //If the sfx source wasn't declared
    }

    private void OnTriggerExit2D(Collider2D other) //When the player leaves the water area, the game would know they wouldn't be in the water.
    {
        _inWater = false;
    }

    private void KillDatBird() //
    {
        //plays death sound
        if (_sfxSource) //if sfx source exists (declared in Unity)
        {
            if (_deathSFX) //if death sfx exists (declared in Unity)
            {
                _sfxSource.clip = _deathSFX; //assigning death sfx clip to play on jukebox
                _sfxSource.Play(); //plays the sfx in-game.
            }
            else Debug.LogError("Death SFX not configured. Hook it up in the editor."); //If the death sfx wasn't declared
        }
        else Debug.LogError("SFX source not configured. Hook it up in the editor."); //If the sfx source wasn't declared
        
        //destroys the character and then executes game over to the game manager.
        //Destroy(gameObject);
        GameManager.Instance.GameOver();
    }

    private void SetCharToFront() //setting the default position
    {
        _animator.SetFloat(_lasthorizontalParameter, 0);
        _animator.SetFloat(_lastverticalParameter, -1);
    }

    private void SetAnimations() //Updating the walking animations
    {
        _animator.SetFloat(_horizontalParameter, _moveInput.x);
        _animator.SetFloat(_verticalParameter, _moveInput.y);

        if (_moveInput != Vector2.zero)
        {
            _animator.SetFloat(_lasthorizontalParameter, _moveInput.x);
            _animator.SetFloat(_lastverticalParameter, _moveInput.y);
        }    
    }

    private void GetInput( )
    {
        //Move.action.ReadValue<Vector2>(); is the equivleant to setting velocity to Input.GetButtonDown("Vertical") and Input.GetButtonDown("Horizontal")
        //and grabbing the axis in a Vector2 format.
        _moveInput = Move.action.ReadValue<Vector2>();

        //                  FOR THE AUTO-RUNNING/FLYING SYSTEM:

        //(This was made before I didn't understand applying force lmao.)
        //What I did here previously was record the last movement speed by the player,
        //which then would automatically add towards the velocity for the flying mode.

        if (_moveInput != Vector2.zero)
        {
            _lastmoveInput.x = _moveInput.x;
            _lastmoveInput.y = _moveInput.y;
            _lastmoveInput = Vector2.ClampMagnitude(_lastmoveInput, 1f);
        }
    }


    private void FixedUpdate()
    {
        //The counting every second when flying function
        FlightCounter();

        //different speeds for walking and flying.
        if (!_isFlying) _rigidbody2D.linearVelocity = _moveInput * _speed * Time.deltaTime;

        //applying speed 
        else _rigidbody2D.linearVelocity = _lastmoveInput * _speed * _extraFlyingSpeed * Time.deltaTime;

        //when the player is in the water and not flying AND NOT IN GOD MODE (Debug Mode), they will die!
        if (!_isFlying && _inWater && !_godMode) KillDatBird();

        //Update Animation Tree
        SetAnimations();
    }

    private void FlightCounter()
    {
        if (_isFlying)
        {
            _Timer += Time.deltaTime; //Flight counter is set by the timer, which is recorded using deltaTime. 
            //The timer is used to record if a second has passed in the game, which after a second, a flightpoint would be removed.
            if (_Timer >= 1) //After one second has passed, the timer would reset to count for the next second, and would remove a flightpoint in gamemanager.
            {
                //reset the timer
                _Timer = 0;
                //remove a flightpoint
                GameManager.Instance.RemoveFP(1);
            }
        }
    }

    //Flying.action.performed is the equivalent to GetButtonDown.("Flying"); from the old input manager.
    private void OnEnable() //When SHIFT Key or Flying Mode Key is pressed, InputToggleFlyingMode function will be called.
    {
        Flying.action.performed += InputToggleFlyingMode;
    }
    private void OnDisable() //When SHIFT Key or Flying Mode Key is pressed, InputToggleFlyingMode function will be called.
    {
        Flying.action.performed -= InputToggleFlyingMode;
    }

    //You place your input actions in a new function under InputAction.CallbackContexxt in the new system.
    private void InputToggleFlyingMode(InputAction.CallbackContext context)
    {
        if (GameManager.Instance.flightpoints > 0 || GameManager.Instance.infiniteMode) //Disable flying mode if there is NO flightpoints.
        {
            ToggleFlyingMode();
        }
    }

    public static void ToggleFlyingMode()
    {
        _isFlying = _isFlying ? false : true; //if flying mode is disabled, enable it.
        _isFlying = _isFlying ? true : false; //if flying mode is enabled, disable it.
        if (_isFlying)
        {
            _animator.SetBool(_isFlyingParameter, true); //enable flying animation
        }
        else
        {
            _animator.SetBool(_isFlyingParameter, false); //revert back to walking animation
        }
    }
}

using UnityEngine;

namespace ChaosRun.Player
{
    public class MobileInputManager : MonoBehaviour
    {
        public static MobileInputManager Instance { get; private set; }

        [Header("Joystick")]
        [SerializeField] private RectTransform joystickArea;
        [SerializeField] private RectTransform joystickHandle;
        [SerializeField] private float joystickRadius = 50f;
        [SerializeField] private float deadZone = 0.1f;

        [Header("Buttons")]
        [SerializeField] private UnityEngine.UI.Button jumpButton;
        [SerializeField] private UnityEngine.UI.Button slideButton;
        [SerializeField] private UnityEngine.UI.Button dashButton;
        [SerializeField] private UnityEngine.UI.Button[] abilityButtons;

        [Header("Output")]
        [SerializeField] private float horizontalInput;
        [SerializeField] private bool jumpPressed;
        [SerializeField] private bool slidePressed;
        [SerializeField] private bool dashPressed;
        [SerializeField] private int selectedAbilityIndex = -1;

        private Vector2 joystickStartPos;
        private bool joystickActive;
        private int joystickTouchId = -1;

        public float HorizontalInput => horizontalInput;
        public bool JumpPressed => jumpPressed;
        public bool SlidePressed => slidePressed;
        public bool DashPressed => dashPressed;
        public int SelectedAbilityIndex => selectedAbilityIndex;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        private void Start()
        {
            SetupTouchControls();
        }

        private void SetupTouchControls()
        {
            if (jumpButton != null)
            {
                jumpButton.onClick.AddListener(OnJumpPressed);
            }
            if (slideButton != null)
            {
                slideButton.onClick.AddListener(OnSlidePressed);
            }
            if (dashButton != null)
            {
                dashButton.onClick.AddListener(OnDashPressed);
            }

            for (int i = 0; i < abilityButtons.Length; i++)
            {
                int idx = i;
                abilityButtons[i].onClick.AddListener(() => OnAbilityPressed(idx));
            }
        }

        private void Update()
        {
            ProcessTouchInput();
        }

        private void ProcessTouchInput()
        {
            for (int i = 0; i < Input.touchCount; i++)
            {
                Touch touch = Input.GetTouch(i);

                if (joystickArea != null && RectTransformUtility.RectangleContainsScreenPoint(joystickArea, touch.position))
                {
                    if (touch.phase == TouchPhase.Began && joystickTouchId == -1)
                    {
                        joystickTouchId = touch.fingerId;
                        joystickActive = true;
                        joystickStartPos = touch.position;
                    }

                    if (touch.fingerId == joystickTouchId && joystickActive)
                    {
                        Vector2 delta = touch.position - joystickStartPos;
                        float distance = delta.magnitude;

                        if (distance > joystickRadius)
                        {
                            delta = delta.normalized * joystickRadius;
                        }

                        joystickHandle.anchoredPosition = delta;

                        float inputVal = delta.x / joystickRadius;
                        horizontalInput = Mathf.Abs(inputVal) > deadZone ? inputVal : 0f;
                    }
                }

                if (touch.phase == TouchPhase.Ended || touch.phase == TouchPhase.Canceled)
                {
                    if (touch.fingerId == joystickTouchId)
                    {
                        joystickTouchId = -1;
                        joystickActive = false;
                        joystickHandle.anchoredPosition = Vector2.zero;
                        horizontalInput = 0;
                    }
                }
            }
        }

        private void OnJumpPressed()
        {
            jumpPressed = true;
            Invoke(nameof(ResetJump), 0.1f);
        }

        private void ResetJump()
        {
            jumpPressed = false;
        }

        private void OnSlidePressed()
        {
            slidePressed = true;
            Invoke(nameof(ResetSlide), 0.1f);
        }

        private void ResetSlide()
        {
            slidePressed = false;
        }

        private void OnDashPressed()
        {
            dashPressed = true;
            Invoke(nameof(ResetDash), 0.1f);
        }

        private void ResetDash()
        {
            dashPressed = false;
        }

        private void OnAbilityPressed(int index)
        {
            selectedAbilityIndex = index;
            Invoke(nameof(ResetAbility), 0.1f);
        }

        private void ResetAbility()
        {
            selectedAbilityIndex = -1;
        }

        public void ResetAllInput()
        {
            horizontalInput = 0;
            jumpPressed = false;
            slidePressed = false;
            dashPressed = false;
            selectedAbilityIndex = -1;
        }
    }
}

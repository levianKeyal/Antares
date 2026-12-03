using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
public enum CannonPhysicsMode
{
    Tutorial,
    SolveInitialVelocity,
    SolveRange,
    SolveAngle,
    SolveTotalFlyingTime,
    SolveTimeToMaxHeigth,
    SolveMaxHeight,
    SolveVelocityY,
    SolveTotalVelocity
}
public class FireCanonManager : MonoBehaviour
{
    public FormulaSustitution formulaSustition;
    [Header("Physics Mode")]
    public CannonPhysicsMode physicsMode = CannonPhysicsMode.Tutorial;
    [Header("UI")]
    public TMP_Text angleText;
    public TMP_Text velocityValue;
    public Slider velocitySlider;
    [Header("UI Holders")]
    public GameObject cannonHolder;
    public CanvasGroup cannonHolderCanvasGroup;
    public GameObject velocityHolder;
    public CanvasGroup velocityHolderCanvasGroup;
    public GameObject fireButtonHolder;
    [Header("Cannon Ball View")]
    public float cannonBallViewFadeDuration = 1f;
    [Header("Answer Input")]
    public GameObject answerHolder;
    public CanvasGroup answerHolderCanvasGroup;
    public GameObject answerKeyboardHolder;
    public InGameAnswerKeyboard answerKeyboard;
    public TMP_InputField answerInputField;
    public TMP_Text answerPromptText;
    [Header("Velocity Flight Indicators")]
    public TMP_Text velocityFlightTimeText;
    public TMP_Text velocityFlightVxText;
    public TMP_Text velocityFlightVyText;

    [Header("Formula")]
    public GameObject formulaHolder;
    public CanvasGroup formulaHolderCanvasGroup;
    public GameObject pergaminoFormula;
    public GameObject pergaminoFormulaSustituida;
    public bool showPergaminoFormula;
    public bool showPergaminoFormulaSustituida;
    [Header("UI Rotation")]
    public RectTransform angleTextTransform;
    [Header("References")]
    public Transform cannonMuzzle;
    public GameObject cannonBallPrefab;
    [Header("Cannon")]
    public CannonAimUI cannonAimUI;
    public GameObject cannonFireFx;
    public GameObject cannonballFiredFx;
    public Button fireButton;
    [Header("Student Performance")]
    [SerializeField] private StudentPerformanceTracker performanceTracker;
    [Header("Physics")]
    [Header("Velocity Range")]
    public float minInitialVelocity = 5f;
    public float maxInitialVelocity = 50f;
    public float initialVelocity = 20f;
    public float gravity = 9.81f;
    public float currentAngle;
    public float currentRange;
    [Tooltip("Elapsed real time since the cannon ball was fired.")]
    public float timer;
    [Tooltip("Total flight time calculated from the current physics values.")]
    [FormerlySerializedAs("challengeTotalTime")]
    [FormerlySerializedAs("totalTime")]
    public float totalFlyingTime;
    [Tooltip("Time needed for the ball to reach the highest point of its arc.")]
    [InspectorName("TimeToMaxHeight")]
    public float timeToMaxHeight;
    [Tooltip("Maximum height reached by the cannon ball.")]
    [InspectorName("MaxHeight")]
    public float maxHeight;
    [Header("Challenge Data")]
    [Tooltip("Range given by the problem when the mode needs it.")]
    public float challengeRange = 25f;
    [Tooltip("Initial velocity given by the problem when the mode needs it.")]
    public float challengeInitialVelocity = 20f;
    [Tooltip("Angle given by the problem when the mode needs it.")]
    [Range(0f, 89.9f)]
    public float challengeAngle = 35f;
    [Tooltip("Total flight time for the challenge values.")]
    public float challengeTotalFlyingTime;
    [Tooltip("Time to reach the highest point for the challenge values.")]
    public float challengeTimeToMaxHeight;
    [Tooltip("Maximum height for the challenge values.")]
    public float challengeMaxHeight;
    [Header("Challenge Data UI")]
    public TMP_Text challengeRangeText;
    public TMP_Text challengeInitialVelocityText;
    public TMP_Text challengeAngleText;
    public TMP_Text challengeTotalFlyingTimeText;
    public TMP_Text challengeTimeToMaxHeightText;
    public TMP_Text challengeMaxHeightText;

    [Header("Validation Settings UI")]
    public TMP_Text validationModeText;
    public float validationModeColorTransitionDuration = 1.5f;

    [Header("Challenge Seeds")]
    [Tooltip("Angle used to generate challenge values when the mode needs a seed angle.")]
    [Range(0f, 89.9f)]
    [HideInInspector]
    public float challengeAngleSeed = 35f;
    [Tooltip("Initial velocity used to generate challenge values when the mode needs a seed velocity.")]
    [HideInInspector]
    public float challengeInitialVelocitySeed = 20f;
    [Tooltip("Minimum range allowed when randomizing Solve Range challenges.")]
    [Header("Solve Range Movement")]
    [HideInInspector]
    public float solveRangeMoveDuration = 0.75f;
    [HideInInspector]
    public float solveRangeFireDelay = 1f;
    bool isSolveRangeSequenceRunning;
    bool isFireButtonDelayRunning;
    bool isFlightTimerRunning;
    CannonBall activeCannonBall;
    CannonBall.VelocityFlightSnapshot velocityFlightSnapshot;
    CannonBall velocityFlightSnapshotBall;
    bool hasVelocityFlightSnapshot;
    bool velocityAnswerValidated;
    bool velocityAnswerCorrect;
    bool velocityQuestionReadyLogged;
    CannonPhysicsMode cachedPhysicsMode = (CannonPhysicsMode)(-1);
    bool cachedAnswerInputVisible;
    bool cachedTutorialUIVisible;
    bool cachedFormulaHolderVisible;
    bool cachedTrajectoryVisible;
    bool cachedTrajectoryStateInitialized;
    Vector3 cachedTrajectoryMuzzlePosition;
    Vector3 cachedTrajectoryMuzzleForward;
    float cachedTrajectoryInitialVelocity;
    float cachedTrajectoryGravity;
    CannonPhysicsMode cachedTrajectoryPhysicsMode = (CannonPhysicsMode)(-1);
    bool cachedEncounterActive;
    Coroutine cannonHolderFadeRoutine;
    Coroutine velocityHolderFadeRoutine;
    Coroutine answerHolderFadeRoutine;
    Coroutine formulaHolderFadeRoutine;
    Coroutine validationModeColorRoutine;
    Coroutine velocityQuestionRoutine;
    Coroutine automaticVelocityShotRoutine;
    bool automaticVelocityShotPending;
    bool automaticVelocityShotFired;
    float automaticVelocityShotTimeout;
    GameObject automaticVelocityShotObjective;
    bool automaticVelocityImpactDelayPending;
    Coroutine automaticVelocityImpactDelayRoutine;
    [Header("Challenge Target")]
    [HideInInspector]
    public Vector3 challengeTargetCenter;
    [HideInInspector]
    public Vector3 challengePlayerPosition;
    [HideInInspector]
    public float challengeTargetDistance;
    [Header("User Answer")]
    [Tooltip("Value entered by the player. UI can write here later.")]
    public float userAnswerValue;
    [Header("Resolved Launch")]
    [HideInInspector]
    public float resolvedLaunchVelocity;
    [HideInInspector]
    public float resolvedLaunchAngle;
    [HideInInspector]
    public float resolvedLaunchRange;
    public float maxRange => (maxInitialVelocity * maxInitialVelocity) / gravity;
    [Header("Trajectory")]
    public bool showTrajectory = true;
    public GameObject trajectoryDotPrefab;
    public int maxDots = 100;
    public float dotSpacing = 0.15f;
    public float trajectoryTimeStep = 0.1f;
    [Header("Dot Animation")]
    public bool enableDotPulse = true;
    public float dotPulseSpeed = 6f;
    public float dotMinScale = 0.8f;
    public float dotMaxScale = 1.2f;
    [Space]
    public bool enableDotFade = true;
    public float dotFadeSpeed = 4f;
    public float dotFadeOffset = 0.15f;
    public float dotMinAlpha = 0.1f;
    public float dotMaxAlpha = 1f;
    [Header("Ground")]
    public LayerMask groundLayer;
    List<GameObject> trajectoryDots =
        new List<GameObject>();
    // UNITY
    // ====================================
    void Start()
    {
        formulaSustition = GetComponent<FormulaSustitution>();
        if (cannonAimUI != null)
        {
            cannonAimUI.onAngleChanged += HandleCannonAngleChanged;
        }
        CreateTrajectoryPool();
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            InitializeVelocitySlider();
        }
        else if (velocitySlider != null)
        {
            velocitySlider.interactable = false;
        }
        InitializeAnswerInput();
        HideAnswerKeyboard();
        RefreshModeState(true);
        RefreshPergaminosState();
        StartValidationModeColorEffect();
    }
    void OnValidate()
    {
        if (!Application.isPlaying)
        {
            UpdateTotalTime();
        }
    }
    void OnEnable()
    {
        if (!Application.isPlaying)
        {
            return;
        }
        RefreshPergaminosState();
        StartValidationModeColorEffect();
    }
    void OnDisable()
    {
        StopValidationModeColorEffect();
    }
    void OnDestroy()
    {
        StopValidationModeColorEffect();
        if (cannonAimUI != null)
        {
            cannonAimUI.onAngleChanged -= HandleCannonAngleChanged;
        }
    }
    void Update()
    {
        // ====================================
        // CINEMATIC PAUSE
        // ====================================
        GameSettings settings = GameSettings.Instance;
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        bool encounterActive =
            startGamePlay != null &&
            startGamePlay.encounterActive;
        if (physicsMode != cachedPhysicsMode)
        {
            RefreshModeState(true);
        }
        if (cachedEncounterActive != encounterActive)
        {
            cachedEncounterActive = encounterActive;
            if (encounterActive)
            {
                RefreshPergaminosState();
            }
        }
        if (IsVelocityFlightChallenge() && encounterActive)
        {
            ScheduleAutomaticVelocityShot();
        }
        if (automaticVelocityShotFired &&
            !automaticVelocityImpactDelayPending &&
            (settings == null || !settings.cinematicPause) &&
            timer > automaticVelocityShotTimeout)
        {
            FinalizeAutomaticVelocityShot();
        }
        else if (automaticVelocityShotFired &&
                 !automaticVelocityImpactDelayPending &&
                 (settings == null || !settings.cinematicPause) &&
                 !HasActiveCannonBall() && timer > 0.1f)
        {
            FinalizeAutomaticVelocityShot();
        }
        if (settings != null && settings.cinematicPause)
        {
            return;
        }
        if (isFlightTimerRunning)
        {
            timer += Time.unscaledDeltaTime;
        }
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            // ====================================
            // SLIDER INTERACTION
            // ====================================
        if (velocitySlider != null)
        {
            velocitySlider.interactable =
                settings == null || !settings.cinematicPause;
        }
            CalculateRange();
        }
        UpdateTrajectory(encounterActive);
        // TEST FIRE
        if (
            encounterActive
            &&
            Input.GetKeyDown(KeyCode.Space)
            )
        {
            if (Fire())
            {
                Instantiate(cannonballFiredFx);
                Instantiate(cannonFireFx, cannonMuzzle.position, Quaternion.identity);
            }
        }
    }
    public void FireButton()
    {
        // ====================================
        // CINEMATIC PAUSE
        // ====================================
        GameSettings settings = GameSettings.Instance;
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        if (settings != null && settings.cinematicPause)
            return;
        bool encounterActive =
            startGamePlay != null &&
            startGamePlay.encounterActive;
        if (!encounterActive)
            return;
        if (HasActiveCannonBall())
        {
            return;
        }
        ClearVelocityFlightSnapshot();
        HideAnswerKeyboard();
        if (physicsMode == CannonPhysicsMode.SolveRange)
        {
            if (!isSolveRangeSequenceRunning)
            {
                StartCoroutine(PrepareSolveRangeShotSequence());
            }
            return;
        }
        if (Fire())
        {
            Instantiate(cannonballFiredFx);
            Instantiate(cannonFireFx, cannonMuzzle.position, Quaternion.identity);
        }
    }
    public void FireButtonAfterDelay(float delaySeconds)
    {
        if (isFireButtonDelayRunning)
        {
            return;
        }
        StartCoroutine(FireButtonAfterDelayRoutine(delaySeconds));
    }
    IEnumerator FireButtonAfterDelayRoutine(float delaySeconds)
    {
        isFireButtonDelayRunning = true;
        HideAnswerKeyboard();
        if (delaySeconds > 0f)
        {
            yield return new WaitForSecondsRealtime(delaySeconds);
        }
        if (!CanFireNow())
        {
            isFireButtonDelayRunning = false;
            yield break;
        }
        FireButton();
        isFireButtonDelayRunning = false;
    }
    public bool CanOpenAnswerKeyboard()
    {
        if (IsVelocityFlightChallenge())
        {
            return GameSettings.Instance != null &&
                   GameSettings.Instance.cinematicPause &&
                   HasVelocityFlightSnapshot;
        }
        return physicsMode != CannonPhysicsMode.Tutorial &&
               !HasActiveCannonBall();
    }
    bool CanFireNow()
    {
        GameSettings settings = GameSettings.Instance;
        if (settings != null && settings.cinematicPause)
        {
            return false;
        }
        if (StartGamePlay.Instance == null ||
            !StartGamePlay.Instance.encounterActive)
        {
            return false;
        }
        return !HasActiveCannonBall();
    }
    // ====================================
    // CALCULATE RANGE
    // ====================================    // ====================================
    void CalculateRange()
    {
        // ====================================
        // VISUAL ANGLE
        // ====================================
        float visualAngle =
            cannonAimUI != null
                ? cannonAimUI.GetCurrentAngle()
                : currentAngle;
        // ====================================
        // PHYSICAL ANGLE
        // ====================================
        currentAngle =
            Mathf.Abs(visualAngle);
        // ====================================
        // UPDATE UI
        // ====================================
        if (angleText != null)
        {
            angleText.text = currentAngle.ToString("F1") + (char)176;
        }
        // ====================================
        // KEEP TEXT READABLE
        // ====================================
        if (angleTextTransform != null)
        {
            angleTextTransform.rotation =
                Quaternion.identity;
        }
        // ====================================
        // CALCULATE RANGE
        // ====================================
        currentRange =
            CalculateRangeFrom(
                initialVelocity,
                currentAngle
            );
        UpdateResolvedLaunchValues();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
    }
    void HandleCannonAngleChanged(float angle)
    {
        currentAngle = Mathf.Abs(angle);
        UpdateTotalTime();
    }
    public float CalculateRangeFrom(float velocity, float angleDegrees)
    {
        float radians =
            Mathf.Abs(angleDegrees) *
            Mathf.Deg2Rad;
        return (
            velocity *
            velocity *
            Mathf.Sin(2f * radians)
        ) / gravity;
    }
    public bool TryCalculateInitialVelocity(
        float range,
        float angleDegrees,
        out float velocity)
    {
        velocity = 0f;
        if (gravity <= 0f || range < 0f)
        {
            return false;
        }
        float radians =
            Mathf.Abs(angleDegrees) *
            Mathf.Deg2Rad;
        float sinDoubleAngle =
            Mathf.Sin(2f * radians);
        if (Mathf.Abs(sinDoubleAngle) < 0.0001f)
        {
            return false;
        }
        float value =
            (range * gravity) /
            sinDoubleAngle;
        if (value < 0f)
        {
            return false;
        }
        velocity =
            Mathf.Sqrt(value);
        return !float.IsNaN(velocity) &&
               !float.IsInfinity(velocity);
    }
    public bool TryCalculateRange(
        float velocity,
        float angleDegrees,
        out float range)
    {
        range = CalculateRangeFrom(
            velocity,
            angleDegrees
        );
        return !float.IsNaN(range) &&
               !float.IsInfinity(range);
    }
    public bool TryCalculatePrincipalAngle(
        float range,
        float velocity,
        out float angleDegrees)
    {
        angleDegrees = 0f;
        if (gravity <= 0f || velocity <= 0f || range < 0f)
        {
            return false;
        }
        float ratio =
            (range * gravity) /
            (velocity * velocity);
        if (ratio < -1f || ratio > 1f)
        {
            return false;
        }
        float doubleAngleRadians =
            Mathf.Asin(ratio);
        angleDegrees =
            (doubleAngleRadians * Mathf.Rad2Deg) / 2f;
        return !float.IsNaN(angleDegrees) &&
               !float.IsInfinity(angleDegrees);
    }
    float GetSolveAngleChallengeVelocity()
    {
        return Mathf.Max(0.1f, maxInitialVelocity);
    }
    public bool TryGetExpectedAnswer(out float expectedAnswer)
    {
        expectedAnswer = 0f;
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveInitialVelocity:
                return TryCalculateInitialVelocity(
                    challengeRange,
                    challengeAngle,
                    out expectedAnswer
                );
            case CannonPhysicsMode.SolveRange:
                return TryCalculateRange(
                    GetSolveAngleChallengeVelocity(),
                    challengeAngle,
                    out expectedAnswer
                );
            case CannonPhysicsMode.SolveAngle:
                return TryCalculatePrincipalAngle(
                    challengeRange,
                    GetSolveAngleChallengeVelocity(),
                    out expectedAnswer
                );
            case CannonPhysicsMode.SolveTotalFlyingTime:
                expectedAnswer = challengeTotalFlyingTime;
                return true;
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
                expectedAnswer = challengeTimeToMaxHeight;
                return true;
            case CannonPhysicsMode.SolveMaxHeight:
                expectedAnswer = challengeMaxHeight;
                return true;
            case CannonPhysicsMode.Tutorial:
            default:
                expectedAnswer = CalculateRangeFrom(
                    initialVelocity,
                    currentAngle
                );
                return true;
        }
    }
    public bool ValidateUserAnswer()
    {
        return ValidateUserAnswer(userAnswerValue);
    }
    public bool ValidateUserAnswer(float value)
    {
        if (!TryGetExpectedAnswer(out float expectedAnswer))
        {
            return false;
        }
        GameSettings settings =
            GameSettings.Instance;
        if (settings == null)
        {
            return Mathf.Approximately(
                value,
                expectedAnswer
            );
        }
        return MathValidator.Validate(
            (decimal)expectedAnswer,
            (decimal)value,
            settings.decimals,
            settings.validationMode
        );
    }
    public void SetUserAnswerValue(float value)
    {
        userAnswerValue = value;
        SyncModeValues();
        UpdateResolvedLaunchValues();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
    }
    public void SetUserAnswerValue(string value)
    {
        userAnswerValue = ParseAnswerValue(value);
        SyncModeValues();
        UpdateResolvedLaunchValues();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
    }
    float ParseAnswerValue(string value)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            return 0f;
        }
        value = value.Trim();
        if (float.TryParse(
            value,
            System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture,
            out float parsedValue))
        {
            return parsedValue;
        }
        value = value.Replace(',', '.');
        if (float.TryParse(
            value,
            System.Globalization.NumberStyles.Float,
            System.Globalization.CultureInfo.InvariantCulture,
            out parsedValue))
        {
            return parsedValue;
        }
        if (float.TryParse(value, out parsedValue))
        {
            return parsedValue;
        }
        return 0f;
    }
    public void SyncUserAnswerFromInputField()
    {
        if (answerInputField == null)
        {
            return;
        }
        SetUserAnswerValue(answerInputField.text);
    }
    public bool TryGetResolvedLaunchData(
        out float launchVelocity,
        out float launchAngle,
        out float launchRange)
    {
        UpdateResolvedLaunchValues();
        launchVelocity = resolvedLaunchVelocity;
        launchAngle = resolvedLaunchAngle;
        launchRange = resolvedLaunchRange;
        return !float.IsNaN(launchVelocity) &&
               !float.IsNaN(launchAngle) &&
               !float.IsNaN(launchRange);
    }

    void InitializeAnswerInput()
    {
        if (answerInputField == null)
        {
            return;
        }
        answerInputField.onValueChanged.AddListener(SetUserAnswerValue);
        answerInputField.onEndEdit.AddListener(SetUserAnswerValue);
        answerInputField.SetTextWithoutNotify(string.Empty);
        userAnswerValue = 0f;
    }
    void UpdateAnswerPrompt()
    {
        if (answerPromptText != null)
        {
            answerPromptText.text = GetModePrompt();
        }
    }
    void RefreshModeState(bool force)
    {
        if (!force && physicsMode == cachedPhysicsMode)
        {
            return;
        }
        cachedPhysicsMode = physicsMode;
        UpdateAnswerInputVisibility(true);
        UpdateTutorialUIVisibility(true);
        UpdateFormulaHolderVisibility(true);
        UpdateAnswerPrompt();
        UpdateChallengeDataUI();
        SyncModeValues();
        UpdateResolvedLaunchValues();
        UpdateFireButtonInteractable();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
    }
    IEnumerator ShowVelocityQuestionAfterZoom()
    {
        while (StartGamePlay.Instance != null && StartGamePlay.Instance.IsBattleTransitionInProgress()) yield return null;
        velocityQuestionRoutine = null;
        if (IsVelocityFlightChallenge() && HasVelocityFlightSnapshot) SetVelocityFlightIndicatorsVisible(true);
    }

    void SetVelocityFlightIndicatorsVisible(bool visible)
    {
        if (!TryGetVelocityFlightSnapshot(out CannonBall.VelocityFlightSnapshot snapshot)) visible = false;
        if (velocityFlightTimeText != null) { velocityFlightTimeText.gameObject.SetActive(visible && physicsMode == CannonPhysicsMode.SolveVelocityY); if (visible) velocityFlightTimeText.text = $"t = {snapshot.ElapsedTime.ToString("F2")}"; }
        if (velocityFlightVxText != null) { velocityFlightVxText.gameObject.SetActive(visible && physicsMode == CannonPhysicsMode.SolveTotalVelocity); if (visible) velocityFlightVxText.text = $"Vx = {snapshot.HorizontalVelocity.ToString("F2")}"; }
        if (velocityFlightVyText != null) { velocityFlightVyText.gameObject.SetActive(visible && physicsMode == CannonPhysicsMode.SolveTotalVelocity); if (visible) velocityFlightVyText.text = $"Vy = {snapshot.VerticalVelocity.ToString("F2")}"; }
        if (answerHolderCanvasGroup != null) FadeCanvasGroup(answerHolderCanvasGroup, visible ? 1f : 0f, ref answerHolderFadeRoutine);
        if (answerInputField != null) answerInputField.interactable = visible;
        if (visible)
        {
            ShowAnswerKeyboard();
            LogVelocityQuestionReady();
        }
        else HideAnswerKeyboard();
    }
    public void EnterCannonBallView()
    {
        FadeCanvasGroup(cannonHolderCanvasGroup, 0f, ref cannonHolderFadeRoutine);
        FadeCanvasGroup(velocityHolderCanvasGroup, 0f, ref velocityHolderFadeRoutine);
        FadeCanvasGroup(formulaHolderCanvasGroup, 0f, ref formulaHolderFadeRoutine);
        SetGameObjectActive(fireButtonHolder, false);
        HideAnswerKeyboard();
        if (IsVelocityFlightChallenge() && HasVelocityFlightSnapshot)
        {
            if (velocityQuestionRoutine != null) StopCoroutine(velocityQuestionRoutine);
            velocityQuestionRoutine = StartCoroutine(ShowVelocityQuestionAfterZoom());
        }
    }
    public void ExitCannonBallView()
    {
        if (velocityQuestionRoutine != null)
        {
            StopCoroutine(velocityQuestionRoutine);
            velocityQuestionRoutine = null;
        }
        SetVelocityFlightIndicatorsVisible(false);
        RefreshModeState(true);
    }
    public void RefreshPergaminosState()
    {
        ApplyPergaminoFormulaState();
        ApplyPergaminoFormulaSustituidaState();
    }
    public void ApplyPergaminoFormulaState()
    {
        SetGameObjectActive(pergaminoFormula, showPergaminoFormula);
    }
    public void ApplyPergaminoFormulaSustituidaState()
    {
        SetGameObjectActive(
            pergaminoFormulaSustituida,
            showPergaminoFormulaSustituida
        );
    }
    public void SetPergaminoFormulaVisible(bool visible)
    {
        showPergaminoFormula = visible;
        ApplyPergaminoFormulaState();
    }
    public void SetPergaminoFormulaSustituidaVisible(bool visible)
    {
        showPergaminoFormulaSustituida = visible;
        ApplyPergaminoFormulaSustituidaState();
    }
    void UpdateChallengeDataUI()
    {
        UpdateChallengeFlightData();
        bool isSolveInitialVelocity =
            physicsMode == CannonPhysicsMode.SolveInitialVelocity;
        bool isSolveRange = physicsMode == CannonPhysicsMode.SolveRange;
        bool isSolveAngle = physicsMode == CannonPhysicsMode.SolveAngle;
        bool isSolveTotalFlyingTime =
            physicsMode == CannonPhysicsMode.SolveTotalFlyingTime;
        bool isSolveTimeToMaxHeigth =
            physicsMode == CannonPhysicsMode.SolveTimeToMaxHeigth;
        bool isSolveMaxHeight =
            physicsMode == CannonPhysicsMode.SolveMaxHeight;
        if (challengeRangeText != null)
        {
            challengeRangeText.text = isSolveInitialVelocity ||
                isSolveAngle ||
                isSolveTotalFlyingTime ||
                isSolveTimeToMaxHeigth ||
                isSolveMaxHeight
                ? challengeRange.ToString("F2") + " m"
                : isSolveRange
                    ? "??"
                    : challengeRange.ToString("F2") + " m";
        }
        if (challengeInitialVelocityText != null)
        {
            challengeInitialVelocityText.text = IsVelocityFlightChallenge()
                ? challengeInitialVelocity.ToString("F2") + " m/s"
                : isSolveRange || isSolveAngle || isSolveTotalFlyingTime || isSolveTimeToMaxHeigth || isSolveMaxHeight
                    ? challengeInitialVelocity.ToString("F2") + " m/s"
                    : isSolveInitialVelocity ? "??" : challengeInitialVelocity.ToString("F2") + " m/s";
        }
        if (challengeAngleText != null)
        {
            challengeAngleText.text = isSolveInitialVelocity || isSolveRange
                ? challengeAngle.ToString("F1") + (char)176
                : isSolveAngle ? "??" : challengeAngle.ToString("F1") + (char)176;
        }
        if (challengeTotalFlyingTimeText != null)
        {
            challengeTotalFlyingTimeText.text =
                isSolveTotalFlyingTime
                    ? "??"
                    : challengeTotalFlyingTime.ToString("F2") + " s";
        }
        if (challengeTimeToMaxHeightText != null)
        {
            challengeTimeToMaxHeightText.text =
                isSolveTimeToMaxHeigth
                    ? "??"
                    : challengeTimeToMaxHeight.ToString("F2") + " s";
        }
        if (challengeMaxHeightText != null)
        {
            challengeMaxHeightText.text =
                isSolveMaxHeight
                    ? "??"
                    : challengeMaxHeight.ToString("F2") + " m";
        }
        UpdateValidationSettingsUI();
    }
    void UpdateValidationSettingsUI()
    {
        GameSettings settings = GameSettings.Instance;
        if (settings == null || validationModeText == null)
        {
            return;
        }
        validationModeText.text = GetValidationSettingsLabel(
            settings.validationMode,
            settings.decimals
        );
        StartValidationModeColorEffect();
    }
    void StartValidationModeColorEffect()
    {
        if (!Application.isPlaying || validationModeText == null)
        {
            return;
        }
        if (validationModeColorRoutine != null)
        {
            return;
        }
        validationModeColorRoutine =
            StartCoroutine(ValidationModeColorPulseRoutine());
    }
    void StopValidationModeColorEffect()
    {
        if (validationModeColorRoutine == null)
        {
            return;
        }
        StopCoroutine(validationModeColorRoutine);
        validationModeColorRoutine = null;
    }
    IEnumerator ValidationModeColorPulseRoutine()
    {
        validationModeText.color = Color.black;
        Color startColor = Color.black;
        Color targetColor = Color.white;
        while (validationModeText != null)
        {
            float duration = Mathf.Max(
                0.01f,
                validationModeColorTransitionDuration
            );
            float elapsed = 0f;
            while (elapsed < duration && validationModeText != null)
            {
                elapsed += Time.deltaTime;
                float progress = Mathf.Clamp01(elapsed / duration);
                validationModeText.color = Color.Lerp(
                    startColor,
                    targetColor,
                    progress
                );
                yield return null;
            }
            if (validationModeText == null)
            {
                break;
            }
            validationModeText.color = targetColor;
            Color nextStartColor = targetColor;
            targetColor = startColor;
            startColor = nextStartColor;
            yield return null;
        }
        validationModeColorRoutine = null;
    }
    string GetValidationSettingsLabel(
        ValidationMode validationMode,
        int decimals)
    {
        string modeLabel = GetValidationModeLabel(validationMode);
        if (validationMode == ValidationMode.ExactOnly)
        {
            return modeLabel;
        }
        string decimalLabel = decimals == 1
            ? "decimal"
            : "decimales";
        return $"{modeLabel} a {decimals} {decimalLabel}";
    }
    string GetValidationModeLabel(ValidationMode validationMode)
    {
        switch (validationMode)
        {
            case ValidationMode.ExactOnly:
                return "Exacto";
            case ValidationMode.Truncated:
                return "Truncado";
            case ValidationMode.Ceil:
                return "Redondeado";
            case ValidationMode.All:
                return "Cualquiera";
            default:
                return validationMode.ToString();
        }
    }
    void UpdateChallengeFlightData()
    {
        if (gravity <= 0f)
        {
            challengeTotalFlyingTime = 0f;
            challengeTimeToMaxHeight = 0f;
            challengeMaxHeight = 0f;
            return;
        }
        float challengeVelocityY =
            challengeInitialVelocity * Mathf.Sin(
                Mathf.Abs(challengeAngle) * Mathf.Deg2Rad
            );
        challengeTimeToMaxHeight =
            Mathf.Max(0f, challengeVelocityY) / gravity;
        challengeMaxHeight =
            (challengeVelocityY * challengeVelocityY) /
            (2f * gravity);
        challengeTotalFlyingTime =
            (2f * challengeVelocityY) / gravity;
        if (challengeTotalFlyingTime < 0f)
        {
            challengeTotalFlyingTime = 0f;
        }
        if (challengeTimeToMaxHeight < 0f)
        {
            challengeTimeToMaxHeight = 0f;
        }
        if (challengeMaxHeight < 0f)
        {
            challengeMaxHeight = 0f;
        }
    }
    void UpdateTotalTime()
    {
        initialVelocity = Mathf.Max(0f, initialVelocity);
        currentAngle = Mathf.Clamp(currentAngle, 0f, 89.9f);
        float launchVelocityY =
            initialVelocity * Mathf.Sin(
                Mathf.Abs(currentAngle) * Mathf.Deg2Rad
            );
        if (gravity <= 0f)
        {
            totalFlyingTime = 0f;
            timeToMaxHeight = 0f;
            maxHeight = 0f;
            return;
        }
        timeToMaxHeight =
            Mathf.Max(0f, launchVelocityY) / gravity;
        maxHeight =
            (launchVelocityY * launchVelocityY) /
            (2f * gravity);
        totalFlyingTime =
            (2f * launchVelocityY) / gravity;
        if (totalFlyingTime < 0f)
        {
            totalFlyingTime = 0f;
        }
        if (timeToMaxHeight < 0f)
        {
            timeToMaxHeight = 0f;
        }
        if (maxHeight < 0f)
        {
            maxHeight = 0f;
        }
    }
    void UpdateAnswerInputVisibility(bool force = false)
    {
        bool showAnswerInput =
            physicsMode != CannonPhysicsMode.Tutorial &&
            !IsVelocityFlightChallenge();
        if (!force && cachedAnswerInputVisible == showAnswerInput)
        {
            return;
        }
        cachedAnswerInputVisible = showAnswerInput;
        if (!showAnswerInput)
        {
            HideAnswerKeyboard();
        }
        FadeCanvasGroup(
            answerHolderCanvasGroup,
            showAnswerInput ? 1f : 0f,
            ref answerHolderFadeRoutine
        );
        if (answerInputField != null)
        {
            answerInputField.interactable = showAnswerInput;
            answerInputField.readOnly =
                showAnswerInput &&
                Application.isMobilePlatform &&
                !Application.isEditor;
            answerInputField.shouldHideMobileInput = true;
            answerInputField.shouldHideSoftKeyboard = true;
        }
    }
    void UpdateTutorialUIVisibility(bool force = false)
    {
        bool showTutorialUI = physicsMode == CannonPhysicsMode.Tutorial;
        if (!force && cachedTutorialUIVisible == showTutorialUI)
        {
            return;
        }
        cachedTutorialUIVisible = showTutorialUI;
        FadeCanvasGroup(cannonHolderCanvasGroup, showTutorialUI ? 1f : 0f, ref cannonHolderFadeRoutine);
        FadeCanvasGroup(velocityHolderCanvasGroup, showTutorialUI ? 1f : 0f, ref velocityHolderFadeRoutine);
        SetGameObjectActive(fireButtonHolder, showTutorialUI);
    }
    void UpdateFormulaHolderVisibility(bool force = false)
    {
        bool showFormulaHolder = true;
        if (!force && cachedFormulaHolderVisible == showFormulaHolder)
        {
            return;
        }
        cachedFormulaHolderVisible = showFormulaHolder;
        FadeCanvasGroup(
            formulaHolderCanvasGroup,
            showFormulaHolder ? 1f : 0f,
            ref formulaHolderFadeRoutine
        );
    }
    void FadeCanvasGroup(
        CanvasGroup canvasGroup,
        float targetAlpha,
        ref Coroutine fadeRoutine)
    {
        if (canvasGroup == null)
        {
            return;
        }
        if (fadeRoutine != null)
        {
            StopCoroutine(fadeRoutine);
            fadeRoutine = null;
        }
        fadeRoutine =
            StartCoroutine(FadeCanvasGroupRoutine(canvasGroup, targetAlpha));
    }
    IEnumerator FadeCanvasGroupRoutine(CanvasGroup canvasGroup, float targetAlpha)
    {
        float startAlpha = canvasGroup.alpha;
        float duration = Mathf.Max(0.01f, cannonBallViewFadeDuration);
        float elapsed = 0f;
        canvasGroup.gameObject.SetActive(true);
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            canvasGroup.alpha = Mathf.Lerp(startAlpha, targetAlpha, t);
            yield return null;
        }
        canvasGroup.alpha = targetAlpha;
        bool visible = targetAlpha > 0.95f;
        canvasGroup.interactable = visible;
        canvasGroup.blocksRaycasts = visible;
        if (!visible)
        {
            canvasGroup.gameObject.SetActive(false);
        }
    }
    void SetGameObjectActive(GameObject target, bool active)
    {
        if (target == null)
        {
            return;
        }
        if (target.activeSelf != active)
        {
            target.SetActive(active);
        }
    }
    public void SetAnswerInputText(string value)
    {
        if (answerInputField == null)
        {
            return;
        }
        answerInputField.SetTextWithoutNotify(value);
        SetUserAnswerValue(value);
    }
    public void AppendAnswerInputText(string value)
    {
        if (answerInputField == null || string.IsNullOrEmpty(value))
        {
            return;
        }
        SetAnswerInputText(answerInputField.text + value);
    }
    public void BackspaceAnswerInputText()
    {
        if (answerInputField == null)
        {
            return;
        }
        string currentText = answerInputField.text ?? string.Empty;
        if (currentText.Length == 0)
        {
            return;
        }
        SetAnswerInputText(
            currentText.Substring(0, currentText.Length - 1)
        );
    }
    public void ClearAnswerInputText()
    {
        SetAnswerInputText(string.Empty);
    }
    public void ShowAnswerKeyboard()
    {
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            return;
        }
        if (answerKeyboard == null)
        {
            if (!CanOpenAnswerKeyboard())
            {
                return;
            }

            ClearAnswerInputText();

            if (answerKeyboardHolder != null)
            {
                SetGameObjectActive(answerKeyboardHolder, true);
            }
            return;
        }
        answerKeyboard.ShowKeyboard();
    }
    public void HideAnswerKeyboard()
    {
        if (answerKeyboard != null)
        {
            answerKeyboard.HideKeyboard();
            return;
        }
        if (answerKeyboardHolder != null)
        {
            SetGameObjectActive(answerKeyboardHolder, false);
        }
    }
    void UpdateResolvedLaunchValues()
    {
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveInitialVelocity:
                resolvedLaunchAngle = challengeAngle;
                resolvedLaunchVelocity = userAnswerValue;
                resolvedLaunchRange = CalculateRangeFrom(
                    resolvedLaunchVelocity,
                    resolvedLaunchAngle
                );
                break;
            case CannonPhysicsMode.SolveRange:
                resolvedLaunchVelocity = GetSolveAngleChallengeVelocity();
                resolvedLaunchAngle = challengeAngle;
                resolvedLaunchRange = CalculateRangeFrom(
                    resolvedLaunchVelocity,
                    resolvedLaunchAngle
                );
                break;
            case CannonPhysicsMode.SolveAngle:
                resolvedLaunchVelocity = GetSolveAngleChallengeVelocity();
                resolvedLaunchAngle = userAnswerValue;
                resolvedLaunchRange = CalculateRangeFrom(
                    resolvedLaunchVelocity,
                    resolvedLaunchAngle
                );
                break;
            case CannonPhysicsMode.SolveTotalFlyingTime:
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
            case CannonPhysicsMode.SolveMaxHeight:
            case CannonPhysicsMode.SolveVelocityY:
            case CannonPhysicsMode.SolveTotalVelocity:
                resolvedLaunchVelocity = GetSolveAngleChallengeVelocity();
                resolvedLaunchAngle = challengeAngle;
                resolvedLaunchRange = CalculateRangeFrom(
                    resolvedLaunchVelocity,
                    resolvedLaunchAngle
                );
                break;
            case CannonPhysicsMode.Tutorial:
            default:
                resolvedLaunchRange = CalculateRangeFrom(
                    initialVelocity,
                    currentAngle
                );
                resolvedLaunchAngle = currentAngle;
                resolvedLaunchVelocity = initialVelocity;
                break;
        }
        UpdateTotalTime();
    }
    void ApplyResolvedLaunchToCannon()
    {
        UpdateResolvedLaunchValues();
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            currentAngle =
                cannonAimUI != null
                    ? Mathf.Abs(cannonAimUI.GetCurrentAngle())
                    : currentAngle;
            currentRange =
                CalculateRangeFrom(
                    initialVelocity,
                    currentAngle
                );
            UpdateTotalTime();
            return;
        }
        if (cannonAimUI != null)
        {
            cannonAimUI.SetCurrentAngle(-resolvedLaunchAngle);
        }
        currentAngle = resolvedLaunchAngle;
        currentRange = resolvedLaunchRange;
        initialVelocity = resolvedLaunchVelocity;
        UpdateTotalTime();
    }
    public string GetModePrompt()
    {
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveInitialVelocity:
                return "Ingresa la velocidad inicial";
            case CannonPhysicsMode.SolveRange:
                return "Ingresa el rango";
            case CannonPhysicsMode.SolveAngle:
                return "Ingresa el angulo principal";
            case CannonPhysicsMode.SolveTotalFlyingTime:
                return "Ingresa el tiempo total de vuelo";
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
                return "Ingresa el tiempo para llegar a la altura maxima";
            case CannonPhysicsMode.SolveMaxHeight:
                return "Ingresa la altura maxima";
            case CannonPhysicsMode.SolveVelocityY:
                return "\u00bfCu\u00e1l es la velocidad de Y en este momento del recorrido de la bala de ca\u00f1\u00f3n?";
            case CannonPhysicsMode.SolveTotalVelocity:
                return "\u00bfCu\u00e1l es la velocidad total en este momento de la bala de ca\u00f1\u00f3n?";
            case CannonPhysicsMode.Tutorial:
            default:
                return "Tutorial";
        }
    }
    void GenerateRandomSolveRangeChallenge()
    {
        challengeAngle =
            UnityEngine.Random.Range(10f, 80f);
        challengeInitialVelocity =
            GetSolveAngleChallengeVelocity();
        challengeRange =
            CalculateRangeFrom(
                challengeInitialVelocity,
                challengeAngle
            );
        UpdateChallengeDataUI();
    }
    public void PrepareChallengeFromEnemy(
        Vector3 playerPosition,
        Vector3 targetCenter)
    {
        challengePlayerPosition =
            playerPosition;
        challengeTargetCenter =
            targetCenter;
        Vector3 cannonOrigin =
            cannonMuzzle != null
                ? cannonMuzzle.position
                : playerPosition;
        challengeTargetDistance =
            GetHorizontalDistance(
                cannonOrigin,
                targetCenter
            );
        challengeRange =
            challengeTargetDistance;
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveInitialVelocity:
                challengeAngle =
                    challengeAngleSeed;
                if (!TryCalculateInitialVelocity(
                    challengeRange,
                    challengeAngle,
                    out challengeInitialVelocity
                ))
                {
                    challengeInitialVelocity = 0f;
                }
                break;
            case CannonPhysicsMode.SolveRange:
                challengeInitialVelocity = GetSolveAngleChallengeVelocity();
                GenerateRandomSolveRangeChallenge();
                break;
            case CannonPhysicsMode.SolveAngle:
            case CannonPhysicsMode.SolveTotalFlyingTime:
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
            case CannonPhysicsMode.SolveMaxHeight:
            case CannonPhysicsMode.SolveVelocityY:
            case CannonPhysicsMode.SolveTotalVelocity:
                challengeInitialVelocity = GetSolveAngleChallengeVelocity();
                if (!TryCalculatePrincipalAngle(
                    challengeRange,
                    challengeInitialVelocity,
                    out challengeAngle
                ))
                {
                    challengeAngle = 0f;
                }
                break;
            case CannonPhysicsMode.Tutorial:
            default:
                challengeAngle = currentAngle;
                challengeInitialVelocity = initialVelocity;
                break;
        }
        SyncModeValues();
        UpdateChallengeDataUI();
        UpdateAnswerPrompt();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
        UpdateResolvedLaunchValues();
    }
    public float GetHorizontalDistance(
        Vector3 a,
        Vector3 b)
    {
        a.y = 0f;
        b.y = 0f;
        return Vector3.Distance(a, b);
    }
    void SyncModeValues()
    {
        if (cannonAimUI != null)
        {
            cannonAimUI.inputBlocked =
                physicsMode == CannonPhysicsMode.SolveInitialVelocity ||
                physicsMode == CannonPhysicsMode.SolveRange ||
                physicsMode == CannonPhysicsMode.SolveAngle ||
                physicsMode == CannonPhysicsMode.SolveTotalFlyingTime ||
                physicsMode == CannonPhysicsMode.SolveTimeToMaxHeigth ||
                physicsMode == CannonPhysicsMode.SolveMaxHeight;
        }
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            return;
        }
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveInitialVelocity:
                currentAngle = challengeAngle;
                currentRange = challengeRange;
                initialVelocity = userAnswerValue;
                break;
            case CannonPhysicsMode.SolveRange:
                challengeInitialVelocity = GetSolveAngleChallengeVelocity();
                currentAngle = challengeAngle;
                initialVelocity = challengeInitialVelocity;
                challengeRange = CalculateRangeFrom(
                    challengeInitialVelocity,
                    challengeAngle
                );
                currentRange = challengeRange;
                break;
            case CannonPhysicsMode.SolveAngle:
                challengeInitialVelocity = GetSolveAngleChallengeVelocity();
                currentAngle = userAnswerValue;
                initialVelocity = challengeInitialVelocity;
                currentRange = challengeRange;
                break;
            case CannonPhysicsMode.SolveTotalFlyingTime:
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
            case CannonPhysicsMode.SolveMaxHeight:
            case CannonPhysicsMode.SolveVelocityY:
            case CannonPhysicsMode.SolveTotalVelocity:
                challengeInitialVelocity = GetSolveAngleChallengeVelocity();
                currentAngle = challengeAngle;
                initialVelocity = challengeInitialVelocity;
                currentRange = challengeRange;
                break;
        }
        if (physicsMode != CannonPhysicsMode.Tutorial && cannonAimUI != null)
        {
            cannonAimUI.SetCurrentAngle(-currentAngle);
        }
        if (velocityValue != null)
        {
            velocityValue.text = initialVelocity.ToString("f2") + (" m/s");
        }
        if (angleText != null)
        {
            angleText.text = currentAngle.ToString("F1") + (char)176;
        }
        if (angleTextTransform != null)
        {
            angleTextTransform.rotation = Quaternion.identity;
        }
    }
    // ====================================
    // CREATE DOT POOL
    // ====================================
    void CreateTrajectoryPool()
    {
        // ====================================
        // EVITAR DUPLICADOS
        // ====================================
        if (trajectoryDots.Count > 0)
            return;
        // ====================================
        // CREAR DOTS
        // ====================================
        for (int i = 0; i < maxDots; i++)
        {
            GameObject dot =
                Instantiate(
                    trajectoryDotPrefab,
                    transform
                );
            dot.SetActive(false);
            // ====================================
            // GUARDAR EN LISTA
            // ====================================
            trajectoryDots.Add(dot);
            // ====================================
            // ASIGNAR MANAGER
            // ====================================
            TrajectoryDot trajectoryDot =
                dot.GetComponent<TrajectoryDot>();
            if (trajectoryDot != null)
            {
                trajectoryDot.manager = this;
            }
        }
    }
    void ExpandDotPool(int amount)
    {
        for (int i = 0; i < amount; i++)
        {
            GameObject dot =
                Instantiate(
                    trajectoryDotPrefab,
                    transform
                );
            dot.SetActive(false);
            trajectoryDots.Add(dot);
            TrajectoryDot trajectoryDot =
                dot.GetComponent<TrajectoryDot>();
            if (trajectoryDot != null)
            {
                trajectoryDot.manager = this;
            }
        }
    }
    void InitializeVelocitySlider()
    {
        if (velocitySlider == null)
            return;
        // ====================================
        // CONFIGURAR RANGO
        // ====================================
        velocitySlider.minValue =
            minInitialVelocity;
        velocitySlider.maxValue =
            maxInitialVelocity;
        // ====================================
        // VALOR ACTUAL
        // ====================================
        velocitySlider.value =
            initialVelocity;
        // ====================================
        // LISTENER
        // ====================================
        velocitySlider.onValueChanged
            .AddListener(UpdateVelocityFromSlider);
        if (velocityValue != null)
        {
            velocityValue.text = initialVelocity.ToString("f2") + (" m/s");
        }
        UpdateTotalTime();
    }
    void UpdateVelocityFromSlider(float value)
    {
        initialVelocity =
            Mathf.Clamp(
                value,
                minInitialVelocity,
                maxInitialVelocity
            );
        if (velocityValue != null)
        {
            velocityValue.text = initialVelocity.ToString("f2") + (" m/s");
        }
        UpdateResolvedLaunchValues();
        if (formulaSustition != null)
        {
            formulaSustition.UpdateFormulaValues();
        }
    }
    public void RefreshVelocitySlider()
    {
        if (velocitySlider == null)
            return;
        velocitySlider.minValue =
            minInitialVelocity;
        velocitySlider.maxValue =
            maxInitialVelocity;
        velocitySlider.value =
            initialVelocity;
    }
    // ====================================
    // UPDATE TRAJECTORY
    // ====================================
    void UpdateTrajectory(bool encounterActive)
    {
        // ====================================
        // ENCOUNTER STATE
        // ====================================
        bool visible =
            showTrajectory &&
            encounterActive;
        if (cachedTrajectoryVisible != visible)
        {
            cachedTrajectoryVisible = visible;
            cachedTrajectoryStateInitialized = false;
            if (!visible)
            {
                for (int i = 0; i < trajectoryDots.Count; i++)
                {
                    if (trajectoryDots[i] != null)
                    {
                        trajectoryDots[i].SetActive(false);
                    }
                }
            }
        }
        // ====================================
        // HIDE ALL
        // ====================================
        if (!visible)
        {
            return;
        }
        Vector3 currentPosition = cannonMuzzle.position;
        Vector3 currentForward =
            GetLaunchHorizontalDirectionTowardsSelectedObjective();
        bool trajectoryStateChanged =
            !cachedTrajectoryStateInitialized
            ||
            cachedTrajectoryPhysicsMode != physicsMode
            ||
            !Mathf.Approximately(
                cachedTrajectoryInitialVelocity,
                initialVelocity
            )
            ||
            !Mathf.Approximately(
                cachedTrajectoryGravity,
                gravity
            )
            ||
            (cachedTrajectoryMuzzlePosition - currentPosition)
                .sqrMagnitude > 0.000001f
            ||
            (cachedTrajectoryMuzzleForward - currentForward)
                .sqrMagnitude > 0.000001f;
        if (!trajectoryStateChanged)
        {
            return;
        }
        cachedTrajectoryStateInitialized = true;
        cachedTrajectoryPhysicsMode = physicsMode;
        cachedTrajectoryMuzzlePosition = currentPosition;
        cachedTrajectoryMuzzleForward = currentForward;
        cachedTrajectoryInitialVelocity = initialVelocity;
        cachedTrajectoryGravity = gravity;
        // ====================================
        // INITIAL DATA
        // ====================================
        float launchVelocity =
            Mathf.Max(0f, resolvedLaunchVelocity);
        float launchAngleRadians =
            Mathf.Abs(resolvedLaunchAngle) * Mathf.Deg2Rad;
        float launchHorizontalSpeed =
            launchVelocity * Mathf.Cos(launchAngleRadians);
        float launchVerticalSpeed =
            launchVelocity * Mathf.Sin(launchAngleRadians);
        Vector3 currentVelocity =
            currentForward * launchHorizontalSpeed +
            Vector3.up * launchVerticalSpeed;
        int dotIndex = 0;
        float accumulatedDistance = 0f;
        Vector3 lastDotPosition =
            currentPosition;
        // ====================================
        // SIMULATION
        // ====================================
        while (true)
        {
            Vector3 previousPosition =
                currentPosition;
            // ====================================
            // APPLY GRAVITY
            // ====================================
            currentVelocity +=
                Vector3.down *
                gravity *
                trajectoryTimeStep;
            // ====================================
            // MOVE
            // ====================================
            currentPosition +=
                currentVelocity *
                trajectoryTimeStep;
            // ====================================
            // DISTANCE
            // ====================================
            accumulatedDistance +=
                Vector3.Distance(
                    previousPosition,
                    currentPosition
                );
            // ====================================
            // PLACE DOT
            // ====================================
            if (accumulatedDistance >= dotSpacing)
            {
                accumulatedDistance = 0f;
                // ====================================
                // EXPAND POOL
                // ====================================
                if (dotIndex >= trajectoryDots.Count)
                {
                    ExpandDotPool(20);
                }
                GameObject dot =
                    trajectoryDots[dotIndex];
                if (dot == null)
                {
                    continue;
                }
                dot.SetActive(true);
                dot.transform.position =
                    currentPosition;
                lastDotPosition =
                    currentPosition;
                dotIndex++;
            }
            // ====================================
            // HIT GROUND
            // ====================================
            if (
                Physics.Linecast(
                    previousPosition,
                    currentPosition,
                    groundLayer
                )
            )
            {
                break;
            }
            // ====================================
            // SAFETY
            // ====================================
            if (dotIndex > 1000)
            {
                break;
            }
        }
        // ====================================
        // HIDE UNUSED
        // ====================================
        for (
            int i = dotIndex;
            i < trajectoryDots.Count;
            i++
        )
        {
            if (trajectoryDots[i] != null)
            {
                trajectoryDots[i].SetActive(false);
            }
        }
    }
    // ====================================
    // FIRE
    // ====================================
    public bool Fire()
    {
        return Fire(true);
    }
    bool Fire(bool validateAnswer)
    {
        if (cannonBallPrefab == null)
            return false;
        if (HasActiveCannonBall())
            return false;
        HideAnswerKeyboard();
        ApplyResolvedLaunchToCannon();
        // ====================================
        // CREATE BALL
        // ====================================
        GameObject ball =
            Instantiate(
                cannonBallPrefab,
                cannonMuzzle.position,
                Quaternion.identity
            );
        // ====================================
        // GET SCRIPT
        // ====================================
        CannonBall cannonBall =
            ball.GetComponent<CannonBall>();
        if (cannonBall == null)
            return false;
        bool challengeAnswerCorrect = validateAnswer &&
            physicsMode != CannonPhysicsMode.Tutorial &&
            ValidateUserAnswer();
        StudentPerformanceCalculationType performanceCalculationType;
        if (validateAnswer && !IsVelocityFlightChallenge() && TryGetPerformanceCalculationType(out performanceCalculationType))
        {
            if (performanceTracker != null)
            {
                performanceTracker.RecordAnswer(performanceCalculationType, challengeAnswerCorrect);
            }
            else
            {
                Debug.LogWarning($"[FireCanonManager] StudentPerformanceTracker is not assigned. Performance was not recorded for {performanceCalculationType}.");
            }
        }
        cannonBall.SetFireCanonManager(this);
        cannonBall.SetLaunchDebugMath(
            resolvedLaunchVelocity,
            resolvedLaunchAngle
        );
        RegisterActiveCannonBall(cannonBall);
        timer = 0f;
        isFlightTimerRunning = true;
        // ====================================
        // FORWARD DIRECTION
        // ====================================
        Vector3 forward =
            GetLaunchHorizontalDirectionTowardsSelectedObjective();
        // ====================================
        // INITIAL VELOCITY
        // ====================================
        Vector3 velocity =
            forward *
            resolvedLaunchVelocity;
        Vector3 challengeImpactPoint =
            cannonMuzzle.position + (forward * resolvedLaunchRange);
        // ====================================
        // INITIALIZE BALL
        // ====================================
        cannonBall.Initialize(
            velocity,
            gravity
        );
        cannonBall.SetChallengeShotOutcome(
            challengeAnswerCorrect,
            challengeImpactPoint,
            totalFlyingTime
        );
        return true;
    }
    void ScheduleAutomaticVelocityShot()
    {
        if (automaticVelocityShotPending || automaticVelocityShotFired || HasActiveCannonBall() || automaticVelocityShotRoutine != null)
            return;
        automaticVelocityShotPending = true;
        automaticVelocityShotRoutine = StartCoroutine(AutomaticVelocityShotRoutine());
    }

    IEnumerator AutomaticVelocityShotRoutine()
    {
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        GameObject objective = startGamePlay != null ? startGamePlay.currentObjective : null;
        while (startGamePlay != null && startGamePlay.encounterActive && startGamePlay.currentObjective == objective && startGamePlay.IsBattleTransitionInProgress())
            yield return null;
        automaticVelocityShotPending = false;
        automaticVelocityShotRoutine = null;
        if (startGamePlay == null || !startGamePlay.encounterActive || startGamePlay.currentObjective != objective || HasActiveCannonBall())
            yield break;
        if (IsVelocityFlightChallenge())
        {
            ClearAnswerInputText();
            velocityAnswerValidated = false;
            velocityAnswerCorrect = false;
        }

        if (Fire(false))
        {
            automaticVelocityShotFired = true;
            automaticVelocityShotTimeout = Mathf.Max(totalFlyingTime, 0f) + 2f;
            automaticVelocityShotObjective = objective;
            activeCannonBall.ConfigureAutomaticPause(Mathf.Max(totalFlyingTime, Time.fixedDeltaTime * 5f) * UnityEngine.Random.Range(0.3f, 0.7f));
            if (cannonballFiredFx != null) Instantiate(cannonballFiredFx);
            if (cannonFireFx != null && cannonMuzzle != null) Instantiate(cannonFireFx, cannonMuzzle.position, Quaternion.identity);
        }
    }
    public void BeginVelocityImpactExitDelay()
    {
        if (!IsVelocityFlightChallenge() || automaticVelocityImpactDelayPending)
            return;
        automaticVelocityImpactDelayPending = true;
        if (automaticVelocityImpactDelayRoutine != null)
            StopCoroutine(automaticVelocityImpactDelayRoutine);
        automaticVelocityImpactDelayRoutine = StartCoroutine(VelocityImpactExitDelayRoutine());
    }

    IEnumerator VelocityImpactExitDelayRoutine()
    {
        GameObject objective = automaticVelocityShotObjective;
        yield return new WaitForSecondsRealtime(2f);
        automaticVelocityImpactDelayRoutine = null;
        automaticVelocityImpactDelayPending = false;
        automaticVelocityShotFired = false;
        automaticVelocityShotTimeout = 0f;
        automaticVelocityShotObjective = null;
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        if (startGamePlay != null &&
            startGamePlay.encounterActive &&
            startGamePlay.currentObjective == objective)
        {
            startGamePlay.ClearEncounter();
        }
    }
    void FinalizeAutomaticVelocityShot()
    {
        CannonBall cannonBall = activeCannonBall;
        GameObject objective = automaticVelocityShotObjective;
        automaticVelocityShotFired = false;
        automaticVelocityShotTimeout = 0f;
        automaticVelocityShotObjective = null;
        if (IsVelocityFlightChallenge())
        {
            ClearAnswerInputText();
            velocityAnswerValidated = false;
            velocityAnswerCorrect = false;
        }
        if (cannonBall != null)
        {
            ClearActiveCannonBall(cannonBall);
            Destroy(cannonBall.gameObject);
        }
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        if (startGamePlay != null &&
            startGamePlay.encounterActive &&
            startGamePlay.currentObjective == objective)
        {
            startGamePlay.ClearEncounter();
        }
    }
    public bool IsVelocityFlightQuestionMode => IsVelocityFlightChallenge();
    public bool HasVelocityQuestionValidation => velocityAnswerValidated;
    public bool VelocityQuestionAnswerCorrect => velocityAnswerValidated && velocityAnswerCorrect;

    void LogVelocityQuestionReady()
    {
        if (velocityQuestionReadyLogged || !IsVelocityFlightChallenge() || !HasVelocityFlightSnapshot || GameSettings.Instance == null)
            return;
        if (!TryGetVelocityQuestionExpectedAnswer(out float expected))
            return;
        GameSettings settings = GameSettings.Instance;
        velocityQuestionReadyLogged = true;
        Debug.Log($"[VelocityQuestion] QUESTION_READY Scene={physicsMode} ValidationMode={settings.validationMode} Decimals={settings.decimals} CorrectAnswerFull={expected.ToString("G9", System.Globalization.CultureInfo.InvariantCulture)} Operands={DescribeVelocityOperands()} ExpectedAnswer={DescribeVelocityExpectedAnswers(expected, settings)} UserAnswer=PENDING");
    }

    string DescribeVelocityOperands()
    {
        if (!TryGetVelocityFlightSnapshot(out CannonBall.VelocityFlightSnapshot snapshot)) return "Unavailable";
        string F2(float value) => value.ToString("F2", System.Globalization.CultureInfo.InvariantCulture);
        string F1(float value) => value.ToString("F1", System.Globalization.CultureInfo.InvariantCulture);
        if (physicsMode == CannonPhysicsMode.SolveVelocityY)
            return $"V0={F2(snapshot.InitialVelocity)}; Angle={F1(snapshot.LaunchAngle)}; Gravity={F2(snapshot.Gravity)}; Time={F2(snapshot.ElapsedTime)}";
        return $"Vx={F2(snapshot.HorizontalVelocity)}; Vy={F2(snapshot.VerticalVelocity)}";
    }
    string DescribeVelocityExpectedAnswers(float expected, GameSettings settings)
    {
        decimal correct = (decimal)expected;
        decimal multiplier = (decimal)Math.Pow(10, settings.decimals);
        decimal truncated = Math.Truncate(correct * multiplier) / multiplier;
        decimal ceil = correct >= 0
            ? Math.Ceiling(correct * multiplier) / multiplier
            : Math.Floor(correct * multiplier) / multiplier;
        string Format(decimal value) => value.ToString(System.Globalization.CultureInfo.InvariantCulture);
        switch (settings.validationMode)
        {
            case ValidationMode.ExactOnly: return Format(correct);
            case ValidationMode.Truncated: return Format(truncated);
            case ValidationMode.Ceil: return Format(ceil);
            case ValidationMode.All: return $"Exact={Format(correct)}; Truncated={Format(truncated)}; Ceil={Format(ceil)}";
            default: return Format(correct);
        }
    }
    public bool TryValidateVelocityQuestionAnswer()
    {
        if (!IsVelocityFlightChallenge() || velocityAnswerValidated || !HasVelocityFlightSnapshot || GameSettings.Instance == null || !GameSettings.Instance.cinematicPause || answerInputField == null) return false;
        string raw = answerInputField.text;
        if (string.IsNullOrWhiteSpace(raw) || !decimal.TryParse(raw.Replace(",", "."), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out decimal value)) return false;
        if (!TryGetVelocityQuestionExpectedAnswer(out float expected)) return false;
        GameSettings settings = GameSettings.Instance;
        velocityAnswerCorrect = MathValidator.Validate((decimal)expected, value, settings.decimals, settings.validationMode);
        velocityAnswerValidated = true;
                StudentPerformanceCalculationType performanceType;
        if (performanceTracker != null && TryGetPerformanceCalculationType(out performanceType))
        {
            performanceTracker.RecordAnswer(performanceType, velocityAnswerCorrect);
        }
        else if (performanceTracker == null)
        {
            Debug.LogWarning($"[FireCanonManager] StudentPerformanceTracker is not assigned. Performance was not recorded for {physicsMode}.");
        }
        Debug.Log($"[VelocityQuestion] ANSWER_EVALUATED Scene={physicsMode} ValidationMode={settings.validationMode} Decimals={settings.decimals} CorrectAnswerFull={expected.ToString("G9", System.Globalization.CultureInfo.InvariantCulture)} Operands={DescribeVelocityOperands()} ExpectedAnswer={DescribeVelocityExpectedAnswers(expected, settings)} UserAnswer={value.ToString(System.Globalization.CultureInfo.InvariantCulture)} ValidationResult={(velocityAnswerCorrect ? "CORRECT" : "INCORRECT")}");
        CannonBall pausedBall = velocityFlightSnapshotBall;
        if (pausedBall != null)
            {
            pausedBall.SetChallengeDamageAllowed(velocityAnswerCorrect);
            pausedBall.ResumeAutomaticCannonBallView();
        }
        return true;
    }

    bool TryGetVelocityQuestionExpectedAnswer(out float expected)
    {
        expected = 0f;
        if (!TryGetVelocityFlightSnapshot(out CannonBall.VelocityFlightSnapshot snapshot)) return false;
        float Visible(float value, string format)
        {
            return float.Parse(value.ToString(format, System.Globalization.CultureInfo.InvariantCulture), System.Globalization.CultureInfo.InvariantCulture);
        }
        if (physicsMode == CannonPhysicsMode.SolveVelocityY)
        {
            float initialVelocity = Visible(snapshot.InitialVelocity, "F2");
            float angle = Visible(snapshot.LaunchAngle, "F1");
            float gravity = Visible(snapshot.Gravity, "F2");
            float elapsedTime = Visible(snapshot.ElapsedTime, "F2");
            expected = initialVelocity * Mathf.Sin(Mathf.Abs(angle) * Mathf.Deg2Rad) - gravity * elapsedTime;
        }
        else if (physicsMode == CannonPhysicsMode.SolveTotalVelocity)
        {
            float horizontalVelocity = Visible(snapshot.HorizontalVelocity, "F2");
            float verticalVelocity = Visible(snapshot.VerticalVelocity, "F2");
            expected = Mathf.Sqrt(horizontalVelocity * horizontalVelocity + verticalVelocity * verticalVelocity);
        }
        else return false;
        return true;
    }

    bool IsVelocityFlightChallenge()
    {
        return physicsMode == CannonPhysicsMode.SolveVelocityY ||
            physicsMode == CannonPhysicsMode.SolveTotalVelocity;
    }
    private bool TryGetPerformanceCalculationType(out StudentPerformanceCalculationType type)
    {
        switch (physicsMode)
        {
            case CannonPhysicsMode.SolveRange:
                type = StudentPerformanceCalculationType.Range;
                return true;
            case CannonPhysicsMode.SolveAngle:
                type = StudentPerformanceCalculationType.Angle;
                return true;
            case CannonPhysicsMode.SolveInitialVelocity:
                type = StudentPerformanceCalculationType.Velocity;
                return true;
            case CannonPhysicsMode.SolveTotalFlyingTime:
                type = StudentPerformanceCalculationType.TotalFlyingTime;
                return true;
            case CannonPhysicsMode.SolveTimeToMaxHeigth:
                type = StudentPerformanceCalculationType.TimeToMaxHeight;
                return true;
            case CannonPhysicsMode.SolveMaxHeight:
                type = StudentPerformanceCalculationType.MaxHeight;
                return true;
                        case CannonPhysicsMode.SolveVelocityY:
                type = StudentPerformanceCalculationType.VelocityY;
                return true;
            case CannonPhysicsMode.SolveTotalVelocity:
                type = StudentPerformanceCalculationType.TotalVelocity;
                return true;
case CannonPhysicsMode.Tutorial:
            default:
                type = StudentPerformanceCalculationType.Range;
                return false;
        }
    }
    Vector3 GetLaunchHorizontalDirectionTowardsSelectedObjective()
    {
        Vector3 fallbackDirection =
            cannonMuzzle != null
                ? cannonMuzzle.forward
                : Vector3.forward;
        fallbackDirection.y = 0f;
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        if (
            startGamePlay == null ||
            startGamePlay.currentObjective == null ||
            cannonMuzzle == null
        )
        {
            return fallbackDirection.sqrMagnitude > 0.0001f
                ? fallbackDirection.normalized
                : Vector3.forward;
        }
        Vector3 targetPosition =
            startGamePlay.currentObjective.transform.position;
        Vector3 muzzlePosition =
            cannonMuzzle.position;
        targetPosition.y = 0f;
        muzzlePosition.y = 0f;
        Vector3 directionFromMuzzleToObjective =
            targetPosition - muzzlePosition;
        directionFromMuzzleToObjective.y = 0f;
        if (directionFromMuzzleToObjective.sqrMagnitude <= 0.0001f)
        {
            return fallbackDirection.sqrMagnitude > 0.0001f
                ? fallbackDirection.normalized
                : Vector3.forward;
        }
        return directionFromMuzzleToObjective.normalized;
    }
    public bool HasActiveCannonBall()
    {
        return activeCannonBall != null;
    }
    public bool HasVelocityFlightSnapshot => hasVelocityFlightSnapshot && velocityFlightSnapshotBall != null && velocityFlightSnapshotBall == activeCannonBall;

    public bool TryGetVelocityFlightSnapshot(out CannonBall.VelocityFlightSnapshot snapshot) {
        if (HasVelocityFlightSnapshot) { snapshot = velocityFlightSnapshot; return true; }
        snapshot = default; return false;
    }

    public void CaptureVelocityFlightSnapshot(CannonBall cannonBall, CannonBall.VelocityFlightSnapshot snapshot) {
        if (!IsVelocityFlightChallenge() || cannonBall == null || cannonBall != activeCannonBall || hasVelocityFlightSnapshot) return;
        velocityFlightSnapshot = snapshot; velocityFlightSnapshotBall = cannonBall; hasVelocityFlightSnapshot = true;
        SetVelocityFlightIndicatorsVisible(false);
        Debug.Log($"[FireCanonManager] Velocity snapshot captured mode={physicsMode} t={snapshot.ElapsedTime:F4} V0={snapshot.InitialVelocity:F4} angle={snapshot.LaunchAngle:F4} g={snapshot.Gravity:F4} Vx={snapshot.HorizontalVelocity:F4} Vy={snapshot.VerticalVelocity:F4} V={snapshot.TotalVelocity:F4}");
    }

    public void ClearVelocityFlightSnapshot() {
        hasVelocityFlightSnapshot = false; velocityFlightSnapshotBall = null; velocityFlightSnapshot = default;
        velocityAnswerValidated = false;
        velocityAnswerCorrect = false;
        velocityQuestionReadyLogged = false;
    }

    public void RegisterActiveCannonBall(CannonBall cannonBall)
    {
        activeCannonBall = cannonBall;
        UpdateFireButtonInteractable();
    }
    public void ClearActiveCannonBall(CannonBall cannonBall)
    {
        if (activeCannonBall == cannonBall)
        {
            activeCannonBall = null;
            if (velocityFlightSnapshotBall == cannonBall)
                ClearVelocityFlightSnapshot();
            StopFlightTimer();
            UpdateFireButtonInteractable();
        }
    }
    public void StopFlightTimer()
    {
        isFlightTimerRunning = false;
    }
    public bool TryApplyChallengeDamage(GameObject target)
    {
        return TryApplyChallengeDamage(target, false);
    }
    public bool TryApplyChallengeDamage(
        GameObject target,
        bool alreadyValidated)
    {
        if (physicsMode == CannonPhysicsMode.Tutorial)
        {
            return false;
        }
        if (IsVelocityFlightChallenge())
        {
            if (!velocityAnswerValidated || !velocityAnswerCorrect)
            {
                return false;
            }
            if (automaticVelocityShotObjective != null &&
                (StartGamePlay.Instance == null || StartGamePlay.Instance.currentObjective != automaticVelocityShotObjective))
            {
                return false;
            }
        }
        if (!alreadyValidated && !ValidateUserAnswer())
        {
            return false;
        }
        GameObject damageTarget =
            target != null
                ? target
                : (StartGamePlay.Instance != null
                    ? StartGamePlay.Instance.currentObjective
                    : null);
        if (damageTarget == null)
        {
            return false;
        }
        EnemyStats enemyStats =
            damageTarget.GetComponent<EnemyStats>() ??
            damageTarget.GetComponentInChildren<EnemyStats>() ??
            damageTarget.GetComponentInParent<EnemyStats>();
        if (enemyStats != null)
        {
            enemyStats.OnCannonBallHit();
            return true;
        }
        damageTarget.SendMessage(
            "OnCannonBallHit",
            SendMessageOptions.DontRequireReceiver
        );
        return true;
    }
    void UpdateFireButtonInteractable()
    {
        if (fireButton != null)
        {
            fireButton.interactable = !HasActiveCannonBall();
        }
    }
    Transform GetPlayerTransform()
    {
        StartGamePlay startGamePlay = StartGamePlay.Instance;
        if (startGamePlay != null && startGamePlay.player != null)
        {
            return startGamePlay.player.transform;
        }
        PlayerMovement playerMovement =
            FindFirstObjectByType<PlayerMovement>();
        return playerMovement != null
            ? playerMovement.transform
            : null;
    }
    PlayerMovement GetPlayerMovement()
    {
        Transform playerTransform = GetPlayerTransform();
        return playerTransform != null
            ? playerTransform.GetComponent<PlayerMovement>()
            : null;
    }
    Rigidbody GetPlayerRigidbody()
    {
        Transform playerTransform = GetPlayerTransform();
        return playerTransform != null
            ? playerTransform.GetComponent<Rigidbody>()
            : null;
    }
    float GetHorizontalDistanceToSelectedTarget()
    {
        if (cannonMuzzle == null)
        {
            return 0f;
        }
        Vector3 targetCenter = challengeTargetCenter;
        Vector3 muzzlePosition = cannonMuzzle.position;
        targetCenter.y = 0f;
        muzzlePosition.y = 0f;
        return Vector3.Distance(muzzlePosition, targetCenter);
    }
    Vector3 GetSolveRangeTargetPosition(float targetRange)
    {
        Transform playerTransform = GetPlayerTransform();
        if (playerTransform == null || cannonMuzzle == null)
        {
            return Vector3.zero;
        }
        Vector3 targetPosition = challengeTargetCenter;
        Vector3 cannonOrigin = cannonMuzzle.position;
        targetPosition.y = 0f;
        cannonOrigin.y = 0f;
        Vector3 directionFromCannonToTarget =
            targetPosition - cannonOrigin;
        directionFromCannonToTarget.y = 0f;
        if (directionFromCannonToTarget.sqrMagnitude < 0.0001f)
        {
            directionFromCannonToTarget = playerTransform.forward;
            directionFromCannonToTarget.y = 0f;
        }
        if (directionFromCannonToTarget.sqrMagnitude < 0.0001f)
        {
            directionFromCannonToTarget = Vector3.forward;
        }
        directionFromCannonToTarget.Normalize();
        float currentHorizontalDistance =
            GetHorizontalDistanceToSelectedTarget();
        float moveDistance =
            currentHorizontalDistance - Mathf.Max(0f, targetRange);
        return playerTransform.position +
               directionFromCannonToTarget * moveDistance;
    }
    IEnumerator MovePlayerToPosition(
        Transform playerTransform,
        Rigidbody playerRigidbody,
        Vector3 targetPosition,
        float duration)
    {
        if (playerTransform == null)
        {
            yield break;
        }
        const float minimumCinematicDuration = 1.15f;
        Vector3 startPosition = playerTransform.position;
        float effectiveDuration =
            Mathf.Max(duration, minimumCinematicDuration);
        if (effectiveDuration <= 0f)
        {
            if (playerRigidbody != null)
            {
                playerRigidbody.position = targetPosition;
                playerRigidbody.linearVelocity = Vector3.zero;
                playerRigidbody.angularVelocity = Vector3.zero;
            }
            else
            {
                playerTransform.position = targetPosition;
            }
            yield break;
        }
        float elapsed = 0f;
        while (elapsed < effectiveDuration)
        {
            yield return new WaitForFixedUpdate();
            elapsed += Time.fixedDeltaTime;
            float t = Mathf.Clamp01(elapsed / effectiveDuration);
            float easedT = Mathf.SmoothStep(0f, 1f, t);
            Vector3 nextPosition = Vector3.Lerp(
                startPosition,
                targetPosition,
                easedT
            );
            if (playerRigidbody != null)
            {
                playerRigidbody.MovePosition(nextPosition);
            }
            else
            {
                playerTransform.position = nextPosition;
            }
        }
        if (playerRigidbody != null)
        {
            playerRigidbody.position = targetPosition;
            playerRigidbody.linearVelocity = Vector3.zero;
            playerRigidbody.angularVelocity = Vector3.zero;
        }
        else
        {
            playerTransform.position = targetPosition;
        }
    }
    IEnumerator SnapCannonMuzzleToSolveRange(
        Transform playerTransform,
        Rigidbody playerRigidbody,
        float targetRange)
    {
        if (playerTransform == null || cannonMuzzle == null)
        {
            yield break;
        }
        const float tolerance = 0.01f;
        const int maxIterations = 8;
        for (int i = 0; i < maxIterations; i++)
        {
            float currentHorizontalDistance =
                GetHorizontalDistanceToSelectedTarget();
            float moveDistance =
                currentHorizontalDistance - Mathf.Max(0f, targetRange);
            if (Mathf.Abs(moveDistance) <= tolerance)
            {
                yield break;
            }
            Vector3 targetCenter = challengeTargetCenter;
            Vector3 cannonOrigin = cannonMuzzle.position;
            targetCenter.y = 0f;
            cannonOrigin.y = 0f;
            Vector3 directionFromCannonToTarget =
                targetCenter - cannonOrigin;
            directionFromCannonToTarget.y = 0f;
            if (directionFromCannonToTarget.sqrMagnitude < 0.0001f)
            {
                directionFromCannonToTarget = playerTransform.forward;
                directionFromCannonToTarget.y = 0f;
            }
            if (directionFromCannonToTarget.sqrMagnitude < 0.0001f)
            {
                yield break;
            }
            directionFromCannonToTarget.Normalize();
            Vector3 correctedPosition =
                playerTransform.position +
                directionFromCannonToTarget * moveDistance;
            if (playerRigidbody != null)
            {
                playerRigidbody.MovePosition(correctedPosition);
                playerRigidbody.linearVelocity = Vector3.zero;
                playerRigidbody.angularVelocity = Vector3.zero;
            }
            else
            {
                playerTransform.position = correctedPosition;
            }
            yield return new WaitForFixedUpdate();
        }
    }
    IEnumerator PrepareSolveRangeShotSequence()
    {
        isSolveRangeSequenceRunning = true;
        SyncUserAnswerFromInputField();
        HideAnswerKeyboard();
        string answerText = answerInputField != null ? answerInputField.text : string.Empty;
        float targetRange = answerInputField != null
            ? Mathf.Max(0f, ParseAnswerValue(answerText))
            : Mathf.Max(0f, userAnswerValue);
        float initialHorizontalDistance = GetHorizontalDistanceToSelectedTarget();
        float moveDelta = initialHorizontalDistance - targetRange;
        Debug.Log(
            $"[SolveRange] input text: '{answerText}' | inspector answer: {userAnswerValue:F2} | initial horizontal distance: {initialHorizontalDistance:F2} | target range: {targetRange:F2} | move delta: {moveDelta:F2}"
        );
        Transform playerTransform = GetPlayerTransform();
        Rigidbody playerRigidbody = GetPlayerRigidbody();
        PlayerMovement playerMovement = GetPlayerMovement();
        if (playerMovement != null)
        {
            playerMovement.StopMovementImmediately();
        }
        if (playerTransform != null)
        {
            Vector3 targetPosition =
                GetSolveRangeTargetPosition(targetRange);
            yield return MovePlayerToPosition(
                playerTransform,
                playerRigidbody,
                targetPosition,
                solveRangeMoveDuration
            );
        }
        float finalHorizontalDistance = GetHorizontalDistanceToSelectedTarget();
        Debug.Log(
            $"[SolveRange] final horizontal distance: {finalHorizontalDistance:F2} | expected range: {targetRange:F2}"
        );
        if (solveRangeFireDelay > 0f)
        {
            yield return new WaitForSeconds(solveRangeFireDelay);
        }
        if (Fire())
        {
            Instantiate(cannonballFiredFx);
            Instantiate(cannonFireFx, cannonMuzzle.position, Quaternion.identity);
        }
        isSolveRangeSequenceRunning = false;
    }
}

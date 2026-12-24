using System;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
using TMPro;

internal class PopupManager : MonoBehaviour
{
    [Header("Popup Backdrop Overlay")]
    [SerializeField] private GameObject popupParent;

    [Header("1. Disconnection Popup")]
    [SerializeField] private GameObject disconnectionPopup;
   
    [SerializeField] private Button disconnectionOkButton;

    [Header("2. Error Popup")]
    [SerializeField] private GameObject errorPopup;
    [SerializeField] private TMP_Text errorMessageText;
    
    [SerializeField] private Button errorOkButton;

    [Header("3. Reconnection Popup")]
    [SerializeField] private GameObject reconnectionPopup;
  

    [Header("4. Loading Popup")]
    [SerializeField] private GameObject loadingPopup;
  

    [Header("5. Exit Game Popup")]
    [SerializeField] private GameObject exitGamePopup;
   
    [SerializeField] private Button exitGameYesButton;
    [SerializeField] private Button exitGameNoButton;

    [Header("Animation Settings")]
    [SerializeField] private float popupScaleDuration = 0.25f;

    internal static PopupManager Instance { get; private set; }

    private const string DefaultErrorMessage = "Something went wrong. Please restart the game.";

    private GameObject currentActivePopup;
    private bool isErrorCritical;
    private SocketIOManager socketManager;
    private JSFunctCalls jsFunctCalls;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;

        socketManager = UnityEngine.Object.FindFirstObjectByType<SocketIOManager>();
        jsFunctCalls = UnityEngine.Object.FindFirstObjectByType<JSFunctCalls>();

        SetupButtons();
        HideAllPopups();
    }

    private void SetupButtons()
    {
        disconnectionOkButton.onClick.RemoveAllListeners();
        disconnectionOkButton.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButton();
            ClosePopup(disconnectionPopup, ExitGame);
        });

        errorOkButton.onClick.RemoveAllListeners();
        errorOkButton.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButton();
            ClosePopup(errorPopup, () =>
            {
                if (isErrorCritical) ExitGame();
            });
        });

        exitGameYesButton.onClick.RemoveAllListeners();
        exitGameYesButton.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButton();
            ClosePopup(exitGamePopup, ExitGame);
        });

        exitGameNoButton.onClick.RemoveAllListeners();
        exitGameNoButton.onClick.AddListener(() =>
        {
            AudioManager.Instance?.PlayButton();
            ClosePopup(exitGamePopup);
        });
    }

    #region Popup Core (Open & Close)

    internal void OpenPopup(GameObject popup)
    {
        if (popup == null || (popup == currentActivePopup && popup.activeSelf)) return;

        if (currentActivePopup != null && currentActivePopup != popup)
        {
            currentActivePopup.SetActive(false);
        }

        currentActivePopup = popup;
        popupParent.SetActive(true);

        popup.SetActive(true);
        AudioManager.Instance?.PlayPopupOpen();
        popup.transform.DOKill();
        popup.transform.localScale = Vector3.zero;
        popup.transform.DOScale(1f, popupScaleDuration).SetEase(Ease.OutBack);
    }

    internal void ClosePopup(GameObject popup, Action onComplete = null)
    {
        if (popup == null || !popup.activeSelf)
        {
            onComplete?.Invoke();
            return;
        }

        if (currentActivePopup == popup) currentActivePopup = null;
        AudioManager.Instance?.PlayPopupClose();
        popup.transform.DOKill();
        popup.transform.DOScale(0f, popupScaleDuration * 0.8f).SetEase(Ease.InBack).OnComplete(() =>
        {
            popup.transform.localScale = Vector3.one;
            popup.SetActive(false);
            UpdateBackdrop();
            onComplete?.Invoke();
        });
    }

    private void UpdateBackdrop()
    {
        bool anyActive = disconnectionPopup.activeSelf ||
                         errorPopup.activeSelf ||
                         reconnectionPopup.activeSelf ||
                         loadingPopup.activeSelf ||
                         exitGamePopup.activeSelf;
        popupParent.SetActive(anyActive);
    }

    private void HideAllPopups()
    {
        disconnectionPopup.SetActive(false);
        errorPopup.SetActive(false);
        reconnectionPopup.SetActive(false);
        loadingPopup.SetActive(false);
        exitGamePopup.SetActive(false);
        popupParent.SetActive(false);
        currentActivePopup = null;
    }

    #endregion

    #region 5 Popups APIs

    // 1. Disconnection
    internal void ShowDisconnectionPopup(string message = null, string heading = null)
    {
        // An open error popup already explains why the game ends; keep it on screen.
        if (errorPopup.activeSelf) return;
        OpenPopup(disconnectionPopup);
    }

    // 2. Error
    internal void ShowErrorPopup(string heading, string message, bool isCritical = false)
    {
        isErrorCritical = isCritical;
        errorMessageText.text = string.IsNullOrWhiteSpace(message) ? DefaultErrorMessage : message;
        OpenPopup(errorPopup);
    }

    internal void ShowServerError(string message = null) => ShowErrorPopup("Server Error", message, true);
    internal void ShowInsufficientBalanceError() => ShowErrorPopup("Information", "Insufficient balance. Please add funds to continue.");
    internal void ShowAnotherDeviceError() => ShowErrorPopup("Warning", "Logged in from another device.", true);

    // 3. Reconnection
    internal void ShowReconnectionPopup() => OpenPopup(reconnectionPopup);

    internal void CloseReconnectionPopup() => ClosePopup(reconnectionPopup);

    // 4. Loading
    internal void ShowLoadingPopup(float duration = 0f) => OpenPopup(loadingPopup);

    internal void CloseLoadingPopup(Action onComplete = null) => ClosePopup(loadingPopup, onComplete);
    internal bool IsLoadingPopupActive() => loadingPopup.activeSelf;
    internal bool IsAnyPopupOpen => popupParent.activeSelf;

    // 5. Exit Game
    internal void ShowExitGamePopup() => OpenPopup(exitGamePopup);

    internal void ExitGame()
    {
        // CloseSocket already tells the platform "OnExit"; only send it here when there is no socket.
        if (socketManager != null) socketManager.CloseSocket();
        else if (jsFunctCalls != null) jsFunctCalls.SendCustomMessage("OnExit");

        // The platform closes the game when it gets "OnExit". Application.Quit() would freeze the
        // WebGL canvas before that, so it is only used to stop Play mode in the editor.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }

    #endregion

    private void KillAllTweens()
    {
        DOTween.Kill(this);
        if (disconnectionPopup != null) disconnectionPopup.transform.DOKill();
        if (errorPopup != null) errorPopup.transform.DOKill();
        if (reconnectionPopup != null) reconnectionPopup.transform.DOKill();
        if (loadingPopup != null) loadingPopup.transform.DOKill();
        if (exitGamePopup != null) exitGamePopup.transform.DOKill();
    }

    private void OnDisable()
    {
        KillAllTweens();
    }

    private void OnDestroy()
    {
        KillAllTweens();
        if (Instance == this) Instance = null;
    }
}

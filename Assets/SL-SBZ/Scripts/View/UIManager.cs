using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using TMPro;
using DG.Tweening;
using SweetBonanza.Model;

namespace SweetBonanza.View
{
    [Serializable]
    internal class PaytableSymbolEntry
    {
        [SerializeField] internal SymbolType symbol;
        [SerializeField] internal TMP_Text textTier1; // 12+ (or 6+ for Scatter)
        [SerializeField] internal TMP_Text textTier2; // 10-11 (or 5 for Scatter)
        [SerializeField] internal TMP_Text textTier3; // 8-9 (or 4 for Scatter)
    }

    internal class UIManager : MonoBehaviour
    {
        internal event Action OnSpinClicked;
        internal event Action OnStopClicked;
        internal event Action OnBetIncreaseClicked;
        internal event Action OnBetDecreaseClicked;
        internal event Action OnBetMaxClicked;
        internal event Action<int> OnBetLevelStepped;
        internal event Action<int> OnCoinValueStepped;
        internal event Action<double> OnBetAmountSelected;
        internal event Action OnAnteBetToggled;
        internal event Action OnBuyFeatureRequested;
        internal event Action OnBuyFeatureConfirmed;
        internal event Action<int> OnAutoplayStarted;
        internal event Action OnAutoplayStopped;
        internal event Action OnSpinStopped;
        internal event Action<SpinSpeed> OnSpinSpeedChanged;
        internal event Action<bool> OnBatterySaverChanged;
        internal event Action<bool> OnAmbientMusicChanged;
        internal event Action<bool> OnSoundFxChanged;
        internal event Action<bool> OnIntroScreenChanged;

        [Header("Main HUD View Binding")]
        [SerializeField] private MainView mainView;

        [Header("1. Game Rules Modal")]
        [SerializeField] private GameObject gameRulesPanel;
        [SerializeField] private Button buttonOpenGameRules;
        [SerializeField] private Button buttonCloseGameRules;
        [SerializeField] private Button buttonGreenCloseGameRules;
        [SerializeField] private Button buttonNextRulesPage;
        [SerializeField] private Button buttonPrevRulesPage;
        [SerializeField] private TMP_Text minBetText;
        [SerializeField] private TMP_Text maxBetText;
        [SerializeField] private List<GameObject> rulesPageObjects = new List<GameObject>();
        [Header("Rule Book / Paytable Symbols (Page 1)")]
        [SerializeField] private List<PaytableSymbolEntry> paytableSymbols = new List<PaytableSymbolEntry>();
        private Dictionary<SymbolType, float[]> paytable;

        [Header("2. System Settings Modal")]
        [SerializeField] private GameObject systemSettingsPanel;
        [SerializeField] private Button buttonOpenSettings;
        [SerializeField] private Button buttonCloseSettings;
        [SerializeField] private Toggle toggleQuickSpin;
        [SerializeField] private Toggle toggleBatterySaver;
        [SerializeField] private Toggle toggleAmbientMusic;
        [SerializeField] private Toggle toggleSoundFx;
        [SerializeField] private Toggle toggleIntroScreen;
        [Header("System Settings - Total Bet")]
        [SerializeField] private TMP_Text settingsBetAmountText;
        [SerializeField] private Button buttonSystemSettingIncreaseBet;
        [SerializeField] private Button buttonSystemSettingDecreaseBet;

        [Header("3. Sound Settings Modal")]
        [SerializeField] private GameObject soundSettingsPanel;
        [SerializeField] private Button soundPanelCloseArea;    // transparent full-screen area behind the box: tap outside closes
        [SerializeField] private Button buttonOpenSound;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Button buttonSoundMute;
        [SerializeField] private Image soundFillImage;
        [SerializeField] private TMP_Text soundVolumeText;
        [SerializeField] private Sprite speakerAudibleSprite;
        [SerializeField] private Sprite speakerMutedSprite;
        [SerializeField] private Sprite speakerAudibleHoverSprite;
        [SerializeField] private Sprite speakerMutedHoverSprite;

        [Header("Sound Slider Sprites (Green Active / Red Muted)")]
        [SerializeField] private Image soundTrackLineImage;
        [SerializeField] private Image soundHandleImage;
        [SerializeField] private Sprite volumeLineGreenSprite;
        [SerializeField] private Sprite volumeLineRedSprite;
        [SerializeField] private Sprite volumeButtonGreenNormal;
        [SerializeField] private Sprite volumeButtonGreenPressed;
        [SerializeField] private Sprite volumeButtonRedNormal;
        [SerializeField] private Sprite volumeButtonRedPressed;
        [SerializeField] private Sprite soundInPanelButMuteSprite;
        [SerializeField] private Sprite soundInPanelButSpickerSprite;


        [Header("4. Buy Feature Modal")]
        [SerializeField] private GameObject buyFeatureConfirmPanel;
        [SerializeField] private Button buttonConfirmBuyFeature;
        [SerializeField] private Button buttonCancelBuyFeature;
        [SerializeField] private TMP_Text buyFeatureMessageText;
        [SerializeField] private TMP_Text buyFeatureButtonCostText;
        [SerializeField] private Button buyFeatureBetPlusBtn;
        [SerializeField] private Button buyFeatureBetMinusBtn;
        [SerializeField] private TMP_Text buyFeatureBetDisplayText;

        [Header("Ante Bet Slider & Sprites")]
        [SerializeField] private Button anteBetButton;
        [SerializeField] private Slider anteBetSlider;
        [SerializeField] private Image anteBetHandleImage;
        [SerializeField] private Sprite anteBetOffSprite;
        [SerializeField] private Sprite anteBetOnSprite;

        [Header("5. Bet Adjustment Modal")]
        [SerializeField] private GameObject betAdjustmentPanel;
        [SerializeField] private Button buttonOpenBetAdjustment;
        [SerializeField] private Button buttonCloseBetAdjustment;
        [SerializeField] private TMP_Text betMultiplierHeadingText;

        [Header("Bet Adjustment - Bet Level")]
        [SerializeField] private Button buttonIncreaseBetLevel;
        [SerializeField] private Button buttonDecreaseBetLevel;
        [SerializeField] private TMP_Text betCoinsText;

        [Header("Bet Adjustment - Coin Value")]
        [SerializeField] private Button buttonIncreaseCoinValue;
        [SerializeField] private Button buttonDecreaseCoinValue;
        [SerializeField] private TMP_Text coinValueText;

        [Header("Bet Adjustment - Total Bet")]
        [SerializeField] private Button buttonIncreaseTotalBet;
        [SerializeField] private Button buttonDecreaseTotalBet;
        [SerializeField] private TMP_Text totalBetAmountText;

        [Header("Bet Adjustment - Bet Max")]
        [SerializeField] private Button buttonBetMax;


        [Header("Autoplay Panel")]
        [SerializeField] private GameObject autoplayPanel;
        [SerializeField] private Button buttonOpenAutoplay;
        [SerializeField] private Button buttonCloseAutoplay;
        [SerializeField] private Button buttonStartAutoplay;
        [SerializeField] private Slider autoplaySpinsSlider;
        [SerializeField] private TMP_Text autoplaySpinsCountText;
        [SerializeField] private TMP_Text autoplaySpinsCountSliderText;
        [SerializeField] private Toggle toggleTurboSpin;
        [SerializeField] private Toggle toggleQuickSpinAutoplay;

        [Header("Spin Speed Button & Message")]
        [SerializeField] private Button spinSpeedButton;
        [SerializeField] private Image[] spinSpeedButtonArrows = new Image[3];    // pill arrows, left to right
        [SerializeField] private CanvasGroup spinSpeedMessage;
        [SerializeField] private Image[] spinSpeedMessageArrows = new Image[3];   // message arrows, left to right
        [SerializeField] private TMP_Text spinSpeedMessageText;
        [SerializeField] private Color spinSpeedWordColor = new Color(0.961f, 0.651f, 0.137f);   // colour of NORMAL / QUICK / TURBO
        [SerializeField] private Toggle toggleSkipScreens;

        [Header("Feature Overlays - Free Spins Intro")]
        [SerializeField] private GameObject freeSpinsIntroPanel;
        [SerializeField] private TMP_Text freeSpinsIntroCountText;
        [SerializeField] private CanvasGroup introCanvasGroup;
        [SerializeField] private Transform introModalBox;
        [SerializeField] private Transform introBadgeTransform;
        [SerializeField] private CanvasGroup introPressGroup;
        [SerializeField] private Image introHeadingImage;
        [SerializeField] private Image introFreeSpinsTextImage;
        private bool isIntroClosing;
        [SerializeField] private Transform introStarBig1;
        [SerializeField] private Transform introStarBig2;
        [SerializeField] private Transform introStarSmall1;
        [SerializeField] private Transform introStarSmall2;

        [Header("Feature Overlays - Congratulations Outro")]
        [SerializeField] private GameObject freeSpinsOutroPanel;
        [SerializeField] private TMP_Text freeSpinsOutroWinText;
        [SerializeField] private CanvasGroup outroCanvasGroup;
        [SerializeField] private Transform outroModalBox;
        [SerializeField] private Transform outroBadgeTransform;
        [SerializeField] private Transform outroStarBig1;
        [SerializeField] private Transform outroStarBig2;
        [SerializeField] private Transform outroStarSmall1;
        [SerializeField] private Transform outroStarSmall2;

        [Header("Win Celebration")]
        [SerializeField] private GameObject winCelebrationPanel;
        [SerializeField] private TMP_Text winCelebrationAmountText;
        [SerializeField] private CanvasGroup winDisplayGroup;
        [SerializeField] private Transform winTitleTransform;
        [SerializeField] private Transform winStarsParent;
        [SerializeField] private Transform winStarCenter;
        [SerializeField] private Transform winStarLeft;
        [SerializeField] private Transform winStarRight;
        [SerializeField] private Transform winLabelTransform;

        [Header("7. Navigation & Fullscreen Controls")]
        [SerializeField] private Button homeButton;
        [SerializeField] private Button fullScreenButton;
        [SerializeField] private Button shrinkButton;

        [Header("External Managers")]
        [SerializeField] private PopupManager popupManager;
        [SerializeField] private JSFunctCalls jsFunctCalls;

        // Same tint the MAX BET button already uses when it is off.
        private static readonly Color DisabledStepperColor = new Color(0.784f, 0.784f, 0.784f, 0.502f);
        private readonly int[] autoplaySpinOptions = new int[] { 10, 20, 30, 50, 70, 100, 500, 1000 };

        private bool isExpanded = false;
        private int currentRulesPageIndex = 0;
        private GameObject currentOpenPanel;
        private Tweener winCelebrationTweener;
        private Tweener freeSpinsOutroTweener;
        private Coroutine autoDismissRoutine;
        private GameSession session;
        private double originalBuyFeatureBet;
        private int buyFeatureSpinsCount;
        private float lastNonZeroVolume = 0.5f;
        private bool isSoundMuted = false;

        #region Lifecycle & Event Registrations

        private void Awake()
        {
            jsFunctCalls.RegisterFullscreenListener(gameObject.name);

            RegisterButtonCallbacks();
            CloseAllModalsImmediate();
            SetExpandShrinkButtons(false);
        }

        private void RegisterButtonCallbacks()
        {
            // Rules
            BindClick(buttonOpenGameRules, OpenGameRules);
            BindClick(buttonCloseGameRules, CloseCurrentPanel);
            BindClick(buttonGreenCloseGameRules, CloseCurrentPanel);
            BindClick(buttonNextRulesPage, NextRulesPage);
            BindClick(buttonPrevRulesPage, PrevRulesPage);

            // System Settings Toggles (Mapped to physical artwork rows: 1=Battery Saver, 2=Music, 3=SFX, 4=Intro, 5=Promo)
            BindClick(buttonOpenSettings, OpenSystemSettings);
            BindClick(buttonCloseSettings, CloseCurrentPanel);
            BindToggle(toggleQuickSpin, "settings_battery_saver", 0, v => OnBatterySaverChanged?.Invoke(v));
            BindToggle(toggleBatterySaver, "settings_ambient_music", 1, v => OnAmbientMusicChanged?.Invoke(v));
            BindToggle(toggleAmbientMusic, "settings_sound_fx", 1, v => OnSoundFxChanged?.Invoke(v));
            BindToggle(toggleSoundFx, "settings_intro_screen", 1, v => OnIntroScreenChanged?.Invoke(v));
            BindToggle(toggleIntroScreen, "settings_slots_promotions", 1);

            // Sound
            BindClick(buttonOpenSound, ToggleSoundSettings);
            BindClick(soundPanelCloseArea, CloseCurrentPanel);
            float savedVol = PlayerPrefs.GetFloat("settings_master_volume", 0.5f);
            if (savedVol <= 0.001f) savedVol = 0.5f;
            lastNonZeroVolume = savedVol;
            masterVolumeSlider.value = savedVol;
            // AudioManager owns the real volume and mute (it loads the same prefs); here we only mirror them in the UI.
            isSoundMuted = PlayerPrefs.GetInt("settings_sound_muted", 0) == 1;
            UpdateSoundUI(savedVol, isSoundMuted);

            masterVolumeSlider.onValueChanged.AddListener(v =>
            {
                if (v > 0.001f) lastNonZeroVolume = v;
                AudioManager.Instance?.SetMasterVolume(v);
                SetAudioMute(v <= 0.001f);
            });

            BindClick(buttonSoundMute, () =>
            {
                if (masterVolumeSlider == null) return;
                if (isSoundMuted && masterVolumeSlider.value <= 0.001f)
                {
                    masterVolumeSlider.value = lastNonZeroVolume > 0.001f ? lastNonZeroVolume : 0.5f;
                }
                SetAudioMute(!isSoundMuted);
            });

            // Buy Feature Modal
            BindClick(buttonConfirmBuyFeature, () => { originalBuyFeatureBet = session.BetAmount; CloseCurrentPanel(); OnBuyFeatureConfirmed?.Invoke(); });
            BindClick(buttonCancelBuyFeature, CloseCurrentPanel);

            // Bet Adjustment Modal Steppers
            BindClick(buttonOpenBetAdjustment, OpenBetAdjustmentModal);
            BindClick(buttonCloseBetAdjustment, CloseCurrentPanel);
            BindClick(buttonIncreaseBetLevel, () => OnBetLevelStepped?.Invoke(1));
            BindClick(buttonDecreaseBetLevel, () => OnBetLevelStepped?.Invoke(-1));
            BindClick(buttonIncreaseCoinValue, () => OnCoinValueStepped?.Invoke(1));
            BindClick(buttonDecreaseCoinValue, () => OnCoinValueStepped?.Invoke(-1));
            BindClick(buttonIncreaseTotalBet, () => OnBetIncreaseClicked?.Invoke());
            BindClick(buttonDecreaseTotalBet, () => OnBetDecreaseClicked?.Invoke());
            BindClick(buttonBetMax, () => OnBetMaxClicked?.Invoke());

            // Settings Modal Bet Buttons
            BindClick(buttonSystemSettingIncreaseBet, () => OnBetIncreaseClicked?.Invoke());
            BindClick(buttonSystemSettingDecreaseBet, () => OnBetDecreaseClicked?.Invoke());

            //Buy Feature Modal
            BindClick(buyFeatureBetPlusBtn, () => OnBetIncreaseClicked?.Invoke());
            BindClick(buyFeatureBetMinusBtn, () => OnBetDecreaseClicked?.Invoke());

            // Autoplay Modal
            BindClick(buttonOpenAutoplay, () =>
            {
                if (session.IsAutoplaying) OnAutoplayStopped?.Invoke();
                else OpenAutoplayModal();
            });
            BindClick(buttonCloseAutoplay, CloseCurrentPanel);
            // Smooth drag: the handle follows the finger, the count updates live, and on release it glides to the nearest option.
            autoplaySpinsSlider.wholeNumbers = false;
            autoplaySpinsSlider.minValue = 0;
            autoplaySpinsSlider.maxValue = autoplaySpinOptions.Length - 1;
            autoplaySpinsSlider.onValueChanged.AddListener(val => UpdateAutoplaySpinsText(Mathf.RoundToInt(val)));
            var sliderTrigger = autoplaySpinsSlider.gameObject.AddComponent<EventTrigger>();
            var releaseEntry = new EventTrigger.Entry { eventID = EventTriggerType.PointerUp };
            releaseEntry.callback.AddListener(_ => SnapAutoplaySlider());
            sliderTrigger.triggers.Add(releaseEntry);
            BindClick(buttonStartAutoplay, () =>
            {
                CloseCurrentPanel();
                int idx = Mathf.Clamp(Mathf.RoundToInt(autoplaySpinsSlider.value), 0, autoplaySpinOptions.Length - 1);
                OnAutoplayStarted?.Invoke(autoplaySpinOptions[idx]);
            });
            // Turbo and Quick are one setting: turning one on turns the other off (RefreshSpinSpeed syncs the ticks).
            toggleTurboSpin.onValueChanged.AddListener(isOn => OnSpinSpeedChanged?.Invoke(isOn ? SpinSpeed.Turbo : SpinSpeed.Normal));
            toggleQuickSpinAutoplay.onValueChanged.AddListener(isOn => OnSpinSpeedChanged?.Invoke(isOn ? SpinSpeed.Quick : SpinSpeed.Normal));
            BindClick(spinSpeedButton, HandleSpinSpeedButtonClicked);
            spinSpeedMessage.alpha = 0f;
            spinSpeedMessage.blocksRaycasts = false;
            BindToggle(toggleSkipScreens, "settings_skip_screens", 0);

            // MainView Forwarding
            mainView.OnSpinClicked += () => OnSpinClicked?.Invoke();
            mainView.OnStopClicked += () => OnStopClicked?.Invoke();
            mainView.OnAutoplayStopClicked += () => OnAutoplayStopped?.Invoke();
            mainView.OnSpinStopped += () => OnSpinStopped?.Invoke();
            mainView.OnAnteBetToggled += () => OnAnteBetToggled?.Invoke();
            mainView.OnBuyBonusClicked += () => OnBuyFeatureRequested?.Invoke();

            // Tap anywhere to dismiss modal overlays
            BindClick(winCelebrationPanel.GetComponent<Button>(), CloseCurrentPanel);
            BindClick(freeSpinsIntroPanel.GetComponent<Button>(), CloseCurrentPanel);
            BindClick(freeSpinsOutroPanel.GetComponent<Button>(), CloseCurrentPanel);

            // Home & Fullscreen Controls
            BindClick(homeButton, OnHomeButtonPressed);
            BindClick(fullScreenButton, () => SetFullscreen(true));
            BindClick(shrinkButton, () => SetFullscreen(false));

            // Ante Bet Slider (0 = OFF, 1 = ON)
            anteBetSlider.wholeNumbers = false;
            anteBetSlider.minValue = 0f;
            anteBetSlider.maxValue = 1f;
            BindClick(anteBetButton, () => OnAnteBetToggled?.Invoke());
            UpdateAnteBetSliderVisuals(false, false);
        }

        private void BindClick(Button btn, UnityAction action)
        {
            if (btn != null && action != null) btn.onClick.AddListener(action);
        }

        private void BindToggle(Toggle toggle, string prefKey, int defaultVal, Action<bool> onChanged = null)
        {
            if (toggle == null) return;
            toggle.isOn = PlayerPrefs.GetInt(prefKey, defaultVal) == 1;
            toggle.onValueChanged.AddListener(v =>
            {
                PlayerPrefs.SetInt(prefKey, v ? 1 : 0);
                onChanged?.Invoke(v);
            });
        }

        #endregion

        #region Home & Fullscreen Navigation

        private void OnHomeButtonPressed()
        {
            AudioManager.Instance?.PlayButton();
            popupManager.ShowExitGamePopup();
        }

        private void SetFullscreen(bool expand)
        {
            AudioManager.Instance?.PlayButton();
            isExpanded = expand;
            if (expand) jsFunctCalls.RequestExpandGame();
            else jsFunctCalls.RequestShrinkGame();
            SetExpandShrinkButtons(expand);
        }

        private void SetExpandShrinkButtons(bool expanded)
        {
            fullScreenButton.gameObject.SetActive(!expanded);
            shrinkButton.gameObject.SetActive(expanded);
        }

        internal void OnFullscreenChanged(string isFullscreen)
        {
            isExpanded = isFullscreen == "1";
            SetExpandShrinkButtons(isExpanded);
        }

        #endregion

        #region Modal Dialog Management

        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.Escape) && currentOpenPanel != null)
            {
                CloseCurrentPanel();
            }
        }

        internal void CloseCurrentPanel()
        {
            if (currentOpenPanel != null) CloseModal(currentOpenPanel);
        }

        private void OpenModal(GameObject panel)
        {
            if (panel == null) return;
            if (currentOpenPanel != null && currentOpenPanel != panel) CloseModal(currentOpenPanel);
            currentOpenPanel = panel;
            mainView.SetModalOpen(true);
            currentOpenPanel.SetActive(true);
        }

        private void CloseModal(GameObject panel)
        {
            if (panel == null) return;
            if (panel == freeSpinsIntroPanel && panel.activeSelf)
            {
                PlayIntroClose();
                return;
            }
            CloseModalNow(panel);
        }

        private void CloseModalNow(GameObject panel)
        {
            if (panel == winCelebrationPanel || panel == freeSpinsOutroPanel || panel == freeSpinsIntroPanel)
            {
                ResetCelebrationPanelStates();
                AudioManager.Instance?.StopWinTypePopupOpen();
            }
            bool isBuyFeature = panel == buyFeatureConfirmPanel;
            if (isBuyFeature) mainView.SetIdleBottomBarState();
            panel.SetActive(false);
            StopAutoDismiss();
            if (currentOpenPanel == panel)
            {
                currentOpenPanel = null;
                mainView.SetModalOpen(false);
            }
            if (isBuyFeature && session.BetAmount != originalBuyFeatureBet)
            {
                OnBetAmountSelected?.Invoke(originalBuyFeatureBet);
            }
        }

        private void CloseAllModalsImmediate()
        {
            currentOpenPanel = null;
            mainView.SetModalOpen(false);
            ResetCelebrationPanelStates();
            AudioManager.Instance?.StopWinTypePopupOpen();
            GameObject[] modals = { gameRulesPanel, systemSettingsPanel, soundSettingsPanel, buyFeatureConfirmPanel, betAdjustmentPanel, autoplayPanel, freeSpinsIntroPanel, freeSpinsOutroPanel, winCelebrationPanel };
            for (int i = 0; i < modals.Length; i++)
            {
                if (modals[i] != null) modals[i].SetActive(false);
            }
        }

        #endregion

        #region Game Rules & Paytable

        internal void OpenGameRules()
        {
            currentRulesPageIndex = 0;
            UpdateRulesPageDisplay();
            UpdatePaytableDisplay(session.BetAmount);
            OpenModal(gameRulesPanel);
        }

        internal void UpdateBetLimits(double minBet, double maxBet)
        {
            if (minBetText != null) minBetText.text = SpriteTextUtility.FormatAmount(minBet);
            if (maxBetText != null) maxBetText.text = SpriteTextUtility.FormatAmount(maxBet);
        }

        internal void SetPaytable(Dictionary<SymbolType, float[]> payouts)
        {
            paytable = payouts;
        }

        internal void UpdatePaytableDisplay(double bet)
        {
            if (bet <= 0) bet = 0.20;
            if (paytableSymbols == null) return;

            for (int i = 0; i < paytableSymbols.Count; i++)
            {
                var h = paytableSymbols[i];
                if (h == null) continue;
                bool isScatter = h.symbol == SymbolType.Lollipop;

                float m0 = 0f, m1 = 0f, m2 = 0f;
                if (paytable != null && paytable.TryGetValue(h.symbol, out var tiers) && tiers != null && tiers.Length >= 3)
                {
                    m0 = tiers[0];
                    m1 = tiers[1];
                    m2 = tiers[2];
                }

                if (h.textTier1 != null) h.textTier1.text = $"{(isScatter ? "6+" : "12+")}  {SpriteTextUtility.FormatAmount(bet * m2)}";
                if (h.textTier2 != null) h.textTier2.text = $"{(isScatter ? "5" : "10 -11")}  {SpriteTextUtility.FormatAmount(bet * m1)}";
                if (h.textTier3 != null) h.textTier3.text = $"{(isScatter ? "4" : "8-9")}  {SpriteTextUtility.FormatAmount(bet * m0)}";
            }
        }

        internal void NextRulesPage() => ChangeRulesPage(1);
        internal void PrevRulesPage() => ChangeRulesPage(-1);

        private void ChangeRulesPage(int delta)
        {
            int total = rulesPageObjects.Count;
            currentRulesPageIndex = (currentRulesPageIndex + delta + total) % total;
            UpdateRulesPageDisplay();
        }

        private void UpdateRulesPageDisplay()
        {
            for (int i = 0; i < rulesPageObjects.Count; i++)
            {
                if (rulesPageObjects[i] != null) rulesPageObjects[i].SetActive(i == currentRulesPageIndex);
            }
        }

        #endregion

        #region Sound & Settings Modals

        internal void OpenSystemSettings()
        {
            UpdateSettingsBetText(session.BetAmount);
            OpenModal(systemSettingsPanel);
        }

        internal void ToggleSoundSettings()
        {
            if (soundSettingsPanel.activeSelf) CloseCurrentPanel();
            else OpenSoundSettings();
        }

        internal void OpenSoundSettings()
        {
            UpdateSoundUI(masterVolumeSlider.value, isSoundMuted);
            OpenModal(soundSettingsPanel);
        }

        private void SetAudioMute(bool mute)
        {
            isSoundMuted = mute;
            float vol = masterVolumeSlider.value;
            if (!mute) AudioManager.Instance?.SetMasterVolume(vol);
            AudioManager.Instance?.SetMuteAll(mute);
            UpdateSoundUI(vol, mute);
        }

        private void UpdateSoundUI(float volume) => UpdateSoundUI(volume, isSoundMuted);

        private void UpdateSoundUI(float volume, bool isMuted)
        {
            int percentage = Mathf.RoundToInt(volume * 100f);
            soundVolumeText.text = percentage.ToString();

            // Speaker Icon
            Sprite speakerSprite = isMuted ? speakerMutedSprite : speakerAudibleSprite;
            Sprite speakerInPanelSprite = isMuted ? soundInPanelButMuteSprite : soundInPanelButSpickerSprite;
            if (buttonSoundMute.image != null && speakerSprite != null) buttonSoundMute.image.sprite = speakerInPanelSprite;
            if (buttonOpenSound.image != null && speakerSprite != null) buttonOpenSound.image.sprite = speakerSprite;

            // Hover glow follows the mute state too.
            SpriteState openSoundState = buttonOpenSound.spriteState;
            openSoundState.highlightedSprite = isMuted ? speakerMutedHoverSprite : speakerAudibleHoverSprite;
            buttonOpenSound.spriteState = openSoundState;

            // Fill Area (Turn Red when muted, Green when unmuted)
            Sprite targetLine = isMuted ? volumeLineRedSprite : volumeLineGreenSprite;
            if (targetLine != null)
            {
                soundFillImage.sprite = targetLine;
                soundFillImage.color = Color.white;
            }
            else
            {
                soundFillImage.color = isMuted ? new Color(0.95f, 0.15f, 0.15f, 1f) : new Color(0.1f, 0.85f, 0.3f, 1f);
            }

            // Handle Sprites (Turn Red when muted, Green when unmuted)
            Sprite targetHandleNormal = isMuted ? volumeButtonRedNormal : volumeButtonGreenNormal;
            Sprite targetHandlePressed = isMuted ? volumeButtonRedPressed : volumeButtonGreenPressed;

            if (targetHandleNormal != null)
            {
                soundHandleImage.sprite = targetHandleNormal;
                soundHandleImage.color = Color.white;
            }

            if (targetHandleNormal != null)
            {
                masterVolumeSlider.transition = Selectable.Transition.SpriteSwap;
                var ss = masterVolumeSlider.spriteState;
                ss.highlightedSprite = targetHandleNormal;
                ss.pressedSprite = targetHandlePressed != null ? targetHandlePressed : targetHandleNormal;
                ss.selectedSprite = targetHandleNormal;
                masterVolumeSlider.spriteState = ss;
            }
        }

        #endregion

        #region Buy Feature & Bet Adjustment

        internal void OpenBuyFeatureModal(double betAmount, int freeSpinsCount = 10)
        {
            originalBuyFeatureBet = betAmount;
            buyFeatureSpinsCount = freeSpinsCount;
            mainView.SetBuyFeatureState();
            OpenModal(buyFeatureConfirmPanel);
            UpdateSettingsBetText(betAmount);
        }

        internal void OpenBetAdjustmentModal()
        {
            UpdateBetAdjustmentDisplay(session.BetAmount, session.IsAnteBetActive);
            //OpenModal(betAdjustmentPanel);
        }

        internal void UpdateBetAdjustmentDisplay(double baseBet, bool anteBet)
        {
            float multiplier = anteBet ? session.BetMultiplier * session.AnteBetMultiplier : session.BetMultiplier;
            betMultiplierHeadingText.text = $"BET MULTIPLIER {multiplier:0.##}x";
            RefreshBetAdjustmentTexts(baseBet);
            RefreshBetStepButtons();
        }

        /// <summary>Turns off every bet +/- that cannot move further (bet panel, settings panel, buy panel).</summary>
        private void RefreshBetStepButtons()
        {
            if (!session.HasBets) return;
            bool canLower = session.CanStepTotal(-1);
            bool canRaise = session.CanStepTotal(1);

            SetStepButton(buttonSystemSettingDecreaseBet, canLower);
            SetStepButton(buttonSystemSettingIncreaseBet, canRaise);
            SetStepButton(buyFeatureBetMinusBtn, canLower);
            SetStepButton(buyFeatureBetPlusBtn, canRaise);
            SetStepButton(buttonDecreaseBetLevel, session.CanStepLevel(-1));
            SetStepButton(buttonIncreaseBetLevel, session.CanStepLevel(1));
            SetStepButton(buttonDecreaseCoinValue, session.CanStepCoin(-1));
            SetStepButton(buttonIncreaseCoinValue, session.CanStepCoin(1));
            buttonBetMax.interactable = canRaise;
        }

        private static void SetStepButton(Button button, bool enabled)
        {
            button.interactable = enabled;
            button.targetGraphic.color = enabled ? Color.white : DisabledStepperColor;
        }

        private void RefreshBetAdjustmentTexts(double baseBet)
        {
            betCoinsText.text = session.BetLevels[session.BetLevelIndex].ToString();
            coinValueText.text = SpriteTextUtility.FormatAmount(session.AvailableBets[session.BetIndex]);
            UpdateSettingsBetText(baseBet);
        }

        #endregion

        #region Spin Speed

        private static readonly string[] SpinSpeedNames = { "NORMAL", "QUICK", "TURBO" };

        // Normal -> Quick -> Turbo -> Normal. No message while the autoplay panel is open: its ticks show the change.
        private void HandleSpinSpeedButtonClicked()
        {
            AudioManager.Instance?.PlayTurboButtonClick();
            OnSpinSpeedChanged?.Invoke((SpinSpeed)(((int)session.SpinSpeed + 1) % 3));
            if (currentOpenPanel != autoplayPanel) ShowSpinSpeedMessage();
        }

        /// <summary>Called by the controller after the speed changes: keeps both ticks and the button icon in step.</summary>
        internal void RefreshSpinSpeed()
        {
            toggleQuickSpinAutoplay.SetIsOnWithoutNotify(session.SpinSpeed == SpinSpeed.Quick);
            toggleTurboSpin.SetIsOnWithoutNotify(session.SpinSpeed == SpinSpeed.Turbo);
            ShowSpeedArrows(spinSpeedButtonArrows);
        }

        // Normal shows the first arrow, Quick the first two, Turbo all three; the rest are hidden.
        private void ShowSpeedArrows(Image[] arrows)
        {
            int lit = (int)session.SpinSpeed;
            for (int i = 0; i < arrows.Length; i++)
            {
                arrows[i].gameObject.SetActive(i <= lit);
            }
        }

        private void ShowSpinSpeedMessage()
        {
            int index = (int)session.SpinSpeed;
            ShowSpeedArrows(spinSpeedMessageArrows);
            spinSpeedMessageText.text = $"<color=#{ColorUtility.ToHtmlStringRGB(spinSpeedWordColor)}>{SpinSpeedNames[index]}</color> SPINS ENABLED";
            spinSpeedMessage.DOKill();
            DOTween.Sequence().SetTarget(spinSpeedMessage)
                .Append(spinSpeedMessage.DOFade(1f, 0.15f))
                .AppendInterval(0.5f)
                .Append(spinSpeedMessage.DOFade(0f, 0.3f));
        }

        #endregion

        #region Autoplay Modal

        internal void OpenAutoplayModal()
        {
            UpdateAutoplaySpinsText(Mathf.RoundToInt(autoplaySpinsSlider.value));
            OpenModal(autoplayPanel);
        }

        private void SnapAutoplaySlider()
        {
            autoplaySpinsSlider.DOKill();
            autoplaySpinsSlider.DOValue(Mathf.Round(autoplaySpinsSlider.value), 0.15f).SetEase(Ease.OutQuad);
        }

        private void UpdateAutoplaySpinsText(int index)
        {
            int idx = Mathf.Clamp(index, 0, autoplaySpinOptions.Length - 1);
            int count = autoplaySpinOptions[idx];
            autoplaySpinsCountText.text = $"START AUTOPLAY ({count})";
            autoplaySpinsCountSliderText.text = count.ToString();

        }

        internal void SetAutoplayState(bool isAutoplay, int remainingSpins = 0)
        {
            if (buttonOpenAutoplay.image != null)
            {
                buttonOpenAutoplay.image.color = isAutoplay ? new Color(0.85f, 0.22f, 0.22f, 0.95f) : Color.white;
            }
            mainView.SetAutoplayState(isAutoplay, remainingSpins);
        }

        #endregion

        #region Feature Overlays & Win Celebration

        private void AnimateStarPop(Transform star, float delay)
        {
            if (star == null) return;
            star.localScale = Vector3.zero;
            star.DOScale(Vector3.one, 0.3f).SetEase(Ease.OutBack).SetDelay(delay);
        }

        private void ResetStar(Transform star)
        {
            if (star == null) return;
            star.DOKill();
            star.localScale = Vector3.one;
        }

        private void ResetCelebrationPanelStates()
        {
            if (winCelebrationTweener != null && winCelebrationTweener.IsActive()) winCelebrationTweener.Kill();
            if (freeSpinsOutroTweener != null && freeSpinsOutroTweener.IsActive()) freeSpinsOutroTweener.Kill();

            // Win celebration reset
            if (winDisplayGroup != null) { winDisplayGroup.DOKill(); winDisplayGroup.alpha = 1f; }
            if (winTitleTransform != null) { winTitleTransform.DOKill(); winTitleTransform.localScale = Vector3.one; }
            if (winLabelTransform != null) { winLabelTransform.DOKill(); winLabelTransform.localScale = Vector3.one; }
            if (winCelebrationAmountText != null) { winCelebrationAmountText.transform.DOKill(); winCelebrationAmountText.transform.localScale = Vector3.one; }

            ResetStar(winStarCenter);
            ResetStar(winStarLeft);
            ResetStar(winStarRight);
            if (winStarsParent != null)
            {
                winStarsParent.DOKill();
                for (int i = 0; i < winStarsParent.childCount; i++)
                {
                    ResetStar(winStarsParent.GetChild(i));
                }
            }

            // Free spins outro reset
            if (outroCanvasGroup != null) { outroCanvasGroup.DOKill(); outroCanvasGroup.alpha = 1f; }
            if (outroModalBox != null) { outroModalBox.DOKill(); outroModalBox.localScale = Vector3.one; }
            if (outroBadgeTransform != null) { outroBadgeTransform.DOKill(); outroBadgeTransform.localScale = Vector3.one; }
            if (freeSpinsOutroWinText != null) { freeSpinsOutroWinText.transform.DOKill(); freeSpinsOutroWinText.transform.localScale = Vector3.one; }
            ResetStar(outroStarBig1);
            ResetStar(outroStarBig2);
            ResetStar(outroStarSmall1);
            ResetStar(outroStarSmall2);

            // Free spins intro reset
            isIntroClosing = false;
            if (introCanvasGroup != null) { introCanvasGroup.DOKill(); introCanvasGroup.alpha = 1f; }
            if (introModalBox != null) { introModalBox.DOKill(); introModalBox.localScale = Vector3.one; }
            if (introBadgeTransform != null) { introBadgeTransform.DOKill(); introBadgeTransform.localScale = Vector3.one; }
            if (freeSpinsIntroCountText != null) { freeSpinsIntroCountText.transform.DOKill(); freeSpinsIntroCountText.transform.localScale = Vector3.one; }
            if (introPressGroup != null) { introPressGroup.DOKill(); introPressGroup.alpha = 1f; }
            if (introHeadingImage != null) { introHeadingImage.DOKill(); SetGraphicAlpha(introHeadingImage, 1f); }
            if (introFreeSpinsTextImage != null) { introFreeSpinsTextImage.DOKill(); SetGraphicAlpha(introFreeSpinsTextImage, 1f); }
            if (freeSpinsIntroCountText != null) { freeSpinsIntroCountText.DOKill(); SetGraphicAlpha(freeSpinsIntroCountText, 1f); }
            ResetStar(introStarBig1);
            ResetStar(introStarBig2);
            ResetStar(introStarSmall1);
            ResetStar(introStarSmall2);
        }

        /// <summary>
        /// Free spins won: the box opens sideways over the grid, the candy grows from a thin line,
        /// then the texts fade in together and the stars pop.
        /// </summary>
        internal void ShowFreeSpinsIntro(int spinsCount)
        {
            ResetCelebrationPanelStates();
            OpenModal(freeSpinsIntroPanel);

            freeSpinsIntroCountText.textWrappingMode = TextWrappingModes.NoWrap;
            freeSpinsIntroCountText.text = SpriteTextUtility.FormatCountWithSpriteAsset(spinsCount, freeSpinsIntroCountText);

            introModalBox.localScale = new Vector3(0f, 1f, 1f);
            introBadgeTransform.localScale = new Vector3(0.05f, 0.02f, 1f);
            SetIntroTextsAlpha(0f);
            introStarBig1.localScale = Vector3.zero;
            introStarBig2.localScale = Vector3.zero;
            introStarSmall1.localScale = Vector3.zero;
            introStarSmall2.localScale = Vector3.zero;

            DOTween.Sequence().SetTarget(introModalBox)
                .Append(introModalBox.DOScaleX(1f, 0.18f).SetEase(Ease.OutQuad))
                .Append(introBadgeTransform.DOScale(new Vector3(1.1f, 1.05f, 1f), 0.2f).SetEase(Ease.OutQuad))
                .Append(introBadgeTransform.DOScale(Vector3.one, 0.1f).SetEase(Ease.InOutSine))
                .AppendInterval(0.05f)
                .Append(introHeadingImage.DOFade(1f, 0.2f))
                .Join(introFreeSpinsTextImage.DOFade(1f, 0.2f))
                .Join(freeSpinsIntroCountText.DOFade(1f, 0.2f))
                .Join(introPressGroup.DOFade(1f, 0.2f))
                .AppendCallback(() =>
                {
                    AnimateStarPop(introStarBig1, 0f);
                    AnimateStarPop(introStarBig2, 0f);
                    AnimateStarPop(introStarSmall1, 0.06f);
                    AnimateStarPop(introStarSmall2, 0.06f);
                    introPressGroup.DOFade(0.6f, 0.8f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
                });

            StartAutoDismiss(freeSpinsIntroPanel, 3.0f);
        }

        /// <summary>Reverse of the intro: texts fade and stars shrink, the candy goes back to a thin line, the box closes sideways.</summary>
        private void PlayIntroClose()
        {
            if (isIntroClosing) return;
            isIntroClosing = true;
            StopAutoDismiss();

            introModalBox.DOKill();
            introBadgeTransform.DOKill();
            introPressGroup.DOKill();
            introStarBig1.DOKill();
            introStarBig2.DOKill();
            introStarSmall1.DOKill();
            introStarSmall2.DOKill();

            DOTween.Sequence().SetTarget(introModalBox)
                .Append(introHeadingImage.DOFade(0f, 0.15f))
                .Join(introFreeSpinsTextImage.DOFade(0f, 0.15f))
                .Join(freeSpinsIntroCountText.DOFade(0f, 0.15f))
                .Join(introPressGroup.DOFade(0f, 0.15f))
                .Join(introStarBig1.DOScale(0f, 0.15f))
                .Join(introStarBig2.DOScale(0f, 0.15f))
                .Join(introStarSmall1.DOScale(0f, 0.15f))
                .Join(introStarSmall2.DOScale(0f, 0.15f))
                .Append(introBadgeTransform.DOScale(new Vector3(0.05f, 0.02f, 1f), 0.15f).SetEase(Ease.InQuad))
                .Append(introModalBox.DOScaleX(0f, 0.15f).SetEase(Ease.InQuad))
                .OnComplete(() => CloseModalNow(freeSpinsIntroPanel));
        }

        private void SetIntroTextsAlpha(float alpha)
        {
            SetGraphicAlpha(introHeadingImage, alpha);
            SetGraphicAlpha(introFreeSpinsTextImage, alpha);
            SetGraphicAlpha(freeSpinsIntroCountText, alpha);
            introPressGroup.alpha = alpha;
        }

        private static void SetGraphicAlpha(Graphic graphic, float alpha)
        {
            Color c = graphic.color;
            c.a = alpha;
            graphic.color = c;
        }

        internal void ShowFreeSpinsOutro(double totalWin)
        {
            ResetCelebrationPanelStates();
            OpenModal(freeSpinsOutroPanel);

            // 1. Panel Alpha Fade-in
            outroCanvasGroup.alpha = 0f;
            outroCanvasGroup.DOFade(1f, 0.22f);

            // 2. ModalBox Pop-in (preserves fixed aspect ratio)
            outroModalBox.localScale = Vector3.one * 0.65f;
            outroModalBox.DOScale(Vector3.one, 0.30f).SetEase(Ease.OutBack);

            // 3. Badge Graphic Pop-in
            outroBadgeTransform.localScale = Vector3.one * 0.5f;
            outroBadgeTransform.DOScale(Vector3.one, 0.28f).SetEase(Ease.OutBack).SetDelay(0.08f);

            // 4. Star Pop-up (2 big, 2 small)
            AnimateStarPop(outroStarBig1, 0.10f);
            AnimateStarPop(outroStarBig2, 0.16f);
            AnimateStarPop(outroStarSmall1, 0.22f);
            AnimateStarPop(outroStarSmall2, 0.28f);

            // 5. Number count-up and final pop punch
            freeSpinsOutroWinText.textWrappingMode = TextWrappingModes.NoWrap;
            freeSpinsOutroWinText.transform.localScale = Vector3.one;
            freeSpinsOutroWinText.text = SpriteTextUtility.FormatWithSpriteAsset(0, freeSpinsOutroWinText);
            float startWin = 0;
            freeSpinsOutroTweener = DOTween.To(() => startWin, x =>
            {
                startWin = x;
                if (freeSpinsOutroWinText != null)
                {
                    freeSpinsOutroWinText.text = SpriteTextUtility.FormatWithSpriteAsset(x, freeSpinsOutroWinText);
                }
            }, (float)totalWin, 1.2f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                if (freeSpinsOutroWinText != null)
                {
                    freeSpinsOutroWinText.text = SpriteTextUtility.FormatWithSpriteAsset(totalWin, freeSpinsOutroWinText);
                    freeSpinsOutroWinText.transform.DOPunchScale(Vector3.one * 0.20f, 0.30f, 8, 1f);
                }
            });

            StartAutoDismiss(freeSpinsOutroPanel, 3.5f);
        }

        internal void ShowWinCelebration(string title, double winAmount, float displayDuration = 3.5f)
        {
            ResetCelebrationPanelStates();
            OpenModal(winCelebrationPanel);
            AudioManager.Instance?.PlayWinTypePopupOpen();

            // 1. DisplayOnly Alpha Fade-in
            winDisplayGroup.alpha = 0f;
            winDisplayGroup.DOFade(1f, 0.25f);

            // 3. Title pop-in (0 -> 1.15 -> 1.0) and idle breathe (0.85 <-> 1.15)
            winTitleTransform.localScale = Vector3.zero;
            winTitleTransform.DOScale(Vector3.one, 0.32f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                winTitleTransform.DOScale(Vector3.one * 1.12f, 0.9f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            });

            // 4. Stars staggered pop-up
            AnimateStarPop(winStarCenter, 0.10f);
            AnimateStarPop(winStarLeft, 0.18f);
            AnimateStarPop(winStarRight, 0.24f);

            // 5. Amount container pop-in (0.5 -> 1.0) and slow breathing (0.95 <-> 1.05)
            winLabelTransform.localScale = Vector3.one * 0.5f;
            winLabelTransform.DOScale(Vector3.one, 0.32f).SetEase(Ease.OutBack).OnComplete(() =>
            {
                winLabelTransform.DOScale(Vector3.one * 1.05f, 1.2f).SetEase(Ease.InOutSine).SetLoops(-1, LoopType.Yoyo);
            });

            // 6. Number count-up and final celebratory punch pop
            winCelebrationAmountText.textWrappingMode = TextWrappingModes.NoWrap;
            winCelebrationAmountText.transform.localScale = Vector3.one;
            winCelebrationAmountText.text = SpriteTextUtility.FormatWithSpriteAsset(0, winCelebrationAmountText);
            float startWinCelebration = 0;
            winCelebrationTweener = DOTween.To(() => startWinCelebration, x =>
            {
                startWinCelebration = x;
                if (winCelebrationAmountText != null)
                    winCelebrationAmountText.text = SpriteTextUtility.FormatWithSpriteAsset(x, winCelebrationAmountText);
            }, (float)winAmount, 1.2f).SetEase(Ease.OutCubic).OnComplete(() =>
            {
                if (winCelebrationAmountText != null)
                {
                    winCelebrationAmountText.text = SpriteTextUtility.FormatWithSpriteAsset(winAmount, winCelebrationAmountText);
                    winCelebrationAmountText.transform.DOPunchScale(Vector3.one * 0.22f, 0.35f, 8, 1f);
                }
            });

            StartAutoDismiss(winCelebrationPanel, displayDuration);
        }

        private static readonly WaitForSeconds Wait30 = new WaitForSeconds(3.0f);
        private static readonly WaitForSeconds Wait35 = new WaitForSeconds(3.5f);

        internal bool IsWinCelebrationOpen => winCelebrationPanel.activeSelf;
        internal bool IsFreeSpinsOutroOpen => freeSpinsOutroPanel.activeSelf;

        /// <summary>Only one auto-dismiss timer may run, so an old timer can never close a newer popup.</summary>
        private void StartAutoDismiss(GameObject modal, float duration)
        {
            StopAutoDismiss();
            autoDismissRoutine = StartCoroutine(AutoDismissModal(modal, duration));
        }

        private void StopAutoDismiss()
        {
            if (autoDismissRoutine != null)
            {
                StopCoroutine(autoDismissRoutine);
                autoDismissRoutine = null;
            }
        }

        private IEnumerator AutoDismissModal(GameObject modal, float duration)
        {
            if (Mathf.Approximately(duration, 3.0f)) yield return Wait30;
            else if (Mathf.Approximately(duration, 3.5f)) yield return Wait35;
            else yield return new WaitForSeconds(duration);
            autoDismissRoutine = null;
            if (modal != null && modal.activeSelf) CloseModal(modal);
        }

        #endregion

        #region HUD & Status Updates

        internal void Bind(GameSession gameSession) => session = gameSession;

        internal void UpdateHUD(double balance, double bet, bool isAnteBet, bool isSpinning)
        {
            buyFeatureButtonCostText.textWrappingMode = TextWrappingModes.NoWrap;
            buyFeatureButtonCostText.text = SpriteTextUtility.FormatWithSpriteAsset(bet * session.BuyFeatureCostMultiplier, buyFeatureButtonCostText);

            UpdateAnteBetSliderVisuals(isAnteBet);
            UpdateSettingsBetText(bet);
            totalBetAmountText.text = $"TOTAL BET : {SpriteTextUtility.FormatAmount(isAnteBet ? bet * session.AnteBetMultiplier : bet)}";
            if (betAdjustmentPanel.activeSelf) UpdateBetAdjustmentDisplay(bet, isAnteBet);
            else RefreshBetStepButtons();

            mainView.SetBalance(balance);
            double anteBetAmount = bet * session.AnteBetMultiplier;
            mainView.SetAnteBetAmount(anteBetAmount);
            mainView.SetWin(0);
            mainView.SetSpinButtonInteractable(!isSpinning);
        }

        private void UpdateAnteBetSliderVisuals(bool active, bool animate = true)
        {
            float targetValue = active ? 1f : 0f;
            anteBetSlider.DOKill();
            if (animate && Mathf.Abs(anteBetSlider.value - targetValue) > 0.01f)
            {
                anteBetSlider.DOValue(targetValue, 0.2f).SetEase(Ease.OutQuad);
            }
            else
            {
                anteBetSlider.SetValueWithoutNotify(targetValue);
            }
            anteBetHandleImage.sprite = active ? anteBetOnSprite : anteBetOffSprite;
        }

        private void UpdateSettingsBetText(double bet)
        {
            double effectiveBet = session.IsAnteBetActive ? bet * session.AnteBetMultiplier : bet;
            string formattedBet = SpriteTextUtility.FormatAmount(effectiveBet);

            settingsBetAmountText.text = formattedBet;
            buyFeatureBetDisplayText.text = formattedBet;

            if (buyFeatureConfirmPanel.activeSelf)
            {
                buyFeatureMessageText.text = BuildBuyFeatureMessage(bet);
            }
        }

        private string BuildBuyFeatureMessage(double bet)
        {
            string spins = SpriteTextUtility.FormatCountWithSpriteAsset(buyFeatureSpinsCount, buyFeatureMessageText);
            string cost = SpriteTextUtility.FormatWithSpriteAsset(bet * session.BuyFeatureCostMultiplier, buyFeatureMessageText);
            return "ARE YOU SURE YOU\nWANT TO PURCHASE<line-height=1.514em>\n</line-height>"
                + "<size=112.8%>" + spins + "<space=-0.38em></size> FREE SPINS<line-height=1.202em>\n</line-height>"
                + "AT THE COST OF <size=112.8%><space=0.3em><cspace=0.052em>" + cost + "</cspace><space=-0.38em></size> ?";
        }


        internal void SetStoppingState()
        {
            mainView.SetStoppingButtonsState();
        }

        #endregion

        private void OnDisable()
        {
            StopAllCoroutines();
            ResetCelebrationPanelStates();
            if (anteBetSlider != null) anteBetSlider.DOKill();
        }

        private void OnDestroy()
        {
            StopAllCoroutines();
            ResetCelebrationPanelStates();
            if (anteBetSlider != null) anteBetSlider.DOKill();
        }
    }
}

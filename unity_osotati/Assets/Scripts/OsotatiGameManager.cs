using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Osotati
{
    public class OsotatiGameManager : MonoBehaviour
    {
        private enum ScreenState { Title, Map, Story, Lecture, Battle, Result, Review }

        private FantasyClassroom3D _world3D;
        private SoundSynth _sfx;
        private AutoUpdater _updater;
        private Font _jpFont;
        private Canvas _canvas;
        private Transform _rootPanel;

        // アップデート通知状態
        private RemoteVersionInfo _pendingUpdate;
        private bool _isDownloadingUpdate;
        private string _updateStatusMsg = "";
        private Text _updateProgressText;

        private List<StageData> _stages;
        private readonly Dictionary<string, MathQuestionData> _allQuestions = new Dictionary<string, MathQuestionData>();
        private readonly Dictionary<string, Sprite> _charSpriteCache = new Dictionary<string, Sprite>();

        private ScreenState _screen = ScreenState.Title;
        private StageData _activeStage;
        private bool _isOutroStory;
        private int _storyIndex;
        private string _lastChimeKey = "";
        private string _lastVoiceKey = "";
        private int _lectureIndex;

        // 設定
        private bool _relaxedMode;
        private bool _soundEnabled = true;

        // バトル状態
        private const int MaxPartyHp = 1000;
        private const float TimeLimit = 45f;
        private int _partyHp;
        private int _enemyHp;
        private int _enemyCountdown;
        private int _chain;
        private int _maxChain;
        private int _correctCount;
        private int _totalAnswered;
        private int _reimuCharge;
        private int _marisaCharge;
        private int _youmuCharge;
        private readonly HashSet<string> _usedIds = new HashSet<string>();
        private readonly List<string> _wrongIds = new List<string>();
        private readonly List<(MathQuestionData q, PanelColor color)> _panels = new List<(MathQuestionData, PanelColor)>();

        private bool _inQuestion;
        private bool _showingFeedback;
        private bool _showingExplanation;
        private MathQuestionData _currentQ;
        private PanelColor _currentColor;
        private readonly HashSet<int> _eliminated = new HashSet<int>();
        private bool _showHint;
        private float _timeLeft;
        private string _battleLog = "";
        private int _lastSelected = -1;
        private bool _lastCorrect;
        private bool _lastWon;
        private int _lastStars;

        // タイマーUI更新用
        private Text _timerText;
        private Image _timerFill;

        // 復習モード用
        private MathQuestionData _reviewQ;
        private int _reviewSelected = -1;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void Bootstrap()
        {
            if (FindFirstObjectByType<OsotatiGameManager>() != null) return;
            GameObject go = new GameObject("OsotatiGameRoot");
            go.AddComponent<OsotatiGameManager>();
        }

        private void Awake()
        {
            Application.targetFrameRate = 60;
            _world3D = gameObject.AddComponent<FantasyClassroom3D>();
            _sfx = gameObject.AddComponent<SoundSynth>();
            _updater = gameObject.AddComponent<AutoUpdater>();

            _jpFont = Font.CreateDynamicFontFromOSFont(
                new[] { "Yu Gothic UI", "Meiryo UI", "Meiryo", "MS UI Gothic", "Arial" }, 28);

            _stages = GameDatabase.BuildStages();
            foreach (var s in _stages)
            {
                foreach (var q in s.Questions)
                    _allQuestions[q.Id] = q;
            }

            _relaxedMode = PlayerPrefs.GetInt("setting_relaxed", 0) == 1;
            _soundEnabled = PlayerPrefs.GetInt("setting_sound", 1) == 1;
            _sfx.Enabled = _soundEnabled;

            SetupCanvas();
            RenderScreen();

            // 起動時に自動で最新バージョンを確認
            _updater.CheckForUpdates(info =>
            {
                _pendingUpdate = info;
                _isDownloadingUpdate = false;
                _updateStatusMsg = "";
                RenderScreen();
            });
        }

        private void SetupCanvas()
        {
            if (FindFirstObjectByType<EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<EventSystem>();
                es.AddComponent<StandaloneInputModule>();
            }

            GameObject canvasObj = new GameObject("UICanvas");
            _canvas = canvasObj.AddComponent<Canvas>();
            _canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObj.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = 0.5f;
            canvasObj.AddComponent<GraphicRaycaster>();

            GameObject root = new GameObject("RootPanel");
            root.transform.SetParent(canvasObj.transform, false);
            RectTransform rt = root.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            _rootPanel = root.transform;
        }

        private void Update()
        {
            if (_screen == ScreenState.Battle && _inQuestion && !_relaxedMode && !_showingExplanation && !_showingFeedback)
            {
                _timeLeft -= Time.deltaTime;
                if (_timerText != null) _timerText.text = $"{Mathf.CeilToInt(Mathf.Max(0f, _timeLeft))}秒";
                if (_timerFill != null) _timerFill.fillAmount = Mathf.Clamp01(_timeLeft / TimeLimit);
                if (_timeLeft <= 0f)
                {
                    SubmitAnswer(-1);
                }
            }
        }

        private Sprite GetCharSprite(string charId, string exp)
        {
            string key = $"{charId}_{exp}";
            if (_charSpriteCache.TryGetValue(key, out Sprite sp)) return sp;

            Texture2D tex = Resources.Load<Texture2D>($"Characters/{key}");
            if (tex == null) tex = Resources.Load<Texture2D>($"Characters/{charId}_normal");
            if (tex != null)
            {
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                _charSpriteCache[key] = sp;
            }
            return sp;
        }

        private void ClearUI()
        {
            _timerText = null;
            _timerFill = null;
            _updateProgressText = null;
            for (int i = _rootPanel.childCount - 1; i >= 0; i--)
                Destroy(_rootPanel.GetChild(i).gameObject);
        }

        private void RenderScreen()
        {
            ClearUI();
            switch (_screen)
            {
                case ScreenState.Title:
                    _world3D.SetCameraMode(CameraMode.Title);
                    _world3D.HideEnemy();
                    DrawTitle();
                    break;
                case ScreenState.Map:
                    _world3D.SetCameraMode(CameraMode.Map);
                    _world3D.HideEnemy();
                    DrawMap();
                    break;
                case ScreenState.Story:
                    _world3D.SetCameraMode(CameraMode.Story);
                    _world3D.HideEnemy();
                    DrawStory();
                    break;
                case ScreenState.Lecture:
                    _world3D.SetCameraMode(CameraMode.Lecture);
                    _world3D.HideEnemy();
                    DrawLecture();
                    break;
                case ScreenState.Battle:
                    _world3D.SetCameraMode(CameraMode.Battle);
                    DrawBattle();
                    break;
                case ScreenState.Result:
                    _world3D.SetCameraMode(CameraMode.Result);
                    _world3D.HideEnemy();
                    DrawResult();
                    break;
                case ScreenState.Review:
                    _world3D.SetCameraMode(CameraMode.Map);
                    _world3D.HideEnemy();
                    DrawReview();
                    break;
            }

            if (_pendingUpdate != null)
            {
                DrawUpdateDialog();
            }
        }

        private void DrawUpdateDialog()
        {
            RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.76f), null, true);
            RectTransform modal = MakePanel(dim, new Vector2(0.18f, 0.14f), new Vector2(0.82f, 0.86f), new Color(0.05f, 0.09f, 0.16f, 0.98f), new Color(0.95f, 0.78f, 0.28f));

            RectTransform hdr = MakePanel(modal, new Vector2(0f, 0.84f), new Vector2(1f, 1f), new Color(0.08f, 0.38f, 0.30f, 1f));
            MakeText(hdr, "アップデートがあります", 26, new Color(1f, 0.95f, 0.65f));

            string nowVer = _updater != null ? _updater.CurrentVersion : "1.0.0";
            string newVer = _pendingUpdate.version;
            RectTransform verBox = MakePanel(modal, new Vector2(0.05f, 0.64f), new Vector2(0.95f, 0.81f), new Color(0.08f, 0.14f, 0.24f, 0.95f), new Color(0.45f, 0.82f, 0.95f));
            MakeText(verBox, $"現在のバージョン : {nowVer}\n更新後のバージョン : {newVer}", 20, Color.white, TextAnchor.MiddleLeft);

            string note = string.IsNullOrEmpty(_pendingUpdate.releaseNote) ? "（リリースノートなし）" : _pendingUpdate.releaseNote;
            RectTransform noteBox = MakePanel(modal, new Vector2(0.05f, 0.24f), new Vector2(0.95f, 0.61f), new Color(0.06f, 0.22f, 0.16f, 0.95f), new Color(0.76f, 0.54f, 0.22f));
            MakeText(noteBox, $"リリースノート\n\n{note}", 18, Color.white, TextAnchor.UpperLeft);

            if (_isDownloadingUpdate)
            {
                RectTransform prog = MakePanel(modal, new Vector2(0.05f, 0.05f), new Vector2(0.95f, 0.19f), new Color(0.12f, 0.26f, 0.22f, 0.95f), new Color(0.4f, 0.95f, 0.75f));
                _updateProgressText = MakeText(prog, string.IsNullOrEmpty(_updateStatusMsg) ? "アップデートを準備中..." : _updateStatusMsg, 19, new Color(0.9f, 1f, 0.92f));
            }
            else
            {
                if (!string.IsNullOrEmpty(_updateStatusMsg))
                {
                    MakeText(modal, _updateStatusMsg, 14, new Color(1f, 0.78f, 0.5f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.05f, 0.18f), new Vector2(0.95f, 0.24f));
                }

                MakeButton(modal, new Vector2(0.05f, 0.05f), new Vector2(0.47f, 0.18f), "このアップデートをスキップ",
                    new Color(0.20f, 0.22f, 0.30f, 1f), new Color(0.6f, 0.68f, 0.82f), 17,
                    () =>
                    {
                        _updater.SkipVersion(_pendingUpdate.version);
                        _pendingUpdate = null;
                        RenderScreen();
                    });

                MakeButton(modal, new Vector2(0.53f, 0.05f), new Vector2(0.95f, 0.18f), "更新",
                    new Color(0.10f, 0.62f, 0.44f, 1f), new Color(1f, 0.88f, 0.38f), 22,
                    () =>
                    {
                        _isDownloadingUpdate = true;
                        _updateStatusMsg = "アップデートをダウンロード中... 0%";
                        RenderScreen();
                        _updater.StartDownloadAndInstall(
                            _pendingUpdate,
                            msg =>
                            {
                                _updateStatusMsg = msg;
                                if (_updateProgressText != null) _updateProgressText.text = msg;
                            },
                            err => { _isDownloadingUpdate = false; _updateStatusMsg = err; RenderScreen(); }
                        );
                    });
            }
        }

        // ============================================================
        // UI ヘルパー（raycastTarget管理＆枠内フィット徹底）
        // ============================================================
        private RectTransform MakePanel(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color bg, Color? border = null, bool blockRaycast = false)
        {
            GameObject go = new GameObject("Panel");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = bg;
            img.raycastTarget = blockRaycast;
            if (border.HasValue)
            {
                Outline ol = go.AddComponent<Outline>();
                ol.effectColor = border.Value;
                ol.effectDistance = new Vector2(2.5f, -2.5f);
            }
            return rt;
        }

        private Text MakeText(Transform parent, string content, int maxSize, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Bold,
            Vector2? anchorMin = null, Vector2? anchorMax = null, int padX = 10, int padY = 6)
        {
            GameObject go = new GameObject("Text");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin ?? Vector2.zero;
            rt.anchorMax = anchorMax ?? Vector2.one;
            rt.offsetMin = new Vector2(padX, padY);
            rt.offsetMax = new Vector2(-padX, -padY);

            Text t = go.AddComponent<Text>();
            t.font = _jpFont;
            t.text = content;
            t.fontSize = maxSize;
            t.resizeTextForBestFit = true;
            t.resizeTextMinSize = 11;
            t.resizeTextMaxSize = maxSize;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false; // 絶対に他ボタンのクリックを邪魔しない

            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.72f);
            sh.effectDistance = new Vector2(1.4f, -1.4f);
            return t;
        }

        private Button MakeButton(Transform parent, Vector2 anchorMin, Vector2 anchorMax, string label, Color bg, Color border, int fontSize, Action onClick, bool interactable = true, bool renderFractions = false)
        {
            RectTransform rt = MakePanel(parent, anchorMin, anchorMax, interactable ? bg : new Color(0.18f, 0.2f, 0.24f, 0.72f), border, true);
            Button btn = rt.gameObject.AddComponent<Button>();
            btn.interactable = interactable;
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(() => { _sfx.PlayClick(); onClick(); });
            if (renderFractions && HasFraction(label))
                MakeMathDisplay(rt, label, fontSize, interactable ? Color.white : new Color(0.6f, 0.65f, 0.7f), TextAnchor.MiddleCenter);
            else
                MakeText(rt, label, fontSize, interactable ? Color.white : new Color(0.6f, 0.65f, 0.7f));
            return btn;
        }

        private static readonly Regex FractionRegex = new Regex(@"(?<num>\d+)/(?<den>\d+)", RegexOptions.Compiled);

        private static bool HasFraction(string text)
        {
            return !string.IsNullOrEmpty(text) && FractionRegex.IsMatch(text);
        }

        /// <summary>
        /// 「2/3」などの分数を縦2段（分子／横線／分母）でインライン描画する算数用ビュー
        /// </summary>
        private void MakeMathDisplay(Transform parent, string content, int fontSize, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, Vector2? anchorMin = null, Vector2? anchorMax = null, int padX = 12, int padY = 6)
        {
            if (!HasFraction(content))
            {
                MakeText(parent, content, fontSize, color, align, FontStyle.Bold, anchorMin, anchorMax, padX, padY);
                return;
            }

            GameObject container = new GameObject("MathDisplay");
            container.transform.SetParent(parent, false);
            RectTransform crt = container.AddComponent<RectTransform>();
            crt.anchorMin = anchorMin ?? Vector2.zero;
            crt.anchorMax = anchorMax ?? Vector2.one;
            crt.offsetMin = new Vector2(padX, padY);
            crt.offsetMax = new Vector2(-padX, -padY);

            VerticalLayoutGroup vlg = container.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = align;
            vlg.spacing = 6f;
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            string[] lines = content.Split('\n');
            int effectiveSize = lines.Length >= 5 ? Mathf.Max(14, fontSize - 3)
                              : lines.Length >= 3 ? Mathf.Max(15, fontSize - 2)
                              : fontSize;

            foreach (string rawLine in lines)
            {
                GameObject row = new GameObject("MathRow");
                row.transform.SetParent(container.transform, false);
                RectTransform rrt = row.AddComponent<RectTransform>();
                rrt.sizeDelta = new Vector2(10f, effectiveSize * 2.1f);

                HorizontalLayoutGroup hlg = row.AddComponent<HorizontalLayoutGroup>();
                hlg.childAlignment = TextAnchor.MiddleCenter;
                hlg.spacing = 2f;
                hlg.childControlWidth = false;
                hlg.childControlHeight = false;
                hlg.childForceExpandWidth = false;
                hlg.childForceExpandHeight = false;

                ContentSizeFitter rcsf = row.AddComponent<ContentSizeFitter>();
                rcsf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
                rcsf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

                int lastIdx = 0;
                foreach (Match m in FractionRegex.Matches(rawLine))
                {
                    if (m.Index > lastIdx)
                    {
                        AddInlineText(row.transform, rawLine.Substring(lastIdx, m.Index - lastIdx), effectiveSize, color);
                    }
                    AddStackedFraction(row.transform, m.Groups["num"].Value, m.Groups["den"].Value, effectiveSize, color);
                    lastIdx = m.Index + m.Length;
                }
                if (lastIdx < rawLine.Length)
                {
                    AddInlineText(row.transform, rawLine.Substring(lastIdx), effectiveSize, color);
                }
            }
        }

        private void AddInlineText(Transform parent, string text, int fontSize, Color color)
        {
            if (string.IsNullOrEmpty(text)) return;
            GameObject go = new GameObject("InlineTxt");
            go.transform.SetParent(parent, false);
            Text t = go.AddComponent<Text>();
            t.font = _jpFont;
            t.text = text;
            t.fontSize = fontSize;
            t.fontStyle = FontStyle.Bold;
            t.color = color;
            t.alignment = TextAnchor.MiddleCenter;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.72f);
            sh.effectDistance = new Vector2(1.2f, -1.2f);
            ContentSizeFitter csf = go.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private void AddStackedFraction(Transform parent, string num, string den, int fontSize, Color color)
        {
            int fracFont = Mathf.Max(12, Mathf.RoundToInt(fontSize * 0.80f));
            int maxChars = Mathf.Max(num.Length, den.Length);
            float fracWidth = Mathf.Max(fracFont * 1.35f, maxChars * fracFont * 0.75f + 10f);

            GameObject frac = new GameObject($"Frac_{num}_{den}");
            frac.transform.SetParent(parent, false);
            RectTransform frt = frac.AddComponent<RectTransform>();
            frt.sizeDelta = new Vector2(fracWidth + 6f, fracFont * 2.35f);

            VerticalLayoutGroup vlg = frac.AddComponent<VerticalLayoutGroup>();
            vlg.childAlignment = TextAnchor.MiddleCenter;
            vlg.spacing = 1f;
            vlg.padding = new RectOffset(3, 3, 0, 0);
            vlg.childControlWidth = false;
            vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false;
            vlg.childForceExpandHeight = false;

            // 分子（上段）
            GameObject numObj = new GameObject("Num");
            numObj.transform.SetParent(frac.transform, false);
            RectTransform nrt = numObj.AddComponent<RectTransform>();
            nrt.sizeDelta = new Vector2(fracWidth, fracFont * 1.05f);
            Text nt = numObj.AddComponent<Text>();
            nt.font = _jpFont;
            nt.text = num;
            nt.fontSize = fracFont;
            nt.fontStyle = FontStyle.Bold;
            nt.color = color;
            nt.alignment = TextAnchor.MiddleCenter;
            nt.horizontalOverflow = HorizontalWrapMode.Overflow;
            nt.verticalOverflow = VerticalWrapMode.Overflow;
            nt.raycastTarget = false;

            // 横線（括線）
            GameObject barObj = new GameObject("Bar");
            barObj.transform.SetParent(frac.transform, false);
            RectTransform brt = barObj.AddComponent<RectTransform>();
            brt.sizeDelta = new Vector2(fracWidth, 2.2f);
            Image barImg = barObj.AddComponent<Image>();
            barImg.color = color;
            barImg.raycastTarget = false;

            // 分母（下段）
            GameObject denObj = new GameObject("Den");
            denObj.transform.SetParent(frac.transform, false);
            RectTransform drt = denObj.AddComponent<RectTransform>();
            drt.sizeDelta = new Vector2(fracWidth, fracFont * 1.05f);
            Text dt = denObj.AddComponent<Text>();
            dt.font = _jpFont;
            dt.text = den;
            dt.fontSize = fracFont;
            dt.fontStyle = FontStyle.Bold;
            dt.color = color;
            dt.alignment = TextAnchor.MiddleCenter;
            dt.horizontalOverflow = HorizontalWrapMode.Overflow;
            dt.verticalOverflow = VerticalWrapMode.Overflow;
            dt.raycastTarget = false;
        }

        private void MakePortrait(Transform parent, Vector2 anchorMin, Vector2 anchorMax, string charId, string exp, bool flip = false)
        {
            GameObject go = new GameObject($"Char_{charId}");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = go.AddComponent<Image>();
            img.sprite = GetCharSprite(charId, exp);
            img.preserveAspect = true; // 絶対に枠からはみ出さず綺麗な縦横比を保つ
            img.raycastTarget = false;

            if (flip) rt.localScale = new Vector3(-1f, 1f, 1f);
        }

        // ============================================================
        // 1. タイトル画面
        // ============================================================
        private void DrawTitle()
        {
            RectTransform badge = MakePanel(_rootPanel, new Vector2(0.24f, 0.89f), new Vector2(0.76f, 0.955f), new Color(0.05f, 0.22f, 0.18f, 0.9f), new Color(0.95f, 0.78f, 0.3f));
            MakeText(badge, "✦ 3D魔法教室 × ファンタジー算数クイズRPG ✦", 18, new Color(1f, 0.92f, 0.58f));

            RectTransform titleBoard = MakePanel(_rootPanel, new Vector2(0.14f, 0.68f), new Vector2(0.86f, 0.87f), new Color(0.06f, 0.22f, 0.16f, 0.93f), new Color(0.85f, 0.62f, 0.22f));
            MakeText(titleBoard, "遅達学園のふしぎな算数教室", 40, new Color(1f, 0.95f, 0.72f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.36f), new Vector2(1f, 0.96f));
            MakeText(titleBoard, "～ 妖夢先生の黒板授業 ＆ 霊夢・魔理沙の魔法クイズバトル ～", 18, new Color(0.75f, 0.98f, 0.88f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.06f), new Vector2(1f, 0.38f));

            // 3人の立ち絵（横3分割・絶対に被らない間隔）
            MakePortrait(_rootPanel, new Vector2(0.10f, 0.27f), new Vector2(0.34f, 0.65f), "reimu", "happy");
            MakePortrait(_rootPanel, new Vector2(0.37f, 0.28f), new Vector2(0.63f, 0.66f), "youmu", "happy");
            MakePortrait(_rootPanel, new Vector2(0.66f, 0.27f), new Vector2(0.90f, 0.65f), "marisa", "happy", true);

            // メインボタン
            MakeButton(_rootPanel, new Vector2(0.24f, 0.14f), new Vector2(0.55f, 0.24f),
                "▶  授業をはじめる！", new Color(0.08f, 0.58f, 0.44f, 0.96f), new Color(1f, 0.85f, 0.35f), 24,
                () => { _screen = ScreenState.Map; RenderScreen(); });

            MakeButton(_rootPanel, new Vector2(0.57f, 0.14f), new Vector2(0.78f, 0.24f),
                "復習ノート", new Color(0.16f, 0.22f, 0.38f, 0.96f), new Color(0.55f, 0.78f, 1f), 20,
                () => { _reviewQ = null; _reviewSelected = -1; _screen = ScreenState.Review; RenderScreen(); });

            // 設定＆終了
            MakeButton(_rootPanel, new Vector2(0.16f, 0.05f), new Vector2(0.45f, 0.115f),
                $"じっくりモード（時間なし）：{(_relaxedMode ? "ON" : "OFF")}",
                _relaxedMode ? new Color(0.1f, 0.42f, 0.32f, 0.92f) : new Color(0.12f, 0.15f, 0.24f, 0.92f),
                new Color(0.45f, 0.75f, 0.65f), 15,
                () =>
                {
                    _relaxedMode = !_relaxedMode;
                    PlayerPrefs.SetInt("setting_relaxed", _relaxedMode ? 1 : 0);
                    RenderScreen();
                });

            MakeButton(_rootPanel, new Vector2(0.47f, 0.05f), new Vector2(0.67f, 0.115f),
                $"効果音：{(_soundEnabled ? "ON" : "OFF")}",
                new Color(0.12f, 0.15f, 0.24f, 0.92f), new Color(0.45f, 0.75f, 0.65f), 15,
                () =>
                {
                    _soundEnabled = !_soundEnabled;
                    _sfx.Enabled = _soundEnabled;
                    PlayerPrefs.SetInt("setting_sound", _soundEnabled ? 1 : 0);
                    RenderScreen();
                });

            MakeButton(_rootPanel, new Vector2(0.69f, 0.05f), new Vector2(0.84f, 0.115f),
                "ゲーム終了", new Color(0.38f, 0.12f, 0.16f, 0.92f), new Color(0.9f, 0.45f, 0.5f), 15,
                () => Application.Quit());

            RectTransform cred = MakePanel(_rootPanel, new Vector2(0.01f, 0.005f), new Vector2(0.68f, 0.042f), new Color(0.04f, 0.06f, 0.12f, 0.82f));
            MakeText(cred, $"本アプリは東方Projectの二次創作です。  ／  立ち絵 : くまの巣式 様  ／  Ver.{(_updater != null ? _updater.CurrentVersion : "1.0.0")}", 13, new Color(0.85f, 0.9f, 0.95f), TextAnchor.MiddleLeft);
        }

        // ============================================================
        // 2. 授業マップ画面
        // ============================================================
        private void DrawMap()
        {
            RectTransform header = MakePanel(_rootPanel, new Vector2(0f, 0.89f), new Vector2(1f, 1f), new Color(0.05f, 0.09f, 0.18f, 0.94f), new Color(0.85f, 0.68f, 0.25f));
            MakeText(header, "遅達学園 授業マップ ― どの授業に出る？", 24, new Color(1f, 0.92f, 0.62f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.16f, 0f), new Vector2(0.82f, 1f));
            MakeButton(header, new Vector2(0.02f, 0.18f), new Vector2(0.14f, 0.82f), "← タイトル", new Color(0.18f, 0.22f, 0.34f, 1f), new Color(0.6f, 0.7f, 0.9f), 15,
                () => { _screen = ScreenState.Title; RenderScreen(); });
            MakeButton(header, new Vector2(0.84f, 0.18f), new Vector2(0.98f, 0.82f), "復習ノート", new Color(0.12f, 0.42f, 0.34f, 1f), new Color(0.5f, 0.95f, 0.8f), 15,
                () => { _reviewQ = null; _reviewSelected = -1; _screen = ScreenState.Review; RenderScreen(); });

            for (int i = 0; i < _stages.Count; i++)
            {
                StageData st = _stages[i];
                int col = i % 2;
                int row = i / 2;
                float xMin = col == 0 ? 0.05f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.95f;
                float yMax = row == 0 ? 0.85f : 0.44f;
                float yMin = row == 0 ? 0.48f : 0.07f;

                int stars = PlayerPrefs.GetInt($"stars_{st.Id}", 0);
                string starStr = new string('★', stars) + new string('☆', 3 - stars);

                Color cardBg = st.IsBoss ? new Color(0.24f, 0.09f, 0.18f, 0.92f) : new Color(0.07f, 0.18f, 0.22f, 0.92f);
                Color borderCol = st.IsBoss ? new Color(1f, 0.72f, 0.28f) : new Color(0.35f, 0.88f, 0.76f);

                RectTransform card = MakePanel(_rootPanel, new Vector2(xMin, yMin), new Vector2(xMax, yMax), cardBg, borderCol);
                MakeText(card, $"{st.ChapterTitle}  [{st.LevelLabel}]   {starStr}", 15, new Color(1f, 0.88f, 0.48f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.78f), new Vector2(0.98f, 0.96f));
                MakeText(card, st.Title, 22, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.52f), new Vector2(0.98f, 0.78f));
                MakeText(card, $"{st.Subtitle}\n相手：{st.EnemyName}（HP {st.EnemyMaxHp}）", 15, new Color(0.84f, 0.92f, 0.96f), TextAnchor.UpperLeft, FontStyle.Normal, new Vector2(0.02f, 0.26f), new Vector2(0.98f, 0.52f));

                StageData captured = st;
                MakeButton(card, new Vector2(0.62f, 0.05f), new Vector2(0.96f, 0.24f),
                    "▶ スタート", new Color(0.1f, 0.62f, 0.46f, 1f), new Color(1f, 0.9f, 0.45f), 17,
                    () => StartStage(captured));
            }
        }

        private void StartStage(StageData stage)
        {
            _activeStage = stage;
            _isOutroStory = false;
            _storyIndex = 0;
            _lastChimeKey = "";
            _lastVoiceKey = "";
            _screen = ScreenState.Story;
            RenderScreen();
        }

        // ============================================================
        // 3. ゆっくり茶番劇ストーリー画面
        // ============================================================
        private void DrawStory()
        {
            StoryLineData[] lines = _isOutroStory ? _activeStage.OutroStory : _activeStage.IntroStory;
            if (_storyIndex >= lines.Length)
            {
                FinishStory();
                return;
            }
            StoryLineData line = lines[_storyIndex];

            string chimeKey = $"{_activeStage.Id}_{_isOutroStory}_{_storyIndex}";
            if (_lastChimeKey != chimeKey)
            {
                _lastChimeKey = chimeKey;
                if (!string.IsNullOrEmpty(line.Text) && line.Text.Contains("キーンコーン"))
                {
                    _sfx.PlayChime();
                }
                _sfx.PlayVoice(line.VoiceId);
            }

            RectTransform top = MakePanel(_rootPanel, new Vector2(0.03f, 0.90f), new Vector2(0.56f, 0.97f), new Color(0.06f, 0.22f, 0.16f, 0.92f), new Color(0.9f, 0.7f, 0.25f));
            MakeText(top, _activeStage.Title, 18, new Color(1f, 0.94f, 0.7f), TextAnchor.MiddleLeft);

            MakeButton(_rootPanel, new Vector2(0.83f, 0.90f), new Vector2(0.97f, 0.97f), "スキップ ≫",
                new Color(0.15f, 0.18f, 0.28f, 0.92f), new Color(0.6f, 0.7f, 0.85f), 15, FinishStory);

            // 立ち絵（セリフ枠の上 y:0.34..0.87 に完全分離配置）
            if (!string.IsNullOrEmpty(line.CenterChar))
            {
                MakePortrait(_rootPanel, new Vector2(0.35f, 0.34f), new Vector2(0.65f, 0.87f), line.CenterChar, line.CenterExp);
            }
            else
            {
                if (!string.IsNullOrEmpty(line.LeftChar))
                    MakePortrait(_rootPanel, new Vector2(0.08f, 0.34f), new Vector2(0.38f, 0.87f), line.LeftChar, line.LeftExp);
                if (!string.IsNullOrEmpty(line.RightChar))
                    MakePortrait(_rootPanel, new Vector2(0.62f, 0.34f), new Vector2(0.92f, 0.87f), line.RightChar, line.RightExp, true);
            }

            // セリフウィンドウ（名前タグは枠内上部に収めて立ち絵と被らない）
            RectTransform box = MakePanel(_rootPanel, new Vector2(0.04f, 0.03f), new Vector2(0.96f, 0.32f), new Color(0.04f, 0.07f, 0.14f, 0.94f), new Color(0.92f, 0.72f, 0.25f));
            Color nameBg = line.Speaker == "youmu" ? new Color(0.08f, 0.45f, 0.42f, 1f)
                         : line.Speaker == "reimu" ? new Color(0.62f, 0.14f, 0.22f, 1f)
                         : line.Speaker == "marisa" ? new Color(0.65f, 0.45f, 0.08f, 1f)
                         : new Color(0.25f, 0.28f, 0.36f, 1f);
            RectTransform nameTag = MakePanel(box, new Vector2(0.02f, 0.72f), new Vector2(0.24f, 0.94f), nameBg, new Color(1f, 0.9f, 0.55f));
            MakeText(nameTag, line.SpeakerName, 18, Color.white);

            MakeText(box, line.Text, 22, Color.white, TextAnchor.UpperLeft, FontStyle.Bold, new Vector2(0.02f, 0.22f), new Vector2(0.98f, 0.70f));

            MakeButton(box, new Vector2(0.76f, 0.06f), new Vector2(0.97f, 0.26f),
                $"つぎへ ({_storyIndex + 1}/{lines.Length}) ▶", new Color(0.1f, 0.52f, 0.38f, 1f), new Color(1f, 0.88f, 0.4f), 16,
                () => { _storyIndex++; RenderScreen(); });
        }

        private void FinishStory()
        {
            _sfx.StopChime();
            _sfx.StopVoice();
            _lastVoiceKey = "";
            if (!_isOutroStory)
            {
                _lectureIndex = 0;
                _screen = ScreenState.Lecture;
            }
            else
            {
                _screen = ScreenState.Result;
            }
            RenderScreen();
        }

        // ============================================================
        // 4. 妖夢先生の黒板授業（バトル前の事前解説）
        // ============================================================
        private void DrawLecture()
        {
            LectureSlideData slide = _activeStage.Lecture[_lectureIndex];
            bool isLast = _lectureIndex == _activeStage.Lecture.Length - 1;

            string lecVoiceKey = $"lec_{_activeStage.Id}_{_lectureIndex}";
            if (_lastVoiceKey != lecVoiceKey)
            {
                _lastVoiceKey = lecVoiceKey;
                _sfx.PlayVoiceSequence(slide.YoumuVoiceId, slide.StudentVoiceId);
            }

            RectTransform top = MakePanel(_rootPanel, new Vector2(0.03f, 0.90f), new Vector2(0.70f, 0.97f), new Color(0.06f, 0.24f, 0.17f, 0.94f), new Color(0.95f, 0.76f, 0.28f));
            MakeText(top, $"妖夢先生の黒板授業（{_lectureIndex + 1}/{_activeStage.Lecture.Length}）：{slide.Heading}", 18, new Color(1f, 0.94f, 0.65f), TextAnchor.MiddleLeft);

            MakeButton(_rootPanel, new Vector2(0.72f, 0.90f), new Vector2(0.97f, 0.97f), "説明をとばしてバトルへ ≫",
                new Color(0.18f, 0.20f, 0.30f, 0.94f), new Color(0.6f, 0.75f, 0.95f), 14, StartBattle);

            // 黒板パネル（y: 0.37..0.88）
            RectTransform board = MakePanel(_rootPanel, new Vector2(0.05f, 0.37f), new Vector2(0.95f, 0.88f), new Color(0.06f, 0.24f, 0.17f, 0.95f), new Color(0.72f, 0.48f, 0.18f));
            MakeText(board, $"■ {slide.BoardTitle}", 22, new Color(1f, 0.9f, 0.45f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.83f), new Vector2(0.98f, 0.97f));

            string pointsStr = "";
            for (int i = 0; i < slide.BoardPoints.Length; i++)
                pointsStr += $"({i + 1}) {slide.BoardPoints[i]}\n";
            MakeMathDisplay(board, pointsStr.TrimEnd(), 18, Color.white, TextAnchor.UpperLeft, new Vector2(0.02f, 0.42f), new Vector2(0.98f, 0.82f));

            if (!string.IsNullOrEmpty(slide.ExampleProblem))
            {
                RectTransform ex = MakePanel(board, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.39f), new Color(0.03f, 0.09f, 0.12f, 0.86f), new Color(0.4f, 0.9f, 0.72f));
                string exText = $"{slide.ExampleProblem}\n→ {string.Join(" ／ ", slide.ExampleSteps)}\n★ 答え：{slide.ExampleAnswer}";
                MakeMathDisplay(ex, exText, 17, new Color(0.9f, 1f, 0.85f), TextAnchor.MiddleLeft);
            }

            // 先生＆生徒の掛け合い枠（y: 0.13..0.34、画像とテキストを完全分離）
            RectTransform yBox = MakePanel(_rootPanel, new Vector2(0.05f, 0.13f), new Vector2(0.49f, 0.34f), new Color(0.04f, 0.10f, 0.18f, 0.94f), new Color(0.3f, 0.88f, 0.78f));
            MakePortrait(yBox, new Vector2(0.02f, 0.06f), new Vector2(0.24f, 0.94f), "youmu", slide.YoumuExp);
            MakeText(yBox, $"【妖夢先生】\n{slide.YoumuText}", 15, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.26f, 0.04f), new Vector2(0.98f, 0.96f));

            RectTransform sBox = MakePanel(_rootPanel, new Vector2(0.51f, 0.13f), new Vector2(0.95f, 0.34f), new Color(0.10f, 0.07f, 0.18f, 0.94f), new Color(1f, 0.75f, 0.35f));
            string sName = slide.StudentChar == "reimu" ? "霊夢" : "魔理沙";
            MakeText(sBox, $"【{sName}】\n{slide.StudentText}", 15, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.04f), new Vector2(0.74f, 0.96f));
            MakePortrait(sBox, new Vector2(0.76f, 0.06f), new Vector2(0.98f, 0.94f), slide.StudentChar, slide.StudentExp, true);

            // フッターナビ（y: 0.02..0.105）
            MakeButton(_rootPanel, new Vector2(0.05f, 0.02f), new Vector2(0.26f, 0.105f), "← 前の説明へ",
                new Color(0.16f, 0.20f, 0.30f, 0.95f), new Color(0.5f, 0.6f, 0.8f), 16,
                () => { _lectureIndex--; RenderScreen(); }, _lectureIndex > 0);

            if (isLast)
            {
                MakeButton(_rootPanel, new Vector2(0.60f, 0.02f), new Vector2(0.95f, 0.105f), "⚔ わかった！クイズバトルへ！",
                    new Color(0.10f, 0.62f, 0.44f, 1f), new Color(1f, 0.88f, 0.35f), 19, StartBattle);
            }
            else
            {
                MakeButton(_rootPanel, new Vector2(0.68f, 0.02f), new Vector2(0.95f, 0.105f), "次のポイントへ ▶",
                    new Color(0.12f, 0.54f, 0.42f, 1f), new Color(0.6f, 0.98f, 0.85f), 17,
                    () => { _lectureIndex++; RenderScreen(); });
            }
        }

        // ============================================================
        // 5. 黒猫のウィズ風 3D魔法クイズバトル
        // ============================================================
        private void StartBattle()
        {
            _sfx.StopVoice();
            _lastVoiceKey = "";
            _partyHp = MaxPartyHp;
            _enemyHp = _activeStage.EnemyMaxHp;
            _enemyCountdown = _activeStage.EnemyInterval;
            _chain = 0;
            _maxChain = 0;
            _correctCount = 0;
            _totalAnswered = 0;
            _reimuCharge = 0;
            _marisaCharge = 0;
            _youmuCharge = 0;
            _usedIds.Clear();
            _wrongIds.Clear();
            _inQuestion = false;
            _showingFeedback = false;
            _showingExplanation = false;
            _battleLog = $"黒板の魔法陣から「{_activeStage.EnemyName}」があらわれた！下のパネルを1まい選ぼう！";

            _world3D.ShowEnemy(_activeStage.EnemyArt);
            PickPanels();
            _screen = ScreenState.Battle;
            RenderScreen();
        }

        private void PickPanels()
        {
            _panels.Clear();
            List<MathQuestionData> pool = new List<MathQuestionData>();
            foreach (var q in _activeStage.Questions)
                if (!_usedIds.Contains(q.Id)) pool.Add(q);
            if (pool.Count < 3) pool = new List<MathQuestionData>(_activeStage.Questions);

            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = UnityEngine.Random.Range(0, i + 1);
                var tmp = pool[i]; pool[i] = pool[j]; pool[j] = tmp;
            }
            for (int i = 0; i < Mathf.Min(3, pool.Count); i++)
                _panels.Add((pool[i], pool[i].Color));
        }

        private void DrawBattle()
        {
            // 上部ヘッダー（y: 0.89..1.00）
            RectTransform top = MakePanel(_rootPanel, new Vector2(0f, 0.89f), new Vector2(1f, 1f), new Color(0.04f, 0.07f, 0.14f, 0.92f), new Color(0.85f, 0.68f, 0.25f));
            MakeButton(top, new Vector2(0.015f, 0.18f), new Vector2(0.10f, 0.82f), "戻る", new Color(0.22f, 0.24f, 0.34f, 1f), new Color(0.6f, 0.7f, 0.85f), 15,
                () => { _screen = ScreenState.Map; RenderScreen(); });

            MakeText(top, $"{_activeStage.EnemyName}   [攻撃まであと {_enemyCountdown} 回]", 18, new Color(1f, 0.86f, 0.55f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.12f, 0.52f), new Vector2(0.72f, 0.96f));

            RectTransform eBarBg = MakePanel(top, new Vector2(0.12f, 0.12f), new Vector2(0.68f, 0.48f), new Color(0.12f, 0.14f, 0.22f, 1f), new Color(0.5f, 0.55f, 0.65f));
            MakePanel(eBarBg, Vector2.zero, new Vector2(Mathf.Clamp01((float)_enemyHp / _activeStage.EnemyMaxHp), 1f), new Color(0.92f, 0.28f, 0.36f, 1f));
            MakeText(eBarBg, $"HP {_enemyHp} / {_activeStage.EnemyMaxHp}", 14, Color.white);

            RectTransform chainBox = MakePanel(top, new Vector2(0.76f, 0.16f), new Vector2(0.98f, 0.84f), new Color(0.32f, 0.16f, 0.04f, 0.95f), new Color(1f, 0.78f, 0.25f));
            MakeText(chainBox, $"🔥 {_chain} CHAIN", 20, new Color(1f, 0.92f, 0.45f));

            // ※ y: 0.56..0.88 は3D敵モンスター表示用のクリアスペース！

            // バトルログ（敵のすぐ下 y: 0.50..0.56）
            RectTransform logBox = MakePanel(_rootPanel, new Vector2(0.08f, 0.50f), new Vector2(0.92f, 0.56f), new Color(0.03f, 0.06f, 0.12f, 0.88f), new Color(0.4f, 0.75f, 0.7f));
            MakeText(logBox, _battleLog, 16, new Color(0.92f, 0.98f, 1f));

            // 中央操作エリア（y: 0.21..0.485：パネル選択時は敵と一切被らない！）
            if (!_inQuestion && !_showingFeedback)
            {
                for (int i = 0; i < _panels.Count; i++)
                {
                    var p = _panels[i];
                    float x0 = 0.05f + i * 0.305f;
                    float x1 = x0 + 0.285f;
                    Color pBg = p.color == PanelColor.Yellow ? new Color(0.48f, 0.34f, 0.06f, 0.94f)
                              : p.color == PanelColor.Red ? new Color(0.50f, 0.12f, 0.18f, 0.94f)
                              : p.color == PanelColor.Blue ? new Color(0.10f, 0.28f, 0.52f, 0.94f)
                              : new Color(0.36f, 0.14f, 0.48f, 0.96f);
                    Color pBorder = p.color == PanelColor.Multi ? new Color(1f, 0.88f, 0.32f) : new Color(0.9f, 0.92f, 1f);
                    string bonus = p.color == PanelColor.Yellow ? "きいろ（魔理沙 1.5倍）"
                                 : p.color == PanelColor.Red ? "あか（霊夢 1.5倍）"
                                 : p.color == PanelColor.Blue ? "あお（2人 1.25倍）"
                                 : "にじ色（2人攻撃＋Chain+2!）";
                    string stars = new string('★', p.q.Difficulty) + new string('☆', 3 - p.q.Difficulty);
                    var captured = p;
                    MakeButton(_rootPanel, new Vector2(x0, 0.22f), new Vector2(x1, 0.47f),
                        $"{bonus}\n\n{p.q.Category}\nむずかしさ：{stars}", pBg, pBorder, 18,
                        () => SelectPanel(captured.q, captured.color));
                }
            }
            else if (_inQuestion && _currentQ != null)
            {
                // クイズ出題中は中央にしっかり見やすい問題ボードを展開（y: 0.21..0.86）
                RectTransform qBox = MakePanel(_rootPanel, new Vector2(0.06f, 0.21f), new Vector2(0.94f, 0.86f), new Color(0.04f, 0.09f, 0.16f, 0.96f), new Color(0.95f, 0.78f, 0.3f), true);

                MakeText(qBox, $"【{_currentQ.Category}】", 18, new Color(0.55f, 0.98f, 0.85f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.87f), new Vector2(0.48f, 0.98f));

                if (_relaxedMode)
                {
                    MakeText(qBox, "じっくりモード（時間なし）", 15, new Color(0.6f, 1f, 0.8f), TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(0.52f, 0.87f), new Vector2(0.98f, 0.98f));
                }
                else
                {
                    RectTransform tBg = MakePanel(qBox, new Vector2(0.58f, 0.90f), new Vector2(0.87f, 0.955f), new Color(0.15f, 0.18f, 0.25f, 1f));
                    RectTransform tFill = MakePanel(tBg, Vector2.zero, Vector2.one, new Color(0.25f, 0.82f, 1f, 1f));
                    _timerFill = tFill.GetComponent<Image>();
                    _timerFill.type = Image.Type.Filled;
                    _timerFill.fillMethod = Image.FillMethod.Horizontal;
                    _timerFill.fillAmount = Mathf.Clamp01(_timeLeft / TimeLimit);
                    _timerText = MakeText(qBox, $"{Mathf.CeilToInt(_timeLeft)}秒", 17, Color.white, TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(0.88f, 0.87f), new Vector2(0.98f, 0.98f));
                }

                // 問題文（黒板風カード・分数2段対応）
                RectTransform pCard = MakePanel(qBox, new Vector2(0.03f, 0.50f), new Vector2(0.97f, 0.85f), new Color(0.07f, 0.24f, 0.18f, 0.98f), new Color(0.75f, 0.52f, 0.2f));
                MakeMathDisplay(pCard, _currentQ.Prompt, 22, Color.white, TextAnchor.MiddleCenter);

                // ヒント行
                if (_showHint)
                {
                    RectTransform hCard = MakePanel(qBox, new Vector2(0.03f, 0.39f), new Vector2(0.97f, 0.48f), new Color(0.32f, 0.22f, 0.04f, 0.95f), new Color(1f, 0.82f, 0.3f));
                    MakeMathDisplay(hCard, $"💡 妖夢先生のヒント：{_currentQ.Hint}", 15, new Color(1f, 0.95f, 0.72f), TextAnchor.MiddleCenter);
                }
                else
                {
                    MakeButton(qBox, new Vector2(0.68f, 0.395f), new Vector2(0.97f, 0.48f), "💡 妖夢先生のヒントを見る",
                        new Color(0.28f, 0.20f, 0.06f, 0.95f), new Color(1f, 0.82f, 0.35f), 14,
                        () => { _showHint = true; RenderScreen(); });
                }

                // 4択ボタン
                string[] abcd = { "A", "B", "C", "D" };
                for (int i = 0; i < 4; i++)
                {
                    int idx = i;
                    bool elim = _eliminated.Contains(idx);
                    float cx0 = (i % 2 == 0) ? 0.03f : 0.51f;
                    float cx1 = (i % 2 == 0) ? 0.49f : 0.97f;
                    float cy0 = (i < 2) ? 0.21f : 0.04f;
                    float cy1 = (i < 2) ? 0.36f : 0.19f;
                    MakeButton(qBox, new Vector2(cx0, cy0), new Vector2(cx1, cy1),
                        $"{abcd[idx]}.  {_currentQ.Choices[idx]}",
                        new Color(0.12f, 0.18f, 0.32f, 0.98f), new Color(0.45f, 0.82f, 0.95f), 21,
                        () => SubmitAnswer(idx), !elim, renderFractions: true);
                }
            }
            else if (_showingFeedback && !_showingExplanation && _currentQ != null)
            {
                RectTransform fb = MakePanel(_rootPanel, new Vector2(0.18f, 0.22f), new Vector2(0.82f, 0.48f), new Color(0.06f, 0.24f, 0.17f, 0.96f), new Color(1f, 0.84f, 0.32f), true);
                MakeText(fb, _lastCorrect ? "★ 正解！すごいぞー！ ★" : "おしい！", 26, new Color(1f, 0.92f, 0.45f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.60f), new Vector2(1f, 0.96f));
                MakeMathDisplay(fb, $"答え：{_currentQ.Choices[_currentQ.AnswerIndex]}", 20, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 0.34f), new Vector2(1f, 0.62f));

                MakeButton(fb, new Vector2(0.06f, 0.08f), new Vector2(0.48f, 0.31f), "妖夢先生の説明を見る",
                    new Color(0.14f, 0.24f, 0.38f, 1f), new Color(0.55f, 0.9f, 0.95f), 16,
                    () => { _showingExplanation = true; RenderScreen(); });
                MakeButton(fb, new Vector2(0.52f, 0.08f), new Vector2(0.94f, 0.31f), "次のパネルへ進む ▶",
                    new Color(0.10f, 0.60f, 0.44f, 1f), new Color(1f, 0.88f, 0.38f), 17, NextTurn);
            }

            // 下部パーティHP ＆ 3人の必殺ワザカード（y: 0.01..0.195）
            RectTransform bot = MakePanel(_rootPanel, new Vector2(0.03f, 0.01f), new Vector2(0.97f, 0.195f), new Color(0.04f, 0.07f, 0.15f, 0.94f), new Color(0.82f, 0.65f, 0.24f));
            RectTransform hpBg = MakePanel(bot, new Vector2(0.02f, 0.74f), new Vector2(0.98f, 0.93f), new Color(0.14f, 0.16f, 0.24f, 1f));
            MakePanel(hpBg, Vector2.zero, new Vector2(Mathf.Clamp01((float)_partyHp / MaxPartyHp), 1f),
                _partyHp > 400 ? new Color(0.12f, 0.72f, 0.48f, 1f) : new Color(0.88f, 0.22f, 0.32f, 1f));
            MakeText(hpBg, $"♥ みんなのHP {_partyHp} / {MaxPartyHp}   （正解 {_correctCount} / {_totalAnswered} 問）", 14, Color.white);

            MakeSkillCard(bot, new Vector2(0.02f, 0.08f), new Vector2(0.33f, 0.68f), "reimu", "霊夢ワザ", "2択消去＋HP回復", _reimuCharge, 2, new Color(0.45f, 0.12f, 0.20f, 0.95f), UseReimuSkill);
            MakeSkillCard(bot, new Vector2(0.345f, 0.08f), new Vector2(0.655f, 0.68f), "marisa", "魔理沙ワザ", "260ダメ魔法＋ヒント", _marisaCharge, 3, new Color(0.45f, 0.32f, 0.06f, 0.95f), UseMarisaSkill);
            MakeSkillCard(bot, new Vector2(0.67f, 0.08f), new Vector2(0.98f, 0.68f), "youmu", "妖夢先生", "にじ色変換／時間回復", _youmuCharge, 2, new Color(0.08f, 0.36f, 0.34f, 0.95f), UseYoumuSkill);

            if (_showingExplanation && _currentQ != null)
            {
                DrawExplanationOverlay(_currentQ, _lastSelected, _lastCorrect, NextTurn, _partyHp <= 0 ? "結果を見る" : "次へ進む ▶");
            }
        }

        private void MakeSkillCard(Transform parent, Vector2 aMin, Vector2 aMax, string charId, string title, string desc, int charge, int need, Color activeBg, Action onUse)
        {
            bool ready = charge >= need;
            RectTransform card = MakePanel(parent, aMin, aMax, ready ? activeBg : new Color(0.10f, 0.12f, 0.18f, 0.88f), ready ? new Color(1f, 0.88f, 0.35f) : new Color(0.32f, 0.36f, 0.45f), true);
            Button btn = card.gameObject.AddComponent<Button>();
            btn.interactable = ready;
            btn.onClick.AddListener(() => onUse());
            MakePortrait(card, new Vector2(0.02f, 0.06f), new Vector2(0.24f, 0.94f), charId, ready ? "happy" : "normal");
            string status = ready ? "★ つかえる！" : $"チャージ {charge}/{need}";
            MakeText(card, $"{title} [{status}]\n{desc}", 14, ready ? Color.white : new Color(0.65f, 0.7f, 0.78f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.26f, 0.04f), new Vector2(0.98f, 0.96f), 6, 4);
        }

        private void SelectPanel(MathQuestionData q, PanelColor color)
        {
            _sfx.PlayPanel();
            _currentQ = q;
            _currentColor = color;
            _eliminated.Clear();
            _showHint = false;
            _timeLeft = TimeLimit;
            _inQuestion = true;
            _showingFeedback = false;
            RenderScreen();
        }

        private void SubmitAnswer(int selectedIdx)
        {
            if (!_inQuestion || _currentQ == null) return;
            _inQuestion = false;
            _lastSelected = selectedIdx;
            _lastCorrect = selectedIdx == _currentQ.AnswerIndex;
            _usedIds.Add(_currentQ.Id);
            _totalAnswered++;

            int att = PlayerPrefs.GetInt($"q_att_{_currentQ.Id}", 0) + 1;
            int cor = PlayerPrefs.GetInt($"q_cor_{_currentQ.Id}", 0) + (_lastCorrect ? 1 : 0);
            PlayerPrefs.SetInt($"q_att_{_currentQ.Id}", att);
            PlayerPrefs.SetInt($"q_cor_{_currentQ.Id}", cor);
            PlayerPrefs.SetInt($"q_last_{_currentQ.Id}", _lastCorrect ? 1 : 0);

            if (_lastCorrect)
            {
                _sfx.PlayCorrect();
                _sfx.PlayMagic();
                _correctCount++;
                _chain += (_currentColor == PanelColor.Multi ? 2 : 1);
                if (_chain > _maxChain) _maxChain = _chain;
                _reimuCharge = Mathf.Min(2, _reimuCharge + 1);
                _marisaCharge = Mathf.Min(3, _marisaCharge + 1);
                _youmuCharge = Mathf.Min(2, _youmuCharge + 1);

                float mult = _currentColor == PanelColor.Multi ? 1.75f : _currentColor == PanelColor.Blue ? 1.25f : 1.45f;
                int dmg = Mathf.RoundToInt((135 + _currentQ.Difficulty * 25) * mult * (1f + _chain * 0.15f));
                _enemyHp = Mathf.Max(0, _enemyHp - dmg);

                Color boltCol = _currentColor == PanelColor.Yellow ? new Color(1f, 0.85f, 0.2f)
                              : _currentColor == PanelColor.Red ? new Color(1f, 0.3f, 0.4f)
                              : _currentColor == PanelColor.Blue ? new Color(0.3f, 0.85f, 1f)
                              : new Color(1f, 0.55f, 1f);
                _world3D.PlayMagicAttackEffect(boltCol, _currentColor == PanelColor.Multi);
                _battleLog = $"正解！魔法攻撃で {_activeStage.EnemyName} に {dmg} ダメージ！（{_chain} CHAIN）";

                if (_enemyHp <= 0)
                {
                    FinishBattle(true);
                    return;
                }

                _enemyCountdown--;
                if (_enemyCountdown <= 0)
                {
                    _partyHp = Mathf.Max(0, _partyHp - _activeStage.EnemyAttack);
                    _enemyCountdown = _activeStage.EnemyInterval;
                    _world3D.TriggerCameraShake(0.24f, 0.3f);
                    _battleLog = $"正解で {dmg} ダメージ！でもモンスターの攻撃で {_activeStage.EnemyAttack} ダメージをうけた！";
                    if (_partyHp <= 0)
                    {
                        FinishBattle(false);
                        return;
                    }
                }
                _showingFeedback = true;
                _showingExplanation = false;
            }
            else
            {
                _sfx.PlayWrong();
                _chain = 0;
                if (!_wrongIds.Contains(_currentQ.Id)) _wrongIds.Add(_currentQ.Id);
                _partyHp = Mathf.Max(0, _partyHp - _activeStage.EnemyAttack);
                _enemyCountdown = _activeStage.EnemyInterval;
                _world3D.TriggerCameraShake(0.28f, 0.35f);
                _battleLog = selectedIdx < 0
                    ? $"時間切れ…！{_activeStage.EnemyAttack} ダメージをうけた！"
                    : $"ざんねん…！{_activeStage.EnemyAttack} ダメージをうけた！";
                _showingFeedback = true;
                _showingExplanation = true;
            }
            RenderScreen();
        }

        private void NextTurn()
        {
            _showingExplanation = false;
            _showingFeedback = false;
            if (_partyHp <= 0) { FinishBattle(false); return; }
            if (_enemyHp <= 0) { FinishBattle(true); return; }
            PickPanels();
            RenderScreen();
        }

        private void UseReimuSkill()
        {
            if (_reimuCharge < 2) return;
            _sfx.PlaySkill();
            _reimuCharge = 0;
            _partyHp = Mathf.Min(MaxPartyHp, _partyHp + 220);
            if (_inQuestion && _currentQ != null)
            {
                List<int> wrongs = new List<int>();
                for (int i = 0; i < 4; i++) if (i != _currentQ.AnswerIndex) wrongs.Add(i);
                _eliminated.Add(wrongs[0]);
                _eliminated.Add(wrongs[1]);
                _battleLog = "霊夢のひみつワザ発動！間違いを2つ消して、HPを220回復した！";
            }
            else
            {
                _battleLog = "霊夢のひみつワザ発動！みんなのHPを220回復した！";
            }
            RenderScreen();
        }

        private void UseMarisaSkill()
        {
            if (_marisaCharge < 3) return;
            _sfx.PlaySkill();
            _marisaCharge = 0;
            _enemyHp = Mathf.Max(0, _enemyHp - 260);
            _world3D.PlayMagicAttackEffect(new Color(1f, 0.92f, 0.25f), true);
            if (_inQuestion) _showHint = true;
            _battleLog = "魔理沙のスター魔法発動！260の大ダメージ＆ヒントが出た！";
            if (_enemyHp <= 0) { FinishBattle(true); return; }
            RenderScreen();
        }

        private void UseYoumuSkill()
        {
            if (_youmuCharge < 2) return;
            _sfx.PlaySkill();
            _youmuCharge = 0;
            if (!_inQuestion)
            {
                for (int i = 0; i < _panels.Count; i++)
                    _panels[i] = (_panels[i].q, PanelColor.Multi);
                _battleLog = "妖夢先生の黒板魔法発動！全部のパネルが「にじ色パネル」になった！";
            }
            else
            {
                _showHint = true;
                _timeLeft = TimeLimit;
                _battleLog = "妖夢先生のアドバイス発動！ヒントが出て、残り時間がまんたんになった！";
            }
            RenderScreen();
        }

        private void FinishBattle(bool won)
        {
            _lastWon = won;
            int acc = _totalAnswered > 0 ? Mathf.RoundToInt(100f * _correctCount / _totalAnswered) : 0;
            _lastStars = 0;
            if (won)
            {
                _sfx.PlayVictory();
                _lastStars = 1;
                if (acc >= 80) _lastStars = 2;
                if (_wrongIds.Count == 0 && _partyHp >= MaxPartyHp / 2) _lastStars = 3;
                int prevStars = PlayerPrefs.GetInt($"stars_{_activeStage.Id}", 0);
                if (_lastStars > prevStars) PlayerPrefs.SetInt($"stars_{_activeStage.Id}", _lastStars);
                PlayerPrefs.Save();

                _isOutroStory = true;
                _storyIndex = 0;
                _screen = ScreenState.Story;
            }
            else
            {
                PlayerPrefs.Save();
                _screen = ScreenState.Result;
            }
            RenderScreen();
        }

        private void DrawExplanationOverlay(MathQuestionData q, int selected, bool isCorrect, Action onContinue, string btnLabel)
        {
            string expVoiceKey = $"exp_{q.Id}_{_totalAnswered}_{selected}";
            if (_lastVoiceKey != expVoiceKey)
            {
                _lastVoiceKey = expVoiceKey;
                _sfx.PlayVoice(q.CommentVoiceId);
            }

            RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.74f), null, true);
            RectTransform modal = MakePanel(dim, new Vector2(0.12f, 0.06f), new Vector2(0.88f, 0.94f), new Color(0.05f, 0.09f, 0.16f, 0.98f), new Color(0.95f, 0.76f, 0.28f));

            RectTransform hdr = MakePanel(modal, new Vector2(0f, 0.87f), new Vector2(1f, 1f), isCorrect ? new Color(0.08f, 0.42f, 0.32f, 1f) : new Color(0.52f, 0.12f, 0.20f, 1f));
            MakeText(hdr, isCorrect ? "★ 正解！黒板でふりかえろう！" : "おしい！黒板で解き方を確認しよう！", 22, Color.white);

            MakeMathDisplay(modal, q.Prompt, 18, new Color(0.9f, 0.96f, 1f), TextAnchor.MiddleLeft, new Vector2(0.03f, 0.70f), new Vector2(0.97f, 0.85f));

            string ansInfo = $"正解：{q.Choices[q.AnswerIndex]}    ／    選んだ答え：{(selected >= 0 ? q.Choices[selected] : "時間切れ")}";
            RectTransform ansBox = MakePanel(modal, new Vector2(0.03f, 0.60f), new Vector2(0.97f, 0.69f), new Color(0.08f, 0.22f, 0.18f, 0.92f), new Color(0.4f, 0.9f, 0.7f));
            MakeMathDisplay(ansBox, ansInfo, 17, new Color(1f, 0.94f, 0.62f), TextAnchor.MiddleCenter);

            RectTransform stepBox = MakePanel(modal, new Vector2(0.03f, 0.29f), new Vector2(0.97f, 0.58f), new Color(0.06f, 0.22f, 0.16f, 0.96f), new Color(0.76f, 0.52f, 0.2f));
            MakeMathDisplay(stepBox, "【黒板メモ：途中の式と考え方】\n" + string.Join("\n", q.ExplanationSteps), 16, Color.white, TextAnchor.UpperLeft);

            RectTransform yBox = MakePanel(modal, new Vector2(0.03f, 0.13f), new Vector2(0.97f, 0.27f), new Color(0.05f, 0.16f, 0.20f, 0.96f), new Color(0.35f, 0.88f, 0.8f));
            MakePortrait(yBox, new Vector2(0.01f, 0.06f), new Vector2(0.14f, 0.94f), "youmu", isCorrect ? "happy" : "normal");
            MakeText(yBox, $"【妖夢先生のワンポイント】\n{q.YoumuComment}", 16, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.16f, 0.04f), new Vector2(0.98f, 0.96f));

            MakeButton(modal, new Vector2(0.66f, 0.02f), new Vector2(0.97f, 0.11f), btnLabel,
                new Color(0.10f, 0.60f, 0.44f, 1f), new Color(1f, 0.88f, 0.38f), 18, () => { _sfx.StopVoice(); onContinue(); });
        }

        // ============================================================
        // 6. 結果画面
        // ============================================================
        private void DrawResult()
        {
            RectTransform card = MakePanel(_rootPanel, new Vector2(0.16f, 0.08f), new Vector2(0.84f, 0.92f), new Color(0.05f, 0.09f, 0.16f, 0.95f), new Color(0.95f, 0.78f, 0.28f));
            MakeText(card, _lastWon ? "★ ステージクリア！ ★" : "おしくもまけてしまった…", 34, _lastWon ? new Color(1f, 0.9f, 0.4f) : new Color(1f, 0.5f, 0.55f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.80f), new Vector2(1f, 0.96f));

            string stars = new string('★', _lastStars) + new string('☆', 3 - _lastStars);
            MakeText(card, stars, 40, new Color(1f, 0.84f, 0.25f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.66f), new Vector2(1f, 0.80f));

            int acc = _totalAnswered > 0 ? Mathf.RoundToInt(100f * _correctCount / _totalAnswered) : 0;
            RectTransform stat = MakePanel(card, new Vector2(0.07f, 0.48f), new Vector2(0.93f, 0.64f), new Color(0.08f, 0.14f, 0.24f, 0.92f), new Color(0.45f, 0.75f, 0.9f));
            MakeText(stat, $"正解率：{acc}% ({_correctCount}/{_totalAnswered}問)    ／    最大連続：{_maxChain} CHAIN    ／    残りHP：{_partyHp}", 18, Color.white);

            RectTransform yBox = MakePanel(card, new Vector2(0.07f, 0.24f), new Vector2(0.93f, 0.44f), new Color(0.06f, 0.20f, 0.18f, 0.94f), new Color(0.35f, 0.88f, 0.78f));
            MakePortrait(yBox, new Vector2(0.02f, 0.06f), new Vector2(0.20f, 0.94f), "youmu", _lastWon ? "happy" : "troubled");
            string msg = _lastWon
                ? "はなまる満点の大かつやくでした！次の授業もこの調子でがんばろう！"
                : "だいじょうぶ！算数は解き直すとぐんと上手になるよ！復習ノートやじっくりモードで再チャレンジしよう！";
            MakeText(yBox, $"【妖夢先生】\n{msg}", 17, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.22f, 0.04f), new Vector2(0.98f, 0.96f));

            MakeButton(card, new Vector2(0.07f, 0.06f), new Vector2(0.48f, 0.19f), "マップへ戻る",
                new Color(0.10f, 0.58f, 0.44f, 1f), new Color(1f, 0.88f, 0.38f), 19,
                () => { _screen = ScreenState.Map; RenderScreen(); });
            MakeButton(card, new Vector2(0.52f, 0.06f), new Vector2(0.93f, 0.19f), "もう一度チャレンジ",
                new Color(0.18f, 0.24f, 0.38f, 1f), new Color(0.55f, 0.82f, 1f), 19, StartBattle);
        }

        // ============================================================
        // 7. 復習ノート画面
        // ============================================================
        private void DrawReview()
        {
            RectTransform header = MakePanel(_rootPanel, new Vector2(0f, 0.89f), new Vector2(1f, 1f), new Color(0.05f, 0.09f, 0.18f, 0.94f), new Color(0.85f, 0.68f, 0.25f));
            MakeText(header, "妖夢先生の 復習ノート（間違えた問題を解き直そう！）", 22, new Color(1f, 0.92f, 0.62f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.16f, 0f), new Vector2(0.98f, 1f));
            MakeButton(header, new Vector2(0.02f, 0.18f), new Vector2(0.14f, 0.82f), "← 戻る", new Color(0.18f, 0.22f, 0.34f, 1f), new Color(0.6f, 0.7f, 0.9f), 15,
                () => { _screen = ScreenState.Map; RenderScreen(); });

            List<MathQuestionData> list = new List<MathQuestionData>();
            foreach (var kv in _allQuestions)
            {
                if (PlayerPrefs.GetInt($"q_att_{kv.Key}", 0) > 0 && PlayerPrefs.GetInt($"q_last_{kv.Key}", 1) == 0)
                    list.Add(kv.Value);
            }
            if (list.Count == 0)
            {
                foreach (var kv in _allQuestions)
                {
                    list.Add(kv.Value);
                    if (list.Count >= 6) break;
                }
            }

            RectTransform info = MakePanel(_rootPanel, new Vector2(0.06f, 0.79f), new Vector2(0.94f, 0.86f), new Color(0.06f, 0.20f, 0.16f, 0.92f), new Color(0.4f, 0.9f, 0.75f));
            MakeText(info, "解き直したい問題を選んでね！（間違えた問題が優先して出るよ）", 16, Color.white);

            int showCount = Mathf.Min(6, list.Count);
            for (int i = 0; i < showCount; i++)
            {
                MathQuestionData q = list[i];
                int col = i % 2;
                int row = i / 2;
                float x0 = col == 0 ? 0.06f : 0.51f;
                float x1 = col == 0 ? 0.49f : 0.94f;
                float y1 = 0.76f - row * 0.23f;
                float y0 = y1 - 0.20f;
                MathQuestionData captured = q;
                MakeButton(_rootPanel, new Vector2(x0, y0), new Vector2(x1, y1),
                    $"【{q.Category}】\n{q.Prompt}", new Color(0.08f, 0.14f, 0.24f, 0.94f), new Color(0.5f, 0.8f, 0.95f), 15,
                    () => { _reviewQ = captured; _reviewSelected = -1; RenderScreen(); });
            }

            if (_reviewQ != null && _reviewSelected < 0)
            {
                RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.74f), null, true);
                RectTransform box = MakePanel(dim, new Vector2(0.16f, 0.18f), new Vector2(0.84f, 0.82f), new Color(0.05f, 0.10f, 0.18f, 0.98f), new Color(1f, 0.82f, 0.3f));
                MakeMathDisplay(box, $"【復習：{_reviewQ.Category}】\n\n{_reviewQ.Prompt}", 20, Color.white, TextAnchor.MiddleCenter, new Vector2(0.04f, 0.50f), new Vector2(0.96f, 0.94f));

                string[] abcd = { "A", "B", "C", "D" };
                for (int i = 0; i < 4; i++)
                {
                    int idx = i;
                    float cx0 = (i % 2 == 0) ? 0.05f : 0.52f;
                    float cx1 = (i % 2 == 0) ? 0.48f : 0.95f;
                    float cy0 = (i < 2) ? 0.28f : 0.08f;
                    float cy1 = (i < 2) ? 0.44f : 0.24f;
                    MakeButton(box, new Vector2(cx0, cy0), new Vector2(cx1, cy1),
                        $"{abcd[idx]}.  {_reviewQ.Choices[idx]}", new Color(0.12f, 0.20f, 0.34f, 1f), new Color(0.5f, 0.85f, 1f), 19,
                        () =>
                        {
                            _reviewSelected = idx;
                            bool ok = idx == _reviewQ.AnswerIndex;
                            if (ok) _sfx.PlayCorrect(); else _sfx.PlayWrong();
                            PlayerPrefs.SetInt($"q_last_{_reviewQ.Id}", ok ? 1 : 0);
                            PlayerPrefs.Save();
                            RenderScreen();
                        }, true, renderFractions: true);
                }
            }
            else if (_reviewQ != null && _reviewSelected >= 0)
            {
                DrawExplanationOverlay(_reviewQ, _reviewSelected, _reviewSelected == _reviewQ.AnswerIndex,
                    () => { _reviewQ = null; _reviewSelected = -1; RenderScreen(); }, "復習リストへ戻る");
            }
        }
    }
}

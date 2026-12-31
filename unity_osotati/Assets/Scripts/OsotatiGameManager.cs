using System;
using System.Collections;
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

        // ぷよぷよ風 9-slice 丸角ぷっくりスプライト
        private Sprite _glossyCardSprite;
        private Sprite _glossyBtnSprite;
        private Sprite _pillSprite;

        // アップデート通知状態
        private RemoteVersionInfo _pendingUpdate;
        private bool _isDownloadingUpdate;
        private string _updateStatusMsg = "";
        private Text _updateProgressText;

        private List<StageData> _stages;
        private readonly Dictionary<string, MathQuestionData> _allQuestions = new Dictionary<string, MathQuestionData>();
        private readonly Dictionary<string, Sprite> _charSpriteCache = new Dictionary<string, Sprite>();
        private readonly Dictionary<string, Sprite> _diagramSpriteCache = new Dictionary<string, Sprite>();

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
        private const float TimeLimit = 90f;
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

        // フォント高解像度化（くっきり見やすいゴシック体を52px基準で生成）
        private Canvas _fxCanvas;
        private Transform _fxRoot;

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
                new[] { "Meiryo UI", "Meiryo", "BIZ UDPGothic", "Yu Gothic UI", "MS UI Gothic", "Arial" }, 52);

            _glossyCardSprite = CreatePuyoSprite(128, 28, 6, true);
            _glossyBtnSprite = CreatePuyoSprite(128, 34, 6, true);
            _pillSprite = CreatePuyoSprite(128, 46, 5, true);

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

            _updater.CheckForUpdates(info =>
            {
                _pendingUpdate = info;
                _isDownloadingUpdate = false;
                _updateStatusMsg = "";
                RenderScreen();
            });
        }

        /// <summary>
        /// ぷよぷよ風の角丸＋太め白フチ＋上部のツヤツヤ光沢＋下部の立体影を持つ 9-slice スプライトを生成
        /// </summary>
        private static Sprite CreatePuyoSprite(int size, int radius, int borderPx, bool glossy)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // 角丸の符号付き距離
                    float dx = Mathf.Max(0f, Mathf.Max(radius - x, x - (size - 1 - radius)));
                    float dy = Mathf.Max(0f, Mathf.Max(radius - y, y - (size - 1 - radius)));
                    float dist = Mathf.Sqrt(dx * dx + dy * dy);

                    if (dist > radius + 0.5f)
                    {
                        px[y * size + x] = Color.clear;
                        continue;
                    }

                    float aa = Mathf.Clamp01((radius + 0.5f - dist));
                    float v = (float)y / (size - 1); // 0=下, 1=上

                    if (dist > radius - borderPx)
                    {
                        // くっきり白フチ（ぷよぷよポップ枠）
                        px[y * size + x] = new Color(1f, 1f, 1f, aa);
                    }
                    else
                    {
                        float shade = 1.0f;
                        if (glossy)
                        {
                            // 上半分にキャンディのようなツヤハイライト、下縁にぷっくり影
                            if (v > 0.54f)
                            {
                                float gloss = Mathf.Lerp(0.10f, 0.34f, (v - 0.54f) / 0.46f);
                                shade = 1.0f + gloss;
                            }
                            else if (v < 0.20f)
                            {
                                shade = Mathf.Lerp(0.76f, 1.0f, v / 0.20f);
                            }
                        }
                        px[y * size + x] = new Color(Mathf.Min(1.25f, shade), Mathf.Min(1.25f, shade), Mathf.Min(1.25f, shade), aa);
                    }
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            int b = Mathf.Min(radius + 2, size / 2 - 2);
            return Sprite.Create(tex, new Rect(0, 0, size, size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect, new Vector4(b, b, b, b));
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

            // ダメージポップアップ・画面フラッシュ専用の最前面オーバーレイCanvas（画面再描画でも消えない）
            GameObject fxObj = new GameObject("FxCanvas");
            _fxCanvas = fxObj.AddComponent<Canvas>();
            _fxCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
            _fxCanvas.sortingOrder = 50;
            CanvasScaler fxScaler = fxObj.AddComponent<CanvasScaler>();
            fxScaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            fxScaler.referenceResolution = new Vector2(1280f, 720f);
            fxScaler.matchWidthOrHeight = 0.5f;
            GameObject fxRoot = new GameObject("FxRoot");
            fxRoot.transform.SetParent(fxObj.transform, false);
            RectTransform frt = fxRoot.AddComponent<RectTransform>();
            frt.anchorMin = Vector2.zero;
            frt.anchorMax = Vector2.one;
            frt.offsetMin = Vector2.zero;
            frt.offsetMax = Vector2.zero;
            _fxRoot = fxRoot.transform;
        }

        private void ShowScreenFlash(Color color, float duration = 0.32f)
        {
            StartCoroutine(ScreenFlashRoutine(color, duration));
        }

        private IEnumerator ScreenFlashRoutine(Color color, float duration)
        {
            if (_fxRoot == null) yield break;
            GameObject go = new GameObject("Flash");
            go.transform.SetParent(_fxRoot, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.color = color;
            img.raycastTarget = false;

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                Color c = color;
                c.a = Mathf.Lerp(color.a, 0f, t / duration);
                img.color = c;
                yield return null;
            }
            Destroy(go);
        }

        private void ShowFloatingBanner(string message, Color color, Vector2 startAnchor, float fontSize = 44f, float duration = 0.95f)
        {
            StartCoroutine(FloatingBannerRoutine(message, color, startAnchor, fontSize, duration));
        }

        private IEnumerator FloatingBannerRoutine(string message, Color color, Vector2 startAnchor, float fontSize, float duration)
        {
            if (_fxRoot == null) yield break;
            GameObject go = new GameObject("FloatBanner");
            go.transform.SetParent(_fxRoot, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = startAnchor - new Vector2(0.30f, 0.08f);
            rt.anchorMax = startAnchor + new Vector2(0.30f, 0.08f);
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Text txt = go.AddComponent<Text>();
            txt.font = _jpFont;
            txt.text = message;
            txt.fontSize = Mathf.RoundToInt(fontSize);
            txt.fontStyle = FontStyle.Bold;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.horizontalOverflow = HorizontalWrapMode.Overflow;
            txt.verticalOverflow = VerticalWrapMode.Overflow;
            txt.raycastTarget = false;

            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(0.04f, 0.04f, 0.08f, 0.96f);
            ol.effectDistance = new Vector2(2.6f, -2.6f);

            float t = 0f;
            while (t < duration)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / duration);
                float scale = u < 0.18f ? Mathf.Lerp(0.6f, 1.25f, u / 0.18f) : Mathf.Lerp(1.25f, 1.0f, (u - 0.18f) / 0.82f);
                rt.localScale = Vector3.one * scale;
                float dy = Mathf.Lerp(0f, 0.10f, u);
                rt.anchorMin = startAnchor + new Vector2(-0.30f, -0.08f + dy);
                rt.anchorMax = startAnchor + new Vector2(0.30f, 0.08f + dy);
                Color c = color;
                c.a = u > 0.65f ? Mathf.Lerp(1f, 0f, (u - 0.65f) / 0.35f) : 1f;
                txt.color = c;
                yield return null;
            }
            Destroy(go);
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

        // ============================================================
        // ぷよぷよ風ポップUIヘルパー（角丸・ツヤ・太白フチ・大きめ文字）
        // ============================================================
        private RectTransform MakePanel(Transform parent, Vector2 anchorMin, Vector2 anchorMax, Color bg, Color? border = null, bool blockRaycast = false, bool rounded = true, bool pill = false)
        {
            GameObject go = new GameObject("PuyoPanel");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = go.AddComponent<Image>();
            img.color = bg;
            img.raycastTarget = blockRaycast;
            if (rounded)
            {
                img.sprite = pill ? _pillSprite : _glossyCardSprite;
                img.type = Image.Type.Sliced;
            }

            if (border.HasValue)
            {
                Outline ol = go.AddComponent<Outline>();
                ol.effectColor = border.Value;
                ol.effectDistance = new Vector2(3f, -3f);
            }
            if (rounded)
            {
                Shadow sh = go.AddComponent<Shadow>();
                sh.effectColor = new Color(0f, 0f, 0f, 0.35f);
                sh.effectDistance = new Vector2(0f, -5f);
            }
            return rt;
        }

        private Text MakeText(Transform parent, string content, int maxSize, Color color,
            TextAnchor align = TextAnchor.MiddleCenter, FontStyle style = FontStyle.Bold,
            Vector2? anchorMin = null, Vector2? anchorMax = null, int padX = 12, int padY = 6)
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
            t.resizeTextMinSize = Mathf.Min(maxSize, 15);
            t.resizeTextMaxSize = maxSize;
            t.color = color;
            t.alignment = align;
            t.fontStyle = style;
            t.horizontalOverflow = HorizontalWrapMode.Wrap;
            t.verticalOverflow = VerticalWrapMode.Truncate;
            t.raycastTarget = false;

            // くっきり濃い縁取り（シャープで読みやすい）
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(0.04f, 0.06f, 0.14f, 0.95f);
            ol.effectDistance = new Vector2(1.4f, -1.4f);
            Shadow sh = go.AddComponent<Shadow>();
            sh.effectColor = new Color(0f, 0f, 0f, 0.55f);
            sh.effectDistance = new Vector2(2.2f, -2.2f);
            return t;
        }

        private Button MakeButton(Transform parent, Vector2 anchorMin, Vector2 anchorMax, string label, Color bg, Color border, int fontSize, Action onClick, bool interactable = true, bool renderFractions = false)
        {
            RectTransform rt = MakePanel(parent, anchorMin, anchorMax,
                interactable ? bg : new Color(0.28f, 0.32f, 0.40f, 0.78f),
                border, true, rounded: true, pill: false);

            Image img = rt.GetComponent<Image>();
            img.sprite = _glossyBtnSprite;

            Button btn = rt.gameObject.AddComponent<Button>();
            btn.interactable = interactable;
            ColorBlock cb = btn.colors;
            cb.highlightedColor = new Color(1.12f, 1.12f, 1.12f, 1f);
            cb.pressedColor = new Color(0.86f, 0.86f, 0.86f, 1f);
            btn.colors = cb;
            btn.onClick.AddListener(() => { _sfx.PlayClick(); onClick(); });

            if (renderFractions && HasFraction(label))
                MakeMathDisplay(rt, label, fontSize, interactable ? Color.white : new Color(0.75f, 0.78f, 0.85f), TextAnchor.MiddleCenter);
            else
                MakeText(rt, label, fontSize, interactable ? Color.white : new Color(0.75f, 0.78f, 0.85f));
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
            int effectiveSize = lines.Length >= 5 ? Mathf.Max(16, fontSize - 3)
                              : lines.Length >= 3 ? Mathf.Max(18, fontSize - 2)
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
                        AddInlineText(row.transform, rawLine.Substring(lastIdx, m.Index - lastIdx), effectiveSize, color);
                    AddStackedFraction(row.transform, m.Groups["num"].Value, m.Groups["den"].Value, effectiveSize, color);
                    lastIdx = m.Index + m.Length;
                }
                if (lastIdx < rawLine.Length)
                    AddInlineText(row.transform, rawLine.Substring(lastIdx), effectiveSize, color);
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
            Outline ol = go.AddComponent<Outline>();
            ol.effectColor = new Color(0.05f, 0.08f, 0.16f, 0.88f);
            ol.effectDistance = new Vector2(1.5f, -1.5f);
            ContentSizeFitter csf = go.AddComponent<ContentSizeFitter>();
            csf.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
            csf.verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        }

        private void AddStackedFraction(Transform parent, string num, string den, int fontSize, Color color)
        {
            int fracFont = Mathf.Max(15, Mathf.RoundToInt(fontSize * 0.82f));
            int maxChars = Mathf.Max(num.Length, den.Length);
            float fracWidth = Mathf.Max(fracFont * 1.4f, maxChars * fracFont * 0.78f + 12f);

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

            GameObject numObj = new GameObject("Num");
            numObj.transform.SetParent(frac.transform, false);
            numObj.AddComponent<RectTransform>().sizeDelta = new Vector2(fracWidth, fracFont * 1.05f);
            Text nt = numObj.AddComponent<Text>();
            nt.font = _jpFont; nt.text = num; nt.fontSize = fracFont; nt.fontStyle = FontStyle.Bold;
            nt.color = color; nt.alignment = TextAnchor.MiddleCenter;
            nt.horizontalOverflow = HorizontalWrapMode.Overflow; nt.verticalOverflow = VerticalWrapMode.Overflow;
            nt.raycastTarget = false;
            Outline nol = numObj.AddComponent<Outline>(); nol.effectColor = new Color(0.05f, 0.08f, 0.16f, 0.88f); nol.effectDistance = new Vector2(1.4f, -1.4f);

            GameObject barObj = new GameObject("Bar");
            barObj.transform.SetParent(frac.transform, false);
            barObj.AddComponent<RectTransform>().sizeDelta = new Vector2(fracWidth, 2.8f);
            Image barImg = barObj.AddComponent<Image>(); barImg.color = color; barImg.raycastTarget = false;

            GameObject denObj = new GameObject("Den");
            denObj.transform.SetParent(frac.transform, false);
            denObj.AddComponent<RectTransform>().sizeDelta = new Vector2(fracWidth, fracFont * 1.05f);
            Text dt = denObj.AddComponent<Text>();
            dt.font = _jpFont; dt.text = den; dt.fontSize = fracFont; dt.fontStyle = FontStyle.Bold;
            dt.color = color; dt.alignment = TextAnchor.MiddleCenter;
            dt.horizontalOverflow = HorizontalWrapMode.Overflow; dt.verticalOverflow = VerticalWrapMode.Overflow;
            dt.raycastTarget = false;
            Outline dol = denObj.AddComponent<Outline>(); dol.effectColor = new Color(0.05f, 0.08f, 0.16f, 0.88f); dol.effectDistance = new Vector2(1.4f, -1.4f);
        }

        private Sprite GetDiagramSprite(string resourcePath)
        {
            if (string.IsNullOrEmpty(resourcePath)) return null;
            if (_diagramSpriteCache.TryGetValue(resourcePath, out Sprite sp)) return sp;
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex != null)
            {
                sp = Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f));
                _diagramSpriteCache[resourcePath] = sp;
            }
            return sp;
        }

        private void MakeDiagramImage(Transform parent, Vector2 anchorMin, Vector2 anchorMax, string resourcePath)
        {
            Sprite sp = GetDiagramSprite(resourcePath);
            if (sp == null) return;
            GameObject go = new GameObject("DiagramImg");
            go.transform.SetParent(parent, false);
            RectTransform rt = go.AddComponent<RectTransform>();
            rt.anchorMin = anchorMin;
            rt.anchorMax = anchorMax;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;
            Image img = go.AddComponent<Image>();
            img.sprite = sp;
            img.preserveAspect = true;
            img.raycastTarget = false;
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
            img.preserveAspect = true;
            img.raycastTarget = false;

            if (flip) rt.localScale = new Vector3(-1f, 1f, 1f);
        }

        // ============================================================
        // 1. タイトル画面（ぷよぷよ風ポップ＆大きめ文字）
        // ============================================================
        private void DrawTitle()
        {
            RectTransform badge = MakePanel(_rootPanel, new Vector2(0.20f, 0.89f), new Vector2(0.80f, 0.965f), new Color(0.14f, 0.64f, 0.92f, 0.95f), new Color(0.06f, 0.25f, 0.48f), false, true, pill: true);
            MakeText(badge, "★ 3D魔法教室 × ぽっぷな算数クイズRPG ★", 22, new Color(1f, 0.98f, 0.72f));

            RectTransform titleBoard = MakePanel(_rootPanel, new Vector2(0.11f, 0.67f), new Vector2(0.89f, 0.875f), new Color(0.10f, 0.46f, 0.34f, 0.95f), new Color(0.95f, 0.65f, 0.14f));
            MakeText(titleBoard, "遅達学園のふしぎな算数教室", 46, new Color(1f, 0.96f, 0.58f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.38f), new Vector2(1f, 0.96f));
            MakeText(titleBoard, "～ 妖夢先生の黒板授業 ＆ 霊夢・魔理沙の魔法クイズバトル ～", 22, Color.white, TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.06f), new Vector2(1f, 0.40f));

            MakePortrait(_rootPanel, new Vector2(0.09f, 0.28f), new Vector2(0.34f, 0.65f), "reimu", "happy");
            MakePortrait(_rootPanel, new Vector2(0.37f, 0.29f), new Vector2(0.63f, 0.66f), "youmu", "happy");
            MakePortrait(_rootPanel, new Vector2(0.66f, 0.28f), new Vector2(0.91f, 0.65f), "marisa", "happy", true);

            MakeButton(_rootPanel, new Vector2(0.18f, 0.145f), new Vector2(0.56f, 0.255f),
                "▶ 授業をはじめる！", new Color(0.14f, 0.74f, 0.40f, 1f), new Color(0.06f, 0.38f, 0.18f), 28,
                () => { _screen = ScreenState.Map; RenderScreen(); });

            MakeButton(_rootPanel, new Vector2(0.58f, 0.145f), new Vector2(0.82f, 0.255f),
                "復習ノート", new Color(0.95f, 0.56f, 0.14f, 1f), new Color(0.55f, 0.26f, 0.04f), 24,
                () => { _reviewQ = null; _reviewSelected = -1; _screen = ScreenState.Review; RenderScreen(); });

            MakeButton(_rootPanel, new Vector2(0.10f, 0.055f), new Vector2(0.45f, 0.125f),
                $"じっくりモード（時間なし）：{(_relaxedMode ? "ON" : "OFF")}",
                _relaxedMode ? new Color(0.14f, 0.68f, 0.52f, 1f) : new Color(0.24f, 0.44f, 0.78f, 1f),
                new Color(0.08f, 0.20f, 0.42f), 18,
                () =>
                {
                    _relaxedMode = !_relaxedMode;
                    PlayerPrefs.SetInt("setting_relaxed", _relaxedMode ? 1 : 0);
                    RenderScreen();
                });

            MakeButton(_rootPanel, new Vector2(0.47f, 0.055f), new Vector2(0.70f, 0.125f),
                $"効果音：{(_soundEnabled ? "ON" : "OFF")}",
                new Color(0.52f, 0.32f, 0.82f, 1f), new Color(0.26f, 0.12f, 0.46f), 18,
                () =>
                {
                    _soundEnabled = !_soundEnabled;
                    _sfx.Enabled = _soundEnabled;
                    PlayerPrefs.SetInt("setting_sound", _soundEnabled ? 1 : 0);
                    RenderScreen();
                });

            MakeButton(_rootPanel, new Vector2(0.72f, 0.055f), new Vector2(0.90f, 0.125f),
                "ゲーム終了", new Color(0.88f, 0.26f, 0.36f, 1f), new Color(0.48f, 0.10f, 0.16f), 18,
                () => Application.Quit());

            RectTransform cred = MakePanel(_rootPanel, new Vector2(0.08f, 0.004f), new Vector2(0.92f, 0.048f), new Color(0.08f, 0.14f, 0.28f, 0.88f), null, false, true, pill: true);
            MakeText(cred, $"本アプリは東方Projectの二次創作です。 ／ 立ち絵 : くまの巣式 様 ／ Ver.{(_updater != null ? _updater.CurrentVersion : "1.0.0")}", 16, Color.white);
        }

        // ============================================================
        // 2. 授業マップ画面
        // ============================================================
        private void DrawMap()
        {
            RectTransform header = MakePanel(_rootPanel, new Vector2(0.01f, 0.88f), new Vector2(0.99f, 0.99f), new Color(0.14f, 0.56f, 0.88f, 0.96f), new Color(0.06f, 0.24f, 0.46f));
            MakeText(header, "遅達学園 授業マップ ― どの授業に出る？", 28, new Color(1f, 0.98f, 0.72f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.17f, 0f), new Vector2(0.81f, 1f));
            MakeButton(header, new Vector2(0.015f, 0.14f), new Vector2(0.16f, 0.86f), "← タイトル", new Color(0.95f, 0.56f, 0.14f, 1f), new Color(0.55f, 0.26f, 0.04f), 19,
                () => { _screen = ScreenState.Title; RenderScreen(); });
            MakeButton(header, new Vector2(0.82f, 0.14f), new Vector2(0.985f, 0.86f), "復習ノート", new Color(0.14f, 0.72f, 0.44f, 1f), new Color(0.06f, 0.36f, 0.20f), 19,
                () => { _reviewQ = null; _reviewSelected = -1; _screen = ScreenState.Review; RenderScreen(); });

            Color[] cardColors =
            {
                new Color(0.12f, 0.62f, 0.46f, 0.95f),
                new Color(0.86f, 0.26f, 0.42f, 0.95f),
                new Color(0.18f, 0.50f, 0.88f, 0.95f),
                new Color(0.56f, 0.28f, 0.82f, 0.95f),
            };

            for (int i = 0; i < _stages.Count; i++)
            {
                StageData st = _stages[i];
                int col = i % 2;
                int row = i / 2;
                float xMin = col == 0 ? 0.04f : 0.51f;
                float xMax = col == 0 ? 0.49f : 0.96f;
                float yMax = row == 0 ? 0.85f : 0.44f;
                float yMin = row == 0 ? 0.47f : 0.05f;

                int stars = PlayerPrefs.GetInt($"stars_{st.Id}", 0);
                string starStr = new string('★', stars) + new string('☆', 3 - stars);

                RectTransform card = MakePanel(_rootPanel, new Vector2(xMin, yMin), new Vector2(xMax, yMax), cardColors[i % cardColors.Length], new Color(0.08f, 0.12f, 0.24f));
                MakeText(card, $"{st.ChapterTitle}  [{st.LevelLabel}]   {starStr}", 18, new Color(1f, 0.96f, 0.58f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.03f, 0.76f), new Vector2(0.97f, 0.96f));
                MakeText(card, st.Title, 26, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.03f, 0.50f), new Vector2(0.97f, 0.76f));
                MakeText(card, $"{st.Subtitle}\n相手：{st.EnemyName}（HP {st.EnemyMaxHp}）", 18, new Color(0.95f, 0.98f, 1f), TextAnchor.UpperLeft, FontStyle.Bold, new Vector2(0.03f, 0.26f), new Vector2(0.97f, 0.50f));

                StageData captured = st;
                MakeButton(card, new Vector2(0.56f, 0.05f), new Vector2(0.96f, 0.25f),
                    "▶ スタート！", new Color(0.98f, 0.72f, 0.12f, 1f), new Color(0.55f, 0.32f, 0.02f), 22,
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
                    _sfx.PlayChime();
                _sfx.PlayVoice(line.VoiceId);
            }

            RectTransform top = MakePanel(_rootPanel, new Vector2(0.03f, 0.895f), new Vector2(0.62f, 0.975f), new Color(0.14f, 0.62f, 0.44f, 0.95f), new Color(0.06f, 0.30f, 0.20f), false, true, pill: true);
            MakeText(top, _activeStage.Title, 22, new Color(1f, 0.98f, 0.72f), TextAnchor.MiddleLeft);

            MakeButton(_rootPanel, new Vector2(0.79f, 0.895f), new Vector2(0.97f, 0.975f), "スキップ ≫",
                new Color(0.95f, 0.52f, 0.14f, 1f), new Color(0.55f, 0.24f, 0.04f), 20, FinishStory);

            if (!string.IsNullOrEmpty(line.CenterChar))
            {
                MakePortrait(_rootPanel, new Vector2(0.35f, 0.35f), new Vector2(0.65f, 0.88f), line.CenterChar, line.CenterExp);
            }
            else
            {
                if (!string.IsNullOrEmpty(line.LeftChar))
                    MakePortrait(_rootPanel, new Vector2(0.08f, 0.35f), new Vector2(0.38f, 0.88f), line.LeftChar, line.LeftExp);
                if (!string.IsNullOrEmpty(line.RightChar))
                    MakePortrait(_rootPanel, new Vector2(0.62f, 0.35f), new Vector2(0.92f, 0.88f), line.RightChar, line.RightExp, true);
            }

            RectTransform box = MakePanel(_rootPanel, new Vector2(0.03f, 0.025f), new Vector2(0.97f, 0.34f), new Color(0.12f, 0.24f, 0.48f, 0.96f), new Color(0.06f, 0.12f, 0.28f));
            Color nameBg = line.Speaker == "youmu" ? new Color(0.12f, 0.68f, 0.52f, 1f)
                         : line.Speaker == "reimu" ? new Color(0.90f, 0.24f, 0.36f, 1f)
                         : line.Speaker == "marisa" ? new Color(0.95f, 0.68f, 0.10f, 1f)
                         : new Color(0.42f, 0.48f, 0.62f, 1f);
            RectTransform nameTag = MakePanel(box, new Vector2(0.02f, 0.72f), new Vector2(0.28f, 0.95f), nameBg, new Color(0.08f, 0.12f, 0.22f), false, true, pill: true);
            MakeText(nameTag, line.SpeakerName, 22, Color.white);

            MakeText(box, line.Text, 26, Color.white, TextAnchor.UpperLeft, FontStyle.Bold, new Vector2(0.02f, 0.24f), new Vector2(0.98f, 0.71f));

            MakeButton(box, new Vector2(0.72f, 0.05f), new Vector2(0.97f, 0.28f),
                $"つぎへ ({_storyIndex + 1}/{lines.Length}) ▶", new Color(0.14f, 0.74f, 0.42f, 1f), new Color(0.06f, 0.38f, 0.20f), 20,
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
        // 4. 妖夢先生の黒板授業（文字大幅拡大＋ポップUI）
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

            RectTransform top = MakePanel(_rootPanel, new Vector2(0.02f, 0.895f), new Vector2(0.69f, 0.975f), new Color(0.14f, 0.60f, 0.88f, 0.96f), new Color(0.06f, 0.26f, 0.48f), false, true, pill: true);
            MakeText(top, $"黒板授業（{_lectureIndex + 1}/{_activeStage.Lecture.Length}）：{slide.Heading}", 21, new Color(1f, 0.98f, 0.72f), TextAnchor.MiddleLeft);

            MakeButton(_rootPanel, new Vector2(0.71f, 0.895f), new Vector2(0.98f, 0.975f), "とばしてバトルへ ≫",
                new Color(0.95f, 0.52f, 0.14f, 1f), new Color(0.55f, 0.24f, 0.04f), 19, StartBattle);

            // 黒板パネル（上：ポイント文字 ／ 下：大きな黒板図解イラスト！）
            RectTransform board = MakePanel(_rootPanel, new Vector2(0.03f, 0.36f), new Vector2(0.97f, 0.885f), new Color(0.08f, 0.34f, 0.24f, 0.96f), new Color(0.78f, 0.46f, 0.14f));
            MakeText(board, $"■ {slide.BoardTitle}", 24, new Color(1f, 0.94f, 0.52f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.85f), new Vector2(0.98f, 0.98f));

            string pointsStr = "";
            for (int i = 0; i < slide.BoardPoints.Length; i++)
                pointsStr += $"({i + 1}) {slide.BoardPoints[i]}\n";

            if (!string.IsNullOrEmpty(slide.DiagramArt))
            {
                MakeMathDisplay(board, pointsStr.TrimEnd(), 19, Color.white, TextAnchor.UpperLeft, new Vector2(0.02f, 0.55f), new Vector2(0.98f, 0.85f));
                MakeDiagramImage(board, new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.55f), slide.DiagramArt);
            }
            else
            {
                MakeMathDisplay(board, pointsStr.TrimEnd(), 22, Color.white, TextAnchor.UpperLeft, new Vector2(0.02f, 0.40f), new Vector2(0.98f, 0.84f));
                if (!string.IsNullOrEmpty(slide.ExampleProblem))
                {
                    RectTransform ex = MakePanel(board, new Vector2(0.03f, 0.04f), new Vector2(0.97f, 0.39f), new Color(0.10f, 0.24f, 0.42f, 0.94f), new Color(0.45f, 0.92f, 0.80f));
                    string exText = $"{slide.ExampleProblem}\n→ {string.Join(" ／ ", slide.ExampleSteps)}\n★ 答え：{slide.ExampleAnswer}";
                    MakeMathDisplay(ex, exText, 20, new Color(1f, 0.98f, 0.82f), TextAnchor.MiddleLeft);
                }
            }

            // 先生＆生徒の掛け合い枠（文字20px！）
            RectTransform yBox = MakePanel(_rootPanel, new Vector2(0.03f, 0.13f), new Vector2(0.49f, 0.35f), new Color(0.10f, 0.52f, 0.46f, 0.96f), new Color(0.04f, 0.24f, 0.22f));
            MakePortrait(yBox, new Vector2(0.02f, 0.06f), new Vector2(0.24f, 0.94f), "youmu", slide.YoumuExp);
            MakeText(yBox, $"【妖夢先生】\n{slide.YoumuText}", 20, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.25f, 0.04f), new Vector2(0.98f, 0.96f));

            Color stBg = slide.StudentChar == "reimu" ? new Color(0.84f, 0.24f, 0.38f, 0.96f) : new Color(0.88f, 0.60f, 0.10f, 0.96f);
            RectTransform sBox = MakePanel(_rootPanel, new Vector2(0.51f, 0.13f), new Vector2(0.97f, 0.35f), stBg, new Color(0.38f, 0.14f, 0.12f));
            string sName = slide.StudentChar == "reimu" ? "霊夢" : "魔理沙";
            MakeText(sBox, $"【{sName}】\n{slide.StudentText}", 20, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.04f), new Vector2(0.75f, 0.96f));
            MakePortrait(sBox, new Vector2(0.76f, 0.06f), new Vector2(0.98f, 0.94f), slide.StudentChar, slide.StudentExp, true);

            MakeButton(_rootPanel, new Vector2(0.03f, 0.02f), new Vector2(0.28f, 0.11f), "← 前の説明へ",
                new Color(0.26f, 0.42f, 0.72f, 1f), new Color(0.10f, 0.20f, 0.40f), 20,
                () => { _lectureIndex--; RenderScreen(); }, _lectureIndex > 0);

            if (isLast)
            {
                MakeButton(_rootPanel, new Vector2(0.56f, 0.02f), new Vector2(0.97f, 0.11f), "⚔ わかった！クイズバトルへ！",
                    new Color(0.14f, 0.76f, 0.42f, 1f), new Color(0.06f, 0.40f, 0.20f), 23, StartBattle);
            }
            else
            {
                MakeButton(_rootPanel, new Vector2(0.64f, 0.02f), new Vector2(0.97f, 0.11f), "次のポイントへ ▶",
                    new Color(0.14f, 0.72f, 0.48f, 1f), new Color(0.06f, 0.36f, 0.24f), 22,
                    () => { _lectureIndex++; RenderScreen(); });
            }
        }

        // ============================================================
        // 5. ぷよぷよ風 3D魔法クイズバトル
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
            // 上部ヘッダー
            RectTransform top = MakePanel(_rootPanel, new Vector2(0.01f, 0.885f), new Vector2(0.99f, 0.992f), new Color(0.14f, 0.42f, 0.78f, 0.95f), new Color(0.06f, 0.20f, 0.42f));
            MakeButton(top, new Vector2(0.015f, 0.14f), new Vector2(0.12f, 0.86f), "戻る", new Color(0.92f, 0.46f, 0.16f, 1f), new Color(0.50f, 0.20f, 0.04f), 19,
                () => { _sfx.StopVoice(); _screen = ScreenState.Map; RenderScreen(); });

            MakeText(top, $"{_activeStage.EnemyName}   [攻撃まであと {_enemyCountdown} 回]", 21, new Color(1f, 0.96f, 0.60f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.135f, 0.50f), new Vector2(0.73f, 0.96f));

            RectTransform eBarBg = MakePanel(top, new Vector2(0.135f, 0.10f), new Vector2(0.71f, 0.50f), new Color(0.16f, 0.18f, 0.28f, 1f), null, false, true, pill: true);
            MakePanel(eBarBg, Vector2.zero, new Vector2(Mathf.Clamp01((float)_enemyHp / _activeStage.EnemyMaxHp), 1f), new Color(0.96f, 0.28f, 0.40f, 1f), null, false, true, pill: true);
            MakeText(eBarBg, $"HP {_enemyHp} / {_activeStage.EnemyMaxHp}", 18, Color.white);

            // 連続正解数バッジ
            RectTransform chainBox = MakePanel(top, new Vector2(0.72f, 0.12f), new Vector2(0.985f, 0.88f), new Color(0.96f, 0.56f, 0.10f, 1f), new Color(0.55f, 0.24f, 0.02f), false, true, pill: true);
            MakeText(chainBox, $"★ {_chain}問連続正解！", 22, new Color(1f, 0.98f, 0.72f));

            // バトルログ（大きく見やすく！）
            RectTransform logBox = MakePanel(_rootPanel, new Vector2(0.05f, 0.495f), new Vector2(0.95f, 0.565f), new Color(0.10f, 0.24f, 0.48f, 0.94f), new Color(0.06f, 0.12f, 0.26f), false, true, pill: true);
            MakeText(logBox, _battleLog, 20, Color.white);

            // 中央エリア：ぷよぷよ風カラフル魔法パネル
            if (!_inQuestion && !_showingFeedback)
            {
                for (int i = 0; i < _panels.Count; i++)
                {
                    var p = _panels[i];
                    float x0 = 0.04f + i * 0.31f;
                    float x1 = x0 + 0.295f;
                    Color pBg = p.color == PanelColor.Yellow ? new Color(0.95f, 0.70f, 0.10f, 1f)
                              : p.color == PanelColor.Red ? new Color(0.92f, 0.26f, 0.38f, 1f)
                              : p.color == PanelColor.Blue ? new Color(0.18f, 0.56f, 0.94f, 1f)
                              : new Color(0.68f, 0.28f, 0.92f, 1f);
                    Color pBorder = new Color(0.12f, 0.14f, 0.24f);
                    string bonus = p.color == PanelColor.Yellow ? "きいろ（魔理沙 1.5倍）"
                                 : p.color == PanelColor.Red ? "あか（霊夢 1.5倍）"
                                 : p.color == PanelColor.Blue ? "あお（2人 1.25倍）"
                                 : "にじ色（2人攻撃＋連続2UP！）";
                    string stars = new string('★', p.q.Difficulty) + new string('☆', 3 - p.q.Difficulty);
                    var captured = p;
                    MakeButton(_rootPanel, new Vector2(x0, 0.215f), new Vector2(x1, 0.48f),
                        $"{bonus}\n\n{p.q.Category}\nむずかしさ：{stars}", pBg, pBorder, 22,
                        () => SelectPanel(captured.q, captured.color));
                }
            }
            else if (_inQuestion && _currentQ != null)
            {
                RectTransform qBox = MakePanel(_rootPanel, new Vector2(0.04f, 0.21f), new Vector2(0.96f, 0.87f), new Color(0.14f, 0.34f, 0.64f, 0.97f), new Color(0.06f, 0.16f, 0.36f), true);

                MakeText(qBox, $"【{_currentQ.Category}】", 22, new Color(1f, 0.96f, 0.60f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.02f, 0.87f), new Vector2(0.48f, 0.98f));

                if (_relaxedMode)
                {
                    MakeText(qBox, "じっくりモード（時間なし）", 19, new Color(0.75f, 1f, 0.85f), TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(0.50f, 0.87f), new Vector2(0.98f, 0.98f));
                }
                else
                {
                    RectTransform tBg = MakePanel(qBox, new Vector2(0.54f, 0.895f), new Vector2(0.86f, 0.96f), new Color(0.12f, 0.16f, 0.28f, 1f), null, false, true, pill: true);
                    RectTransform tFill = MakePanel(tBg, Vector2.zero, Vector2.one, new Color(0.24f, 0.88f, 0.96f, 1f), null, false, true, pill: true);
                    _timerFill = tFill.GetComponent<Image>();
                    _timerFill.type = Image.Type.Filled;
                    _timerFill.fillMethod = Image.FillMethod.Horizontal;
                    _timerFill.fillAmount = Mathf.Clamp01(_timeLeft / TimeLimit);
                    _timerText = MakeText(qBox, $"{Mathf.CeilToInt(_timeLeft)}秒", 21, Color.white, TextAnchor.MiddleRight, FontStyle.Bold, new Vector2(0.86f, 0.87f), new Vector2(0.98f, 0.98f));
                }

                // 問題文（黒板カード・28px＋2段分数）
                RectTransform pCard = MakePanel(qBox, new Vector2(0.025f, 0.50f), new Vector2(0.975f, 0.86f), new Color(0.08f, 0.34f, 0.24f, 0.98f), new Color(0.78f, 0.46f, 0.14f));
                MakeMathDisplay(pCard, _currentQ.Prompt, 28, Color.white, TextAnchor.MiddleCenter);

                // ヒント行
                if (_showHint)
                {
                    RectTransform hCard = MakePanel(qBox, new Vector2(0.025f, 0.39f), new Vector2(0.975f, 0.485f), new Color(0.92f, 0.62f, 0.10f, 0.98f), new Color(0.50f, 0.26f, 0.02f), false, true, pill: true);
                    MakeMathDisplay(hCard, $"💡 妖夢先生のヒント：{_currentQ.Hint}", 19, Color.white, TextAnchor.MiddleCenter);
                }
                else
                {
                    MakeButton(qBox, new Vector2(0.62f, 0.395f), new Vector2(0.975f, 0.485f), "💡 妖夢先生のヒントを見る",
                        new Color(0.94f, 0.62f, 0.10f, 1f), new Color(0.50f, 0.26f, 0.02f), 18,
                        () => { _showHint = true; RenderScreen(); });
                }

                // 4択ボタン（ぷよぷよ4色！＆大きめ26px！）
                string[] abcd = { "A", "B", "C", "D" };
                Color[] btnCols =
                {
                    new Color(0.90f, 0.28f, 0.40f, 1f),
                    new Color(0.18f, 0.56f, 0.94f, 1f),
                    new Color(0.16f, 0.72f, 0.42f, 1f),
                    new Color(0.66f, 0.30f, 0.88f, 1f),
                };
                for (int i = 0; i < 4; i++)
                {
                    int idx = i;
                    bool elim = _eliminated.Contains(idx);
                    float cx0 = (i % 2 == 0) ? 0.025f : 0.51f;
                    float cx1 = (i % 2 == 0) ? 0.49f : 0.975f;
                    float cy0 = (i < 2) ? 0.21f : 0.03f;
                    float cy1 = (i < 2) ? 0.37f : 0.19f;
                    MakeButton(qBox, new Vector2(cx0, cy0), new Vector2(cx1, cy1),
                        $"{abcd[idx]}.  {_currentQ.Choices[idx]}",
                        btnCols[i], new Color(0.08f, 0.12f, 0.24f), 26,
                        () => SubmitAnswer(idx), !elim, renderFractions: true);
                }
            }
            else if (_showingFeedback && !_showingExplanation && _currentQ != null)
            {
                RectTransform fb = MakePanel(_rootPanel, new Vector2(0.14f, 0.215f), new Vector2(0.86f, 0.485f), new Color(0.12f, 0.56f, 0.40f, 0.97f), new Color(0.06f, 0.28f, 0.20f), true);
                MakeText(fb, _lastCorrect ? "★ 正解！すごいぞー！ ★" : "おしい！", 30, new Color(1f, 0.96f, 0.52f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.62f), new Vector2(1f, 0.96f));
                MakeMathDisplay(fb, $"答え：{_currentQ.Choices[_currentQ.AnswerIndex]}", 24, Color.white, TextAnchor.MiddleCenter, new Vector2(0f, 0.34f), new Vector2(1f, 0.62f));

                MakeButton(fb, new Vector2(0.05f, 0.07f), new Vector2(0.48f, 0.32f), "妖夢先生の説明を見る",
                    new Color(0.18f, 0.54f, 0.92f, 1f), new Color(0.08f, 0.26f, 0.48f), 20,
                    () => { _showingExplanation = true; RenderScreen(); });
                MakeButton(fb, new Vector2(0.52f, 0.07f), new Vector2(0.95f, 0.32f), "次のパネルへ進む ▶",
                    new Color(0.96f, 0.62f, 0.12f, 1f), new Color(0.52f, 0.26f, 0.04f), 21, NextTurn);
            }

            // 下部パーティHP ＆ 3人の必殺ワザカード
            RectTransform bot = MakePanel(_rootPanel, new Vector2(0.02f, 0.01f), new Vector2(0.98f, 0.20f), new Color(0.12f, 0.24f, 0.48f, 0.95f), new Color(0.06f, 0.12f, 0.26f));
            RectTransform hpBg = MakePanel(bot, new Vector2(0.02f, 0.72f), new Vector2(0.98f, 0.94f), new Color(0.14f, 0.18f, 0.30f, 1f), null, false, true, pill: true);
            MakePanel(hpBg, Vector2.zero, new Vector2(Mathf.Clamp01((float)_partyHp / MaxPartyHp), 1f),
                _partyHp > 400 ? new Color(0.16f, 0.78f, 0.46f, 1f) : new Color(0.94f, 0.26f, 0.38f, 1f), null, false, true, pill: true);
            MakeText(hpBg, $"♥ みんなのHP {_partyHp} / {MaxPartyHp}   （正解 {_correctCount} / {_totalAnswered} 問）", 18, Color.white);

            MakeSkillCard(bot, new Vector2(0.015f, 0.06f), new Vector2(0.33f, 0.68f), "reimu", "霊夢ワザ", "2択消去＋回復", _reimuCharge, 2, new Color(0.90f, 0.26f, 0.38f, 1f), UseReimuSkill);
            MakeSkillCard(bot, new Vector2(0.342f, 0.06f), new Vector2(0.658f, 0.68f), "marisa", "魔理沙ワザ", "260ダメ＋ヒント", _marisaCharge, 3, new Color(0.94f, 0.66f, 0.10f, 1f), UseMarisaSkill);
            MakeSkillCard(bot, new Vector2(0.67f, 0.06f), new Vector2(0.985f, 0.68f), "youmu", "妖夢先生", "にじ色／時間回復", _youmuCharge, 2, new Color(0.14f, 0.70f, 0.56f, 1f), UseYoumuSkill);

            if (_showingExplanation && _currentQ != null)
            {
                DrawExplanationOverlay(_currentQ, _lastSelected, _lastCorrect, NextTurn, _partyHp <= 0 ? "結果を見る" : "次へ進む ▶");
            }
        }

        private void MakeSkillCard(Transform parent, Vector2 aMin, Vector2 aMax, string charId, string title, string desc, int charge, int need, Color activeBg, Action onUse)
        {
            bool ready = charge >= need;
            RectTransform card = MakePanel(parent, aMin, aMax, ready ? activeBg : new Color(0.20f, 0.26f, 0.38f, 0.90f),
                ready ? new Color(1f, 0.88f, 0.28f) : new Color(0.10f, 0.14f, 0.24f), true);
            Button btn = card.gameObject.AddComponent<Button>();
            btn.interactable = ready;
            btn.onClick.AddListener(() => onUse());
            MakePortrait(card, new Vector2(0.02f, 0.06f), new Vector2(0.25f, 0.94f), charId, ready ? "happy" : "normal");
            string status = ready ? "★ つかえる！" : $"あと {need - charge}回";
            MakeText(card, $"{title} [{status}]\n{desc}", 18, ready ? Color.white : new Color(0.82f, 0.86f, 0.94f), TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.26f, 0.04f), new Vector2(0.98f, 0.96f), 6, 4);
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
                ShowScreenFlash(new Color(boltCol.r, boltCol.g, boltCol.b, 0.28f), 0.26f);
                ShowFloatingBanner($"★ {dmg} ダメージ！ ★", new Color(1f, 0.95f, 0.35f), new Vector2(0.50f, 0.68f), _currentColor == PanelColor.Multi ? 52f : 44f, 1.0f);
                _battleLog = $"正解！魔法攻撃で {_activeStage.EnemyName} に {dmg} ダメージ！（{_chain}問連続正解！）";

                if (_enemyHp <= 0)
                {
                    StartCoroutine(DelayedVictoryRoutine());
                    RenderScreen();
                    return;
                }

                _enemyCountdown--;
                if (_enemyCountdown <= 0)
                {
                    _partyHp = Mathf.Max(0, _partyHp - _activeStage.EnemyAttack);
                    _enemyCountdown = _activeStage.EnemyInterval;
                    _world3D.PlayEnemyAttackEffect();
                    ShowScreenFlash(new Color(1f, 0.12f, 0.20f, 0.45f), 0.38f);
                    ShowFloatingBanner($"敵のこうげき！ -{_activeStage.EnemyAttack}", new Color(1f, 0.35f, 0.40f), new Vector2(0.50f, 0.42f), 42f, 1.0f);
                    _battleLog = $"正解で {dmg} ダメージ！でもモンスターの攻撃で {_activeStage.EnemyAttack} ダメージをうけた！";
                    if (_partyHp <= 0)
                    {
                        StartCoroutine(DelayedDefeatRoutine());
                        RenderScreen();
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
                _world3D.PlayEnemyAttackEffect();
                ShowScreenFlash(new Color(1f, 0.10f, 0.18f, 0.50f), 0.42f);
                ShowFloatingBanner($"敵のこうげき！ -{_activeStage.EnemyAttack}", new Color(1f, 0.32f, 0.38f), new Vector2(0.50f, 0.55f), 46f, 0.95f);
                _battleLog = selectedIdx < 0
                    ? $"時間切れ…！敵の攻撃で {_activeStage.EnemyAttack} ダメージをうけた！"
                    : $"ざんねん…！敵の攻撃で {_activeStage.EnemyAttack} ダメージをうけた！";
                _showingFeedback = true;
                _showingExplanation = false;
                StartCoroutine(DelayedExplanationAfterHitRoutine());
            }
            RenderScreen();
        }

        private IEnumerator DelayedExplanationAfterHitRoutine()
        {
            yield return new WaitForSeconds(0.68f);
            if (_screen == ScreenState.Battle && _showingFeedback)
            {
                _showingExplanation = true;
                RenderScreen();
            }
        }

        private IEnumerator DelayedVictoryRoutine()
        {
            ShowFloatingBanner("★ モンスターをたおした！ ★", new Color(1f, 0.95f, 0.40f), new Vector2(0.50f, 0.62f), 50f, 1.3f);
            _world3D.PlayVictoryCelebration();
            yield return new WaitForSeconds(1.15f);
            FinishBattle(true);
        }

        private IEnumerator DelayedDefeatRoutine()
        {
            yield return new WaitForSeconds(0.75f);
            FinishBattle(false);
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
            ShowScreenFlash(new Color(1f, 0.92f, 0.30f, 0.35f), 0.32f);
            ShowFloatingBanner("★ 魔理沙スター魔法！ 260ダメージ！ ★", new Color(1f, 0.95f, 0.35f), new Vector2(0.50f, 0.68f), 46f, 1.0f);
            if (_inQuestion) _showHint = true;
            _battleLog = "魔理沙のスター魔法発動！260の大ダメージ＆ヒントが出た！";
            if (_enemyHp <= 0) { StartCoroutine(DelayedVictoryRoutine()); RenderScreen(); return; }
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

            RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.72f), null, true, rounded: false);
            RectTransform modal = MakePanel(dim, new Vector2(0.08f, 0.05f), new Vector2(0.92f, 0.95f), new Color(0.14f, 0.34f, 0.64f, 0.98f), new Color(0.06f, 0.16f, 0.36f));

            RectTransform hdr = MakePanel(modal, new Vector2(0.02f, 0.87f), new Vector2(0.98f, 0.98f), isCorrect ? new Color(0.14f, 0.72f, 0.44f, 1f) : new Color(0.90f, 0.26f, 0.38f, 1f), null, false, true, pill: true);
            MakeText(hdr, isCorrect ? "★ 正解！黒板でふりかえろう！" : "おしい！黒板で解き方を確認しよう！", 26, Color.white);

            MakeMathDisplay(modal, q.Prompt, 22, Color.white, TextAnchor.MiddleLeft, new Vector2(0.03f, 0.70f), new Vector2(0.97f, 0.86f));

            string ansInfo = $"正解：{q.Choices[q.AnswerIndex]}    ／    選んだ答え：{(selected >= 0 ? q.Choices[selected] : "時間切れ")}";
            RectTransform ansBox = MakePanel(modal, new Vector2(0.03f, 0.60f), new Vector2(0.97f, 0.695f), new Color(0.94f, 0.64f, 0.12f, 0.96f), null, false, true, pill: true);
            MakeMathDisplay(ansBox, ansInfo, 21, Color.white, TextAnchor.MiddleCenter);

            if (!string.IsNullOrEmpty(q.DiagramArt))
            {
                RectTransform stepBox = MakePanel(modal, new Vector2(0.03f, 0.29f), new Vector2(0.50f, 0.585f), new Color(0.08f, 0.34f, 0.24f, 0.98f), new Color(0.78f, 0.46f, 0.14f));
                MakeMathDisplay(stepBox, "【黒板メモ：途中の式】\n" + string.Join("\n", q.ExplanationSteps), 19, Color.white, TextAnchor.UpperLeft);

                RectTransform diagBox = MakePanel(modal, new Vector2(0.515f, 0.29f), new Vector2(0.97f, 0.585f), new Color(0.06f, 0.22f, 0.16f, 0.98f), new Color(0.95f, 0.72f, 0.20f));
                MakeDiagramImage(diagBox, new Vector2(0.02f, 0.03f), new Vector2(0.98f, 0.97f), q.DiagramArt);
            }
            else
            {
                RectTransform stepBox = MakePanel(modal, new Vector2(0.03f, 0.29f), new Vector2(0.97f, 0.585f), new Color(0.08f, 0.34f, 0.24f, 0.98f), new Color(0.78f, 0.46f, 0.14f));
                MakeMathDisplay(stepBox, "【黒板メモ：途中の式と考え方】\n" + string.Join("\n", q.ExplanationSteps), 21, Color.white, TextAnchor.UpperLeft);
            }

            RectTransform yBox = MakePanel(modal, new Vector2(0.03f, 0.13f), new Vector2(0.97f, 0.275f), new Color(0.10f, 0.56f, 0.48f, 0.98f), new Color(0.04f, 0.26f, 0.22f));
            MakePortrait(yBox, new Vector2(0.01f, 0.05f), new Vector2(0.14f, 0.95f), "youmu", isCorrect ? "happy" : "normal");
            MakeText(yBox, $"【妖夢先生のワンポイント】\n{q.YoumuComment}", 20, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.16f, 0.04f), new Vector2(0.98f, 0.96f));

            MakeButton(modal, new Vector2(0.62f, 0.02f), new Vector2(0.97f, 0.115f), btnLabel,
                new Color(0.14f, 0.74f, 0.42f, 1f), new Color(0.06f, 0.38f, 0.20f), 22, () => { _sfx.StopVoice(); onContinue(); });
        }

        // ============================================================
        // 6. 結果画面
        // ============================================================
        private void DrawResult()
        {
            if (_lastWon)
            {
                _world3D.PlayVictoryCelebration();
                ShowScreenFlash(new Color(1f, 0.95f, 0.55f, 0.32f), 0.45f);
            }

            RectTransform card = MakePanel(_rootPanel, new Vector2(0.11f, 0.06f), new Vector2(0.89f, 0.94f), new Color(0.14f, 0.36f, 0.68f, 0.92f), new Color(1f, 0.85f, 0.25f));
            RectTransform banner = MakePanel(card, new Vector2(0.06f, 0.79f), new Vector2(0.94f, 0.96f),
                _lastWon ? new Color(0.96f, 0.62f, 0.10f, 1f) : new Color(0.65f, 0.22f, 0.30f, 1f), null, false, true, pill: true);
            MakeText(banner, _lastWon ? "🎉 ★ ステージクリア！おめでとう！ ★ 🎉" : "おしくもまけてしまった…", 36, new Color(1f, 0.98f, 0.72f));

            string stars = new string('★', _lastStars) + new string('☆', 3 - _lastStars);
            MakeText(card, stars, 54, new Color(1f, 0.90f, 0.18f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0f, 0.64f), new Vector2(1f, 0.79f));

            int acc = _totalAnswered > 0 ? Mathf.RoundToInt(100f * _correctCount / _totalAnswered) : 0;
            RectTransform stat = MakePanel(card, new Vector2(0.05f, 0.46f), new Vector2(0.95f, 0.63f), new Color(0.14f, 0.66f, 0.88f, 0.96f), null, false, true, pill: true);
            MakeText(stat, $"正解率：{acc}% ({_correctCount}/{_totalAnswered}問)   ／   最大：{_maxChain}問連続正解！   ／   残りHP：{_partyHp}", 22, Color.white);

            RectTransform yBox = MakePanel(card, new Vector2(0.05f, 0.23f), new Vector2(0.95f, 0.44f), new Color(0.10f, 0.56f, 0.46f, 0.96f), new Color(0.04f, 0.26f, 0.22f));
            MakePortrait(yBox, new Vector2(0.02f, 0.06f), new Vector2(0.20f, 0.94f), "youmu", _lastWon ? "happy" : "troubled");
            string msg = _lastWon
                ? "はなまる満点の大かつやくでした！次の授業もこの調子でがんばろう！"
                : "だいじょうぶ！算数は解き直すとぐんと上手になるよ！復習ノートやじっくりモードで再チャレンジしよう！";
            MakeText(yBox, $"【妖夢先生】\n{msg}", 21, Color.white, TextAnchor.MiddleLeft, FontStyle.Bold, new Vector2(0.22f, 0.04f), new Vector2(0.98f, 0.96f));

            MakeButton(card, new Vector2(0.05f, 0.05f), new Vector2(0.48f, 0.19f), "マップへ戻る",
                new Color(0.14f, 0.74f, 0.42f, 1f), new Color(0.06f, 0.38f, 0.20f), 23,
                () => { _screen = ScreenState.Map; RenderScreen(); });
            MakeButton(card, new Vector2(0.52f, 0.05f), new Vector2(0.95f, 0.19f), "もう一度チャレンジ！",
                new Color(0.95f, 0.56f, 0.14f, 1f), new Color(0.52f, 0.24f, 0.04f), 23, StartBattle);
        }

        // ============================================================
        // 7. 復習ノート画面
        // ============================================================
        private void DrawReview()
        {
            RectTransform header = MakePanel(_rootPanel, new Vector2(0.01f, 0.88f), new Vector2(0.99f, 0.99f), new Color(0.14f, 0.56f, 0.88f, 0.96f), new Color(0.06f, 0.24f, 0.46f));
            MakeText(header, "妖夢先生の 復習ノート（間違えた問題を解き直そう！）", 26, new Color(1f, 0.98f, 0.72f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.17f, 0f), new Vector2(0.98f, 1f));
            MakeButton(header, new Vector2(0.015f, 0.14f), new Vector2(0.16f, 0.86f), "← 戻る", new Color(0.95f, 0.56f, 0.14f, 1f), new Color(0.55f, 0.26f, 0.04f), 19,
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

            RectTransform info = MakePanel(_rootPanel, new Vector2(0.04f, 0.79f), new Vector2(0.96f, 0.865f), new Color(0.14f, 0.68f, 0.46f, 0.96f), null, false, true, pill: true);
            MakeText(info, "解き直したい問題を選んでね！（間違えた問題が優先して出るよ）", 20, Color.white);

            int showCount = Mathf.Min(6, list.Count);
            Color[] revCols =
            {
                new Color(0.18f, 0.54f, 0.90f, 0.96f),
                new Color(0.62f, 0.30f, 0.84f, 0.96f),
                new Color(0.14f, 0.64f, 0.50f, 0.96f),
            };
            for (int i = 0; i < showCount; i++)
            {
                MathQuestionData q = list[i];
                int col = i % 2;
                int row = i / 2;
                float x0 = col == 0 ? 0.04f : 0.51f;
                float x1 = col == 0 ? 0.49f : 0.96f;
                float y1 = 0.77f - row * 0.24f;
                float y0 = y1 - 0.21f;
                MathQuestionData captured = q;
                MakeButton(_rootPanel, new Vector2(x0, y0), new Vector2(x1, y1),
                    $"【{q.Category}】\n{q.Prompt}", revCols[i % revCols.Length], new Color(0.08f, 0.14f, 0.26f), 19,
                    () => { _reviewQ = captured; _reviewSelected = -1; RenderScreen(); });
            }

            if (_reviewQ != null && _reviewSelected < 0)
            {
                RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.72f), null, true, rounded: false);
                RectTransform box = MakePanel(dim, new Vector2(0.12f, 0.14f), new Vector2(0.88f, 0.86f), new Color(0.14f, 0.36f, 0.68f, 0.98f), new Color(0.06f, 0.16f, 0.36f));
                MakeMathDisplay(box, $"【復習：{_reviewQ.Category}】\n\n{_reviewQ.Prompt}", 25, Color.white, TextAnchor.MiddleCenter, new Vector2(0.04f, 0.50f), new Vector2(0.96f, 0.94f));

                string[] abcd = { "A", "B", "C", "D" };
                Color[] btnCols =
                {
                    new Color(0.90f, 0.28f, 0.40f, 1f),
                    new Color(0.18f, 0.56f, 0.94f, 1f),
                    new Color(0.16f, 0.72f, 0.42f, 1f),
                    new Color(0.66f, 0.30f, 0.88f, 1f),
                };
                for (int i = 0; i < 4; i++)
                {
                    int idx = i;
                    float cx0 = (i % 2 == 0) ? 0.04f : 0.515f;
                    float cx1 = (i % 2 == 0) ? 0.485f : 0.96f;
                    float cy0 = (i < 2) ? 0.27f : 0.06f;
                    float cy1 = (i < 2) ? 0.44f : 0.23f;
                    MakeButton(box, new Vector2(cx0, cy0), new Vector2(cx1, cy1),
                        $"{abcd[idx]}.  {_reviewQ.Choices[idx]}", btnCols[i], new Color(0.08f, 0.12f, 0.24f), 24,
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

        // ============================================================
        // 8. 自動アップデート通知ダイアログ（ぷよぷよ風）
        // ============================================================
        private void DrawUpdateDialog()
        {
            RectTransform dim = MakePanel(_rootPanel, Vector2.zero, Vector2.one, new Color(0f, 0f, 0f, 0.74f), null, true, rounded: false);
            RectTransform modal = MakePanel(dim, new Vector2(0.14f, 0.10f), new Vector2(0.86f, 0.90f), new Color(0.14f, 0.36f, 0.68f, 0.98f), new Color(0.06f, 0.16f, 0.36f));

            RectTransform hdr = MakePanel(modal, new Vector2(0.03f, 0.84f), new Vector2(0.97f, 0.97f), new Color(0.14f, 0.72f, 0.44f, 1f), null, false, true, pill: true);
            MakeText(hdr, "アップデートがあります", 28, new Color(1f, 0.98f, 0.68f));

            string nowVer = _updater != null ? _updater.CurrentVersion : "1.0.0";
            string newVer = _pendingUpdate.version;
            RectTransform verBox = MakePanel(modal, new Vector2(0.04f, 0.63f), new Vector2(0.96f, 0.81f), new Color(0.94f, 0.62f, 0.12f, 0.96f));
            MakeText(verBox, $"現在のバージョン : {nowVer}\n更新後のバージョン : {newVer}", 23, Color.white, TextAnchor.MiddleLeft);

            string note = string.IsNullOrEmpty(_pendingUpdate.releaseNote) ? "（リリースノートなし）" : _pendingUpdate.releaseNote;
            RectTransform noteBox = MakePanel(modal, new Vector2(0.04f, 0.24f), new Vector2(0.96f, 0.60f), new Color(0.08f, 0.34f, 0.24f, 0.98f), new Color(0.78f, 0.46f, 0.14f));
            MakeText(noteBox, $"リリースノート\n\n{note}", 20, Color.white, TextAnchor.UpperLeft);

            if (_isDownloadingUpdate)
            {
                RectTransform prog = MakePanel(modal, new Vector2(0.04f, 0.04f), new Vector2(0.96f, 0.20f), new Color(0.14f, 0.68f, 0.50f, 1f), null, false, true, pill: true);
                _updateProgressText = MakeText(prog, string.IsNullOrEmpty(_updateStatusMsg) ? "アップデートを準備中..." : _updateStatusMsg, 22, Color.white);
            }
            else
            {
                if (!string.IsNullOrEmpty(_updateStatusMsg))
                    MakeText(modal, _updateStatusMsg, 17, new Color(1f, 0.88f, 0.55f), TextAnchor.MiddleCenter, FontStyle.Bold, new Vector2(0.04f, 0.18f), new Vector2(0.96f, 0.24f));

                MakeButton(modal, new Vector2(0.04f, 0.04f), new Vector2(0.48f, 0.19f), "このアップデートをスキップ",
                    new Color(0.32f, 0.38f, 0.52f, 1f), new Color(0.14f, 0.18f, 0.28f), 19,
                    () =>
                    {
                        _updater.SkipVersion(_pendingUpdate.version);
                        _pendingUpdate = null;
                        RenderScreen();
                    });

                MakeButton(modal, new Vector2(0.52f, 0.04f), new Vector2(0.96f, 0.19f), "更新",
                    new Color(0.14f, 0.76f, 0.42f, 1f), new Color(0.06f, 0.38f, 0.20f), 26,
                    () =>
                    {
                        _isDownloadingUpdate = true;
                        _updateStatusMsg = "GitHub から最新版をダウンロード中... 0%";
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
    }
}

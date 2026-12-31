using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Osotati
{
    public enum CameraMode { Title, Map, Story, Lecture, Battle, Result }

    public class FantasyClassroom3D : MonoBehaviour
    {
        private Camera _cam;
        private CameraMode _mode = CameraMode.Title;
        private float _shakeTimer;
        private float _shakeIntensity;

        private Transform _floorCircle;
        private Transform _boardCircle;
        private Transform _enemyHalo;
        private readonly List<Transform> _crystals = new List<Transform>();
        private GameObject _enemyRoot;
        private Renderer _enemyRenderer;
        private Vector3 _enemyBasePos = new Vector3(0f, 3.05f, 2.8f);
        private float _enemyHitTimer;
        private float _enemyAttackLungeTimer;
        private Coroutine _victoryRoutine;
        private ParticleSystem _ambientMagic;
        private ParticleSystem _sakuraParticles;

        private Material _baseLitMat;
        private Material _baseSpriteMat;
        private Material _baseParticleMat;

        private void Awake()
        {
            _baseLitMat = Resources.Load<Material>("BaseMaterials/BaseLit");
            _baseSpriteMat = Resources.Load<Material>("BaseMaterials/BaseSprite");
            _baseParticleMat = Resources.Load<Material>("BaseMaterials/BaseParticle");

            if (_baseLitMat == null)
            {
                GameObject tmp = GameObject.CreatePrimitive(PrimitiveType.Cube);
                _baseLitMat = new Material(tmp.GetComponent<Renderer>().sharedMaterial);
                Destroy(tmp);
            }
            if (_baseSpriteMat == null)
            {
                Shader s = Shader.Find("Sprites/Default");
                _baseSpriteMat = s != null ? new Material(s) : new Material(_baseLitMat);
            }
            if (_baseParticleMat == null)
            {
                _baseParticleMat = new Material(_baseSpriteMat);
            }

            SetupCameraAndLighting();
            BuildClassroom();
            BuildMagicCircles();
            BuildFloatingCrystals();
            BuildAmbientParticles();
            BuildEnemyBillboard();
        }

        private void SetupCameraAndLighting()
        {
            _cam = Camera.main;
            if (_cam == null)
            {
                GameObject camObj = new GameObject("Main Camera");
                camObj.tag = "MainCamera";
                _cam = camObj.AddComponent<Camera>();
                camObj.AddComponent<AudioListener>();
            }
            _cam.clearFlags = CameraClearFlags.SolidColor;
            _cam.backgroundColor = new Color(0.06f, 0.08f, 0.16f);
            _cam.fieldOfView = 48f;
            _cam.transform.position = new Vector3(0f, 2.5f, -5.8f);
            _cam.transform.LookAt(new Vector3(0f, 2.1f, 3f));

            RenderSettings.ambientMode = UnityEngine.Rendering.AmbientMode.Flat;
            RenderSettings.ambientLight = new Color(0.45f, 0.42f, 0.56f);
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogColor = new Color(0.11f, 0.10f, 0.20f);
            RenderSettings.fogDensity = 0.032f;

            // 黄金色の夕陽（窓から差し込む光）
            GameObject sunObj = new GameObject("SunsetLight");
            Light sun = sunObj.AddComponent<Light>();
            sun.type = LightType.Directional;
            sun.color = new Color(1f, 0.84f, 0.62f);
            sun.intensity = 1.45f;
            sunObj.transform.rotation = Quaternion.Euler(28f, -38f, 0f);

            // 魔法の青緑ポイントライト（黒板の魔法陣用）
            GameObject magicLightObj = new GameObject("MagicCircleLight");
            Light ml = magicLightObj.AddComponent<Light>();
            ml.type = LightType.Point;
            ml.color = new Color(0.25f, 0.95f, 0.85f);
            ml.intensity = 3.2f;
            ml.range = 14f;
            magicLightObj.transform.position = new Vector3(0f, 2.4f, 2.5f);

            // 温かみのある教室ライト
            GameObject warmObj = new GameObject("WarmRoomLight");
            Light wl = warmObj.AddComponent<Light>();
            wl.type = LightType.Point;
            wl.color = new Color(1f, 0.82f, 0.55f);
            wl.intensity = 2.0f;
            wl.range = 18f;
            warmObj.transform.position = new Vector3(-3.5f, 4.2f, -1.5f);
        }

        private Material MakeLitMat(Color color, float smoothness = 0.25f, Color? emission = null)
        {
            Material m = new Material(_baseLitMat);
            m.color = color;
            if (m.HasProperty("_BaseColor")) m.SetColor("_BaseColor", color);
            if (m.HasProperty("_Smoothness")) m.SetFloat("_Smoothness", smoothness);
            if (m.HasProperty("_Glossiness")) m.SetFloat("_Glossiness", smoothness);
            if (emission.HasValue)
            {
                m.EnableKeyword("_EMISSION");
                m.SetColor("_EmissionColor", emission.Value);
            }
            return m;
        }

        private Material MakeTransparentMat(Texture2D tex, Color tint)
        {
            Material m = new Material(_baseSpriteMat);
            m.mainTexture = tex;
            m.color = tint;
            return m;
        }

        private Material MakeParticleMat(Color tint)
        {
            Material m = new Material(_baseParticleMat);
            m.color = tint;
            return m;
        }

        private GameObject CreateBox(string name, Vector3 pos, Vector3 scale, Material mat, Transform parent = null)
        {
            GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            go.GetComponent<Renderer>().sharedMaterial = mat;
            Destroy(go.GetComponent<Collider>());
            return go;
        }

        private void BuildClassroom()
        {
            Transform root = new GameObject("Classroom3D").transform;

            Material woodFloor = MakeLitMat(new Color(0.42f, 0.27f, 0.16f), 0.35f);
            Material wallCream = MakeLitMat(new Color(0.86f, 0.82f, 0.72f), 0.1f);
            Material woodDark = MakeLitMat(new Color(0.30f, 0.18f, 0.10f), 0.3f);
            Material boardGreen = MakeLitMat(new Color(0.08f, 0.26f, 0.19f), 0.15f, new Color(0.02f, 0.08f, 0.06f));
            Material goldTrim = MakeLitMat(new Color(0.95f, 0.76f, 0.28f), 0.7f, new Color(0.35f, 0.25f, 0.05f));
            Material windowGlow = MakeLitMat(new Color(1f, 0.86f, 0.58f), 0.5f, new Color(1.2f, 0.85f, 0.45f));

            // 床・天井・壁
            CreateBox("Floor", new Vector3(0f, -0.1f, 0f), new Vector3(14f, 0.2f, 14f), woodFloor, root);
            CreateBox("Ceiling", new Vector3(0f, 6.2f, 0f), new Vector3(14f, 0.2f, 14f), wallCream, root);
            CreateBox("FrontWall", new Vector3(0f, 3.0f, 5.2f), new Vector3(14f, 6.4f, 0.3f), wallCream, root);
            CreateBox("RightWall", new Vector3(6.8f, 3.0f, 0f), new Vector3(0.3f, 6.4f, 14f), wallCream, root);

            // 左の窓壁（夕焼けの光が差し込むファンタジー窓）
            CreateBox("LeftWallBottom", new Vector3(-6.8f, 0.9f, 0f), new Vector3(0.3f, 1.8f, 14f), woodDark, root);
            CreateBox("LeftWallTop", new Vector3(-6.8f, 5.3f, 0f), new Vector3(0.3f, 1.8f, 14f), wallCream, root);
            for (int i = -1; i <= 1; i++)
            {
                CreateBox($"WindowGlow_{i}", new Vector3(-6.9f, 3.1f, i * 3.6f), new Vector3(0.08f, 2.5f, 2.8f), windowGlow, root);
                CreateBox($"WindowPillar_{i}", new Vector3(-6.75f, 3.1f, i * 3.6f + 1.6f), new Vector3(0.35f, 2.8f, 0.35f), woodDark, root);
            }

            // 教壇
            CreateBox("Podium", new Vector3(0f, 0.14f, 4.1f), new Vector3(6.4f, 0.28f, 1.9f), woodDark, root);
            // 巨大な黒板 + 金と木の装飾枠
            CreateBox("Chalkboard", new Vector3(0f, 2.65f, 4.95f), new Vector3(6.8f, 2.9f, 0.12f), boardGreen, root);
            CreateBox("FrameTop", new Vector3(0f, 4.16f, 4.90f), new Vector3(7.1f, 0.18f, 0.22f), woodDark, root);
            CreateBox("FrameBottom", new Vector3(0f, 1.14f, 4.86f), new Vector3(7.1f, 0.20f, 0.30f), woodDark, root);
            CreateBox("FrameLeft", new Vector3(-3.46f, 2.65f, 4.90f), new Vector3(0.18f, 3.1f, 0.22f), woodDark, root);
            CreateBox("FrameRight", new Vector3(3.46f, 2.65f, 4.90f), new Vector3(0.18f, 3.1f, 0.22f), woodDark, root);
            // 魔法の金装飾コーナー
            CreateBox("GoldTL", new Vector3(-3.46f, 4.16f, 4.82f), new Vector3(0.32f, 0.32f, 0.14f), goldTrim, root);
            CreateBox("GoldTR", new Vector3(3.46f, 4.16f, 4.82f), new Vector3(0.32f, 0.32f, 0.14f), goldTrim, root);
            CreateBox("GoldBL", new Vector3(-3.46f, 1.14f, 4.82f), new Vector3(0.32f, 0.32f, 0.14f), goldTrim, root);
            CreateBox("GoldBR", new Vector3(3.46f, 1.14f, 4.82f), new Vector3(0.32f, 0.32f, 0.14f), goldTrim, root);

            // 生徒用の木の机（左右に並べて奥行きを演出）
            Material deskTop = MakeLitMat(new Color(0.68f, 0.49f, 0.28f), 0.3f);
            Material deskLeg = MakeLitMat(new Color(0.28f, 0.30f, 0.34f), 0.5f);
            float[] xs = { -3.4f, 3.4f };
            float[] zs = { -0.6f, -2.8f, -5.0f };
            foreach (float x in xs)
            {
                foreach (float z in zs)
                {
                    Transform desk = new GameObject("Desk").transform;
                    desk.SetParent(root, false);
                    desk.localPosition = new Vector3(x, 0f, z);
                    CreateBox("Top", new Vector3(0f, 0.78f, 0f), new Vector3(1.35f, 0.08f, 0.85f), deskTop, desk);
                    CreateBox("L1", new Vector3(-0.55f, 0.39f, -0.32f), new Vector3(0.06f, 0.78f, 0.06f), deskLeg, desk);
                    CreateBox("L2", new Vector3(0.55f, 0.39f, -0.32f), new Vector3(0.06f, 0.78f, 0.06f), deskLeg, desk);
                    CreateBox("L3", new Vector3(-0.55f, 0.39f, 0.32f), new Vector3(0.06f, 0.78f, 0.06f), deskLeg, desk);
                    CreateBox("L4", new Vector3(0.55f, 0.39f, 0.32f), new Vector3(0.06f, 0.78f, 0.06f), deskLeg, desk);
                }
            }
        }

        private Texture2D GenerateMagicCircleTexture(int size, Color mainColor, Color accentColor)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] pixels = new Color[size * size];
            float half = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - half) / half;
                    float ny = (y - half) / half;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = Mathf.Atan2(ny, nx);

                    float alpha = 0f;
                    // 外リング・中リング・内リング
                    if (Mathf.Abs(r - 0.92f) < 0.025f || Mathf.Abs(r - 0.82f) < 0.015f ||
                        Mathf.Abs(r - 0.58f) < 0.02f || Mathf.Abs(r - 0.26f) < 0.015f)
                    {
                        alpha = 1f;
                    }
                    // ルーン風の放射目盛り
                    if (r > 0.82f && r < 0.92f && Mathf.Sin(a * 24f) > 0.55f)
                    {
                        alpha = Mathf.Max(alpha, 0.9f);
                    }
                    // 六芒星（2つの正三角形）
                    float tri1 = Mathf.Cos(a * 3f);
                    float tri2 = Mathf.Cos(a * 3f + Mathf.PI);
                    if (r < 0.80f && r > 0.15f)
                    {
                        float starR1 = 0.40f / Mathf.Max(0.45f, Mathf.Abs(Mathf.Cos((a % (Mathf.PI * 2f / 3f)) - Mathf.PI / 3f)));
                        float starR2 = 0.40f / Mathf.Max(0.45f, Mathf.Abs(Mathf.Cos(((a + Mathf.PI) % (Mathf.PI * 2f / 3f)) - Mathf.PI / 3f)));
                        if (Mathf.Abs(r - starR1) < 0.018f || Mathf.Abs(r - starR2) < 0.018f)
                            alpha = Mathf.Max(alpha, 0.85f);
                        if (Mathf.Abs(r - (0.58f + 0.06f * tri1)) < 0.012f || Mathf.Abs(r - (0.58f + 0.06f * tri2)) < 0.012f)
                            alpha = Mathf.Max(alpha, 0.5f);
                    }

                    // 中心の淡い魔力グロー
                    float glow = Mathf.Clamp01(1f - r) * 0.18f;
                    Color col = Color.Lerp(mainColor, accentColor, r);
                    col.a = Mathf.Clamp01(alpha + glow);
                    pixels[y * size + x] = col;
                }
            }

            tex.SetPixels(pixels);
            tex.Apply();
            return tex;
        }

        private void BuildMagicCircles()
        {
            Texture2D floorTex = GenerateMagicCircleTexture(256, new Color(0.25f, 1f, 0.85f), new Color(1f, 0.85f, 0.35f));
            GameObject floorQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            floorQuad.name = "FloorMagicCircle";
            Destroy(floorQuad.GetComponent<Collider>());
            floorQuad.transform.position = new Vector3(0f, 0.04f, 1.2f);
            floorQuad.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            floorQuad.transform.localScale = new Vector3(6.4f, 6.4f, 1f);
            floorQuad.GetComponent<Renderer>().sharedMaterial = MakeTransparentMat(floorTex, new Color(1f, 1f, 1f, 0.85f));
            _floorCircle = floorQuad.transform;

            Texture2D boardTex = GenerateMagicCircleTexture(256, new Color(1f, 0.82f, 0.32f), new Color(0.45f, 0.95f, 1f));
            GameObject boardQuad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            boardQuad.name = "BoardMagicCircle";
            Destroy(boardQuad.GetComponent<Collider>());
            boardQuad.transform.position = new Vector3(0f, 2.55f, 4.72f);
            boardQuad.transform.localScale = new Vector3(3.6f, 3.6f, 1f);
            boardQuad.GetComponent<Renderer>().sharedMaterial = MakeTransparentMat(boardTex, new Color(1f, 1f, 1f, 0.72f));
            _boardCircle = boardQuad.transform;
        }

        private void BuildFloatingCrystals()
        {
            Vector3[] positions =
            {
                new Vector3(-4.2f, 2.8f, 3.2f),
                new Vector3(4.2f, 2.8f, 3.2f),
                new Vector3(-4.5f, 3.6f, -0.5f),
                new Vector3(4.5f, 3.6f, -0.5f),
            };
            Color[] colors =
            {
                new Color(0.3f, 0.95f, 0.85f),
                new Color(1f, 0.82f, 0.3f),
                new Color(1f, 0.45f, 0.65f),
                new Color(0.45f, 0.72f, 1f),
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject c = GameObject.CreatePrimitive(PrimitiveType.Cube);
                c.name = $"MagicCrystal_{i}";
                Destroy(c.GetComponent<Collider>());
                c.transform.position = positions[i];
                c.transform.localScale = new Vector3(0.36f, 0.72f, 0.36f);
                c.transform.rotation = Quaternion.Euler(25f, 45f, 25f);
                c.GetComponent<Renderer>().sharedMaterial = MakeLitMat(colors[i], 0.9f, colors[i] * 1.4f);
                _crystals.Add(c.transform);
            }
        }

        private Texture2D GenerateSoftGlowTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            float half = size * 0.5f;
            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    float nx = (x - half) / half;
                    float ny = (y - half) / half;
                    float r = Mathf.Sqrt(nx * nx + ny * ny);
                    float a = Mathf.Pow(Mathf.Clamp01(1f - r), 2.4f);
                    // 十字の小さなきらめき
                    float star = Mathf.Clamp01(1f - Mathf.Abs(nx) * 8f) * Mathf.Clamp01(1f - Mathf.Abs(ny) * 1.4f)
                               + Mathf.Clamp01(1f - Mathf.Abs(ny) * 8f) * Mathf.Clamp01(1f - Mathf.Abs(nx) * 1.4f);
                    float alpha = Mathf.Clamp01(a + star * 0.45f * Mathf.Clamp01(1f - r));
                    px[y * size + x] = new Color(1f, 1f, 1f, alpha);
                }
            }
            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        private Texture2D GenerateSakuraPetalTexture(int size)
        {
            Texture2D tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
            Color[] px = new Color[size * size];
            float half = size * 0.5f;

            for (int y = 0; y < size; y++)
            {
                for (int x = 0; x < size; x++)
                {
                    // u: -1..1（横）, v: -1..1（下=根元, 上=花びら先端）
                    float u = (x - half) / (half * 0.88f);
                    float v = (y - half) / (half * 0.90f);

                    // 桜の花びら輪郭：下はすぼまり、上はふっくら＋中央にV字の切れ込み
                    float widthScale = Mathf.Lerp(0.32f, 0.78f, Mathf.Clamp01((v + 1f) * 0.55f));
                    float tipNotch = v > 0.35f ? 0.28f * Mathf.Exp(-u * u * 18f) * Mathf.Clamp01((v - 0.35f) / 0.65f) : 0f;
                    float adjV = v + tipNotch;
                    float dist = (u * u) / (widthScale * widthScale) + adjV * adjV;

                    float alpha = Mathf.Clamp01((1.0f - dist) * 5.5f);
                    if (alpha > 0f)
                    {
                        // 根元は少し濃い桃色、中央〜先端は透明感のある淡い桜色
                        float grad = Mathf.Clamp01((v + 1f) * 0.5f);
                        Color basePink = new Color(1f, 0.66f, 0.78f, 1f);
                        Color tipWhite = new Color(1f, 0.92f, 0.96f, 1f);
                        Color col = Color.Lerp(basePink, tipWhite, grad);
                        // うっすら花脈の陰影
                        float vein = 1f - 0.06f * Mathf.Exp(-u * u * 40f);
                        col.r *= vein;
                        col.g *= vein;
                        col.a = alpha * 0.94f;
                        px[y * size + x] = col;
                    }
                    else
                    {
                        px[y * size + x] = Color.clear;
                    }
                }
            }

            tex.SetPixels(px);
            tex.Apply();
            return tex;
        }

        private void BuildAmbientParticles()
        {
            Texture2D glowTex = GenerateSoftGlowTexture(64);
            Texture2D petalTex = GenerateSakuraPetalTexture(128);

            // キラキラ舞い上がる魔力パーティクル（ソフト発光テクスチャ）
            GameObject pObj = new GameObject("AmbientMagicParticles");
            pObj.transform.position = new Vector3(0f, 0.3f, 1.0f);
            _ambientMagic = pObj.AddComponent<ParticleSystem>();
            var main = _ambientMagic.main;
            main.startLifetime = new ParticleSystem.MinMaxCurve(3.8f, 5.5f);
            main.startSpeed = new ParticleSystem.MinMaxCurve(0.35f, 0.75f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.10f, 0.24f);
            main.startColor = new ParticleSystem.MinMaxGradient(new Color(0.45f, 1f, 0.92f, 0.85f), new Color(1f, 0.92f, 0.50f, 0.85f));
            main.maxParticles = 140;

            var emission = _ambientMagic.emission;
            emission.rateOverTime = 24f;

            var shape = _ambientMagic.shape;
            shape.shapeType = ParticleSystemShapeType.Box;
            shape.scale = new Vector3(11f, 0.5f, 9f);

            var pColLife = _ambientMagic.colorOverLifetime;
            pColLife.enabled = true;
            Gradient pGrad = new Gradient();
            pGrad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(1f, 0.2f), new GradientAlphaKey(1f, 0.75f), new GradientAlphaKey(0f, 1f) }
            );
            pColLife.color = pGrad;

            var psRenderer = _ambientMagic.GetComponent<ParticleSystemRenderer>();
            Material glowMat = MakeParticleMat(Color.white);
            glowMat.mainTexture = glowTex;
            psRenderer.sharedMaterial = glowMat;

            // 本格的な桜の花びらパーティクル（花びら形状＋3軸ひらひら回転＋風のゆらぎ＋フェード）
            GameObject sObj = new GameObject("SakuraParticles");
            sObj.transform.position = new Vector3(-5.4f, 4.6f, 1.2f);
            _sakuraParticles = sObj.AddComponent<ParticleSystem>();
            var smain = _sakuraParticles.main;
            smain.startLifetime = new ParticleSystem.MinMaxCurve(6.5f, 9.5f);
            smain.startSpeed = new ParticleSystem.MinMaxCurve(0.55f, 1.15f);
            smain.startSize = new ParticleSystem.MinMaxCurve(0.14f, 0.26f);
            smain.startRotation3D = true;
            smain.startRotationX = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            smain.startRotationY = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            smain.startRotationZ = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
            smain.startColor = new ParticleSystem.MinMaxGradient(
                new Color(1f, 0.86f, 0.92f, 0.95f),
                new Color(1f, 0.74f, 0.84f, 0.95f)
            );
            smain.gravityModifier = 0.045f;
            smain.maxParticles = 120;

            var sem = _sakuraParticles.emission;
            sem.rateOverTime = 11f;

            var sshape = _sakuraParticles.shape;
            sshape.shapeType = ParticleSystemShapeType.Box;
            sshape.scale = new Vector3(1.2f, 2.8f, 8.0f);
            sObj.transform.rotation = Quaternion.Euler(14f, 82f, 0f);

            var srot = _sakuraParticles.rotationOverLifetime;
            srot.enabled = true;
            srot.separateAxes = true;
            srot.x = new ParticleSystem.MinMaxCurve(-2.2f, 2.2f);
            srot.y = new ParticleSystem.MinMaxCurve(-2.6f, 2.6f);
            srot.z = new ParticleSystem.MinMaxCurve(-1.8f, 1.8f);

            var snoise = _sakuraParticles.noise;
            snoise.enabled = true;
            snoise.strength = 0.65f;
            snoise.frequency = 0.35f;
            snoise.scrollSpeed = 0.25f;
            snoise.damping = true;

            var scol = _sakuraParticles.colorOverLifetime;
            scol.enabled = true;
            Gradient sGrad = new Gradient();
            sGrad.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(0f, 0f), new GradientAlphaKey(0.95f, 0.12f), new GradientAlphaKey(0.9f, 0.82f), new GradientAlphaKey(0f, 1f) }
            );
            scol.color = sGrad;

            Material petalMat = MakeTransparentMat(petalTex, Color.white);
            _sakuraParticles.GetComponent<ParticleSystemRenderer>().sharedMaterial = petalMat;
        }

        private void BuildEnemyBillboard()
        {
            _enemyRoot = new GameObject("Enemy3D");
            _enemyRoot.transform.position = _enemyBasePos;

            // 敵の背後に浮かぶ召喚魔法陣（3D空間になじませる光リング）
            Texture2D haloTex = GenerateMagicCircleTexture(256, new Color(0.35f, 0.95f, 1f), new Color(1f, 0.72f, 0.35f));
            GameObject halo = GameObject.CreatePrimitive(PrimitiveType.Quad);
            halo.name = "EnemySummonHalo";
            Destroy(halo.GetComponent<Collider>());
            halo.transform.SetParent(_enemyRoot.transform, false);
            halo.transform.localPosition = new Vector3(0f, 0f, 0.25f);
            halo.transform.localScale = new Vector3(2.85f, 2.85f, 1f);
            halo.GetComponent<Renderer>().sharedMaterial = MakeTransparentMat(haloTex, new Color(1f, 1f, 1f, 0.65f));
            _enemyHalo = halo.transform;

            // 敵を包む浮遊魔力オーラパーティクル
            GameObject auraObj = new GameObject("EnemyAura");
            auraObj.transform.SetParent(_enemyRoot.transform, false);
            auraObj.transform.localPosition = new Vector3(0f, -0.3f, 0.1f);
            ParticleSystem aura = auraObj.AddComponent<ParticleSystem>();
            var am = aura.main;
            am.startLifetime = 2.0f;
            am.startSpeed = 0.55f;
            am.startSize = new ParticleSystem.MinMaxCurve(0.06f, 0.16f);
            am.startColor = new ParticleSystem.MinMaxGradient(new Color(0.35f, 1f, 0.92f, 0.8f), new Color(1f, 0.85f, 0.45f, 0.8f));
            var aem = aura.emission;
            aem.rateOverTime = 22f;
            var ash = aura.shape;
            ash.shapeType = ParticleSystemShapeType.Circle;
            ash.radius = 0.95f;
            aura.GetComponent<ParticleSystemRenderer>().sharedMaterial = MakeParticleMat(Color.white);

            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(quad.GetComponent<Collider>());
            quad.transform.SetParent(_enemyRoot.transform, false);
            quad.transform.localScale = new Vector3(2.45f, 2.45f, 1f);
            _enemyRenderer = quad.GetComponent<Renderer>();
            _enemyRoot.SetActive(false);
        }

        public void SetCameraMode(CameraMode mode)
        {
            _mode = mode;
            if (mode != CameraMode.Result && _victoryRoutine != null)
            {
                StopCoroutine(_victoryRoutine);
                _victoryRoutine = null;
            }
        }

        public void ShowEnemy(string resourcePath)
        {
            if (_enemyRoot == null) return;
            Texture2D tex = Resources.Load<Texture2D>(resourcePath);
            if (tex != null && _enemyRenderer != null)
            {
                _enemyRenderer.sharedMaterial = MakeTransparentMat(tex, Color.white);
            }
            _enemyRoot.SetActive(true);
        }

        public void HideEnemy()
        {
            if (_enemyRoot != null) _enemyRoot.SetActive(false);
        }

        public void PlayMagicAttackEffect(Color color, bool isBigSkill = false)
        {
            StartCoroutine(MagicBoltRoutine(color, isBigSkill));
        }

        public void PlayEnemyAttackEffect()
        {
            StartCoroutine(EnemyAttackRoutine());
        }

        public void PlayVictoryCelebration()
        {
            if (_victoryRoutine != null) StopCoroutine(_victoryRoutine);
            _victoryRoutine = StartCoroutine(VictoryCelebrationRoutine());
        }

        public void TriggerCameraShake(float intensity = 0.22f, float duration = 0.35f)
        {
            _shakeIntensity = intensity;
            _shakeTimer = duration;
        }

        private IEnumerator MagicBoltRoutine(Color color, bool isBigSkill)
        {
            GameObject bolt = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(bolt.GetComponent<Collider>());
            bolt.transform.localScale = Vector3.one * (isBigSkill ? 0.95f : 0.52f);
            bolt.GetComponent<Renderer>().sharedMaterial = MakeLitMat(color, 1f, color * 3.0f);

            // 魔法弾の光の尾パーティクル
            ParticleSystem trail = bolt.AddComponent<ParticleSystem>();
            var tm = trail.main;
            tm.startLifetime = 0.22f;
            tm.startSpeed = 0.4f;
            tm.startSize = isBigSkill ? 0.45f : 0.24f;
            tm.startColor = color;
            var tem = trail.emission;
            tem.rateOverTime = 60f;
            trail.GetComponent<ParticleSystemRenderer>().sharedMaterial = MakeParticleMat(color);

            Vector3 start = new Vector3(Random.Range(-1.5f, 1.5f), 0.95f, -2.5f);
            Vector3 target = _enemyBasePos;
            float dur = isBigSkill ? 0.34f : 0.26f;
            float t = 0f;

            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                Vector3 pos = Vector3.Lerp(start, target, u);
                pos.y += Mathf.Sin(u * Mathf.PI) * 0.72f;
                bolt.transform.position = pos;
                yield return null;
            }

            Destroy(bolt);
            _enemyHitTimer = 0.42f;
            TriggerCameraShake(isBigSkill ? 0.34f : 0.18f, isBigSkill ? 0.45f : 0.28f);
            SpawnExplosion(target, color, isBigSkill ? 65 : 36);
            SpawnShockRing(target, color, isBigSkill ? 4.2f : 2.8f);
        }

        private IEnumerator EnemyAttackRoutine()
        {
            _enemyAttackLungeTimer = 0.42f;
            Color darkRed = new Color(1f, 0.18f, 0.32f);
            GameObject orb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            Destroy(orb.GetComponent<Collider>());
            orb.transform.localScale = Vector3.one * 0.65f;
            orb.GetComponent<Renderer>().sharedMaterial = MakeLitMat(darkRed, 1f, darkRed * 3.0f);

            Vector3 start = _enemyBasePos;
            Vector3 target = _cam != null ? _cam.transform.position + _cam.transform.forward * 1.4f : new Vector3(0f, 2.0f, -2.0f);
            float dur = 0.32f;
            float t = 0f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                orb.transform.position = Vector3.Lerp(start, target, u);
                orb.transform.localScale = Vector3.one * Mathf.Lerp(0.55f, 1.15f, u);
                yield return null;
            }

            Destroy(orb);
            TriggerCameraShake(0.36f, 0.42f);
            SpawnExplosion(target, darkRed, 45);
        }

        private void SpawnShockRing(Vector3 pos, Color color, float maxScale)
        {
            StartCoroutine(ShockRingRoutine(pos, color, maxScale));
        }

        private IEnumerator ShockRingRoutine(Vector3 pos, Color color, float maxScale)
        {
            Texture2D ringTex = GenerateMagicCircleTexture(128, color, Color.white);
            GameObject q = GameObject.CreatePrimitive(PrimitiveType.Quad);
            Destroy(q.GetComponent<Collider>());
            q.transform.position = pos + new Vector3(0f, 0f, -0.25f);
            Material m = MakeTransparentMat(ringTex, color);
            q.GetComponent<Renderer>().sharedMaterial = m;

            float t = 0f;
            const float dur = 0.38f;
            while (t < dur)
            {
                t += Time.deltaTime;
                float u = Mathf.Clamp01(t / dur);
                float s = Mathf.Lerp(0.5f, maxScale, u);
                q.transform.localScale = new Vector3(s, s, 1f);
                q.transform.Rotate(0f, 0f, 240f * Time.deltaTime);
                Color c = color;
                c.a = 1f - u;
                m.color = c;
                yield return null;
            }
            Destroy(q);
        }

        private IEnumerator VictoryCelebrationRoutine()
        {
            Color[] palette =
            {
                new Color(1f, 0.88f, 0.22f),
                new Color(1f, 0.42f, 0.68f),
                new Color(0.28f, 0.92f, 1f),
                new Color(0.38f, 1f, 0.56f),
                new Color(0.78f, 0.48f, 1f),
            };

            // 初回のド派手な3連花火
            for (int i = 0; i < 3; i++)
            {
                Vector3 pos = new Vector3((i - 1) * 2.4f, 3.0f + (i % 2) * 0.6f, 2.2f);
                SpawnExplosion(pos, palette[i % palette.Length], 75);
                SpawnShockRing(pos, palette[(i + 2) % palette.Length], 4.5f);
                yield return new WaitForSeconds(0.18f);
            }

            // 結果画面中もキラキラ花火＆紙吹雪を定期的に打ち上げ
            int count = 0;
            while (count < 18)
            {
                Vector3 pos = new Vector3(Random.Range(-3.4f, 3.4f), Random.Range(2.1f, 4.2f), Random.Range(1.2f, 3.2f));
                Color c = palette[count % palette.Length];
                SpawnExplosion(pos, c, 55);
                count++;
                yield return new WaitForSeconds(0.65f);
            }
        }

        private void SpawnExplosion(Vector3 pos, Color color, int count)
        {
            GameObject expObj = new GameObject("MagicExplosion");
            expObj.transform.position = pos;
            ParticleSystem ps = expObj.AddComponent<ParticleSystem>();
            var main = ps.main;
            main.duration = 0.4f;
            main.loop = false;
            main.startLifetime = 0.55f;
            main.startSpeed = new ParticleSystem.MinMaxCurve(3.5f, 8.0f);
            main.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.42f);
            main.startColor = color;
            var em = ps.emission;
            em.rateOverTime = 0;
            em.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });
            var sh = ps.shape;
            sh.shapeType = ParticleSystemShapeType.Sphere;
            sh.radius = 0.35f;
            ps.GetComponent<ParticleSystemRenderer>().sharedMaterial = MakeParticleMat(color);
            ps.Play();
            Destroy(expObj, 1.5f);
        }

        private void Update()
        {
            float t = Time.time;

            if (_floorCircle != null)
                _floorCircle.Rotate(0f, 0f, 14f * Time.deltaTime);
            if (_boardCircle != null)
                _boardCircle.Rotate(0f, 0f, -22f * Time.deltaTime);
            if (_enemyHalo != null)
                _enemyHalo.Rotate(0f, 0f, 32f * Time.deltaTime);

            for (int i = 0; i < _crystals.Count; i++)
            {
                Transform c = _crystals[i];
                c.Rotate(0f, 35f * Time.deltaTime, 0f, Space.World);
                Vector3 p = c.position;
                p.y += Mathf.Sin(t * 1.8f + i * 1.5f) * 0.0022f;
                c.position = p;
            }

            if (_enemyRoot != null && _enemyRoot.activeSelf)
            {
                Vector3 pos = _enemyBasePos;
                pos.y += Mathf.Sin(t * 2.4f) * 0.14f;
                if (_enemyHitTimer > 0f)
                {
                    _enemyHitTimer -= Time.deltaTime;
                    pos.x += Mathf.Sin(t * 65f) * 0.24f;
                }
                if (_enemyAttackLungeTimer > 0f)
                {
                    _enemyAttackLungeTimer -= Time.deltaTime;
                    float lunge = Mathf.Sin((_enemyAttackLungeTimer / 0.42f) * Mathf.PI);
                    pos.z -= lunge * 1.6f;
                }
                _enemyRoot.transform.position = pos;
            }

            // カメラモードごとのシネマティック移動
            Vector3 desiredPos;
            Vector3 desiredLook;
            switch (_mode)
            {
                case CameraMode.Lecture:
                    desiredPos = new Vector3(0f, 2.6f, -1.2f);
                    desiredLook = new Vector3(0f, 2.55f, 4.9f);
                    break;
                case CameraMode.Battle:
                    desiredPos = new Vector3(Mathf.Sin(t * 0.45f) * 0.25f, 2.25f, -3.5f);
                    desiredLook = new Vector3(0f, 2.15f, 3.2f);
                    break;
                case CameraMode.Story:
                    desiredPos = new Vector3(Mathf.Sin(t * 0.3f) * 0.55f, 2.4f, -4.6f);
                    desiredLook = new Vector3(0f, 2.3f, 4.5f);
                    break;
                default:
                    desiredPos = new Vector3(Mathf.Sin(t * 0.35f) * 0.9f, 2.65f, -5.6f);
                    desiredLook = new Vector3(0f, 2.3f, 3.8f);
                    break;
            }

            if (_shakeTimer > 0f)
            {
                _shakeTimer -= Time.deltaTime;
                desiredPos += Random.insideUnitSphere * _shakeIntensity;
            }

            _cam.transform.position = Vector3.Lerp(_cam.transform.position, desiredPos, Time.deltaTime * 4f);
            Quaternion targetRot = Quaternion.LookRotation(desiredLook - _cam.transform.position);
            _cam.transform.rotation = Quaternion.Slerp(_cam.transform.rotation, targetRot, Time.deltaTime * 4f);
        }
    }
}

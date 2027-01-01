using System.Collections.Generic;

namespace Osotati
{
    public enum PanelColor { Yellow, Red, Blue, Multi }

    public class StoryLineData
    {
        public string Speaker;     // "youmu" | "reimu" | "marisa" | "narrator"
        public string SpeakerName;
        public string Expression;  // "normal" | "happy" | "surprised" | "troubled" | "serious"
        public string Text;
        public string LeftChar;
        public string LeftExp;
        public string RightChar;
        public string RightExp;
        public string CenterChar;
        public string CenterExp;
        public int VoiceId;
    }

    public class LectureSlideData
    {
        public string Heading;
        public string BoardTitle;
        public string[] BoardPoints;
        public string ExampleProblem;
        public string[] ExampleSteps;
        public string ExampleAnswer;
        public string YoumuText;
        public string YoumuExp;
        public string StudentChar;
        public string StudentExp;
        public string StudentText;
        public string DiagramArt;
        public int YoumuVoiceId;
        public int StudentVoiceId;
    }

    public class MathQuestionData
    {
        public string Id;
        public string StageId;
        public string Category;
        public PanelColor Color;
        public int Difficulty;
        public string Prompt;
        public string[] Choices;
        public int AnswerIndex;
        public string Hint;
        public string[] ExplanationSteps;
        public string YoumuComment;
        public string DiagramArt;
        public int CommentVoiceId;
    }

    public class StageData
    {
        public string Id;
        public int ChapterNumber;
        public string ChapterTitle;
        public string Title;
        public string Subtitle;
        public string LevelLabel;
        public string EnemyName;
        public string EnemyTitle;
        public string EnemyArt;
        public int EnemyMaxHp;
        public int EnemyAttack;
        public int EnemyInterval;
        public bool IsBoss;
        public bool IsFinalStage;
        public StoryLineData[] IntroStory;
        public LectureSlideData[] Lecture;
        public StoryLineData[] OutroStory;
        public MathQuestionData[] Questions;
    }

    public static class GameDatabase
    {
        public static List<StageData> BuildStages()
        {
            var stages = new List<StageData>
            {
                // ============================================================
                // 第1章：魔法教室の計算トレーニング（既存ボイス 1..35 完全維持）
                // ============================================================
                new StageData
                {
                    Id = "ch1_s1",
                    ChapterNumber = 1,
                    ChapterTitle = "第1章：魔法教室の計算トレーニング",
                    Title = "1-1 まとめて計算するワザ",
                    Subtitle = "筆算しなくてもスッキリ解ける！工夫の練習",
                    LevelLabel = "レベル ★☆☆",
                    EnemyName = "チョークおばけ・ミョン",
                    EnemyTitle = "黒板からとび出したモンスター",
                    EnemyArt = "Art/enemy_ghost",
                    EnemyMaxHp = 520,
                    EnemyAttack = 140,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ ここは少しふしぎな小学校「遅達学園」の魔法教室。黒板のまえに魔法陣がきらめき、今日も楽しい算数の授業がはじまるよ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="はーい、みんな席についてー！今日の算数を教える、妖夢先生ですよ！黒板のまえにしっかり注目してくださいね！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="happy", Text="えーっ、また算数なのー？おやつのお団子を食べてからじゃダメなの、妖夢先生〜？" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="happy", Text="おいおい霊夢！この黒板の魔法陣から出てくるモンスターをたおしたら、ごほうびのおやつがもらえるんだぜ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="happy", Text="なっ…なんですって！？おやつがかかってるなら話はべつよ！やる気が出てきたわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="ふふっ、げんきんでよろしい！ではバトルの前に、黒板で「計算の工夫」のコツを説明しますよ！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：同じ数でまとめるワザ！",
                            BoardTitle = "まとめて計算する決まり",
                            BoardPoints = new[]
                            {
                                "○ × A ＋ ○ × B ＝ ○ × (A ＋ B)",
                                "○ × A − ○ × B ＝ ○ × (A − B)",
                                "とくに「3.14」は 途中で掛けず、最後に1回だけ掛けるのがコツ！"
                            },
                            ExampleProblem = "例題： 3.14 × 17 ＋ 3.14 × 3",
                            ExampleSteps = new[] { "同じ「3.14」でまとめる → 3.14 × (17 ＋ 3)", "カッコの中は 20 → 3.14 × 20" },
                            ExampleAnswer = "62.8",
                            YoumuText = "そのまま筆算するとたいへんな計算も、「同じ数が掛けられていないかな？」と探すだけであっという間に解けますよ！",
                            YoumuExp = "normal",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "おおっ！カッコの中が 20 や 100 みたいなキリのいい数になるようにできてるんだな！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：100・1000を作るペアと 計算の順番",
                            BoardTitle = "おぼえておきたいペアと 順番",
                            BoardPoints = new[]
                            {
                                "25 × 4 ＝ 100 ／ 125 × 8 ＝ 1000（これを作ると超カンタン！）",
                                "分数のカッコの外に掛け算があるときは、中に掛けて約分しよう！",
                                "計算の順番：①カッコの中 → ② ×・÷ → ③ ＋・−"
                            },
                            ExampleProblem = "例題： 25 × 12 × 3",
                            ExampleSteps = new[] { "12 を「4 × 3」に分ける → (25 × 4) × (3 × 3)", "100 × 9 ＝ 900" },
                            ExampleAnswer = "900",
                            YoumuText = "掛け算の順番を入れかえて 100 や 1000 を作るワザも強力です！さあ、魔法バトルにいきましょう！",
                            YoumuExp = "serious",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "これなら筆算しなくてもサクッと解けそうね！モンスターをたおしにいくわよ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぜー！同じ数でまとめて計算すると、めちゃくちゃスッキリ解けるな！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="ほんとね！めんどうな筆算を全部やらなくていいなら、わたしでもラクショーだわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="二人ともバッチリです！次は黒板のおくから、第1章のボス「さかさま計算ナイト」が出てくるみたいですよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch1_01", StageId="ch1_s1", Category="計算の工夫", Color=PanelColor.Yellow, Difficulty=1, Prompt="次の計算を 工夫して 求めましょう。\n12 × 37 + 12 × 63", Choices=new[]{"1100","1200","1240","1320"}, AnswerIndex=1, Hint="どちらの掛け算にも「12」が入っています。まとめて計算しましょう！", ExplanationSteps=new[]{"同じ「12」でまとめます。","12 × (37 + 63) = 12 × 100 = 1200"}, YoumuComment="筆算しなくても、まとめるだけで暗算できちゃいますね！" },
                        new MathQuestionData { Id="ch1_02", StageId="ch1_s1", Category="まざった計算", Color=PanelColor.Yellow, Difficulty=1, Prompt="次の計算をしましょう。\n180 − 12 × (15 − 7) ÷ 4", Choices=new[]{"144","152","156","168"}, AnswerIndex=2, Hint="計算の順番は「カッコの中」→「×・÷」→「＋・−」ですよ！", ExplanationSteps=new[]{"カッコの中：15 − 7 = 8","掛け算・割り算：12 × 8 ÷ 4 = 24","引き算：180 − 24 = 156"}, YoumuComment="12 ÷ 4 = 3 を先に計算して 3 × 8 = 24 とすると、もっとカンタンですよ！" },
                        new MathQuestionData { Id="ch1_03", StageId="ch1_s1", Category="3.14の工夫", Color=PanelColor.Multi, Difficulty=2, Prompt="次の計算を 工夫して 求めましょう。\n3.14 × 16 + 3.14 × 9", Choices=new[]{"75.36","78.5","81.64","84.78"}, AnswerIndex=1, Hint="3.14 でまとめると 3.14 × 25 になります。25 = 100 ÷ 4 を使うと速いです！", ExplanationSteps=new[]{"3.14 × (16 + 9) = 3.14 × 25","3.14 × 100 ÷ 4 = 314 ÷ 4 = 78.5"}, YoumuComment="3.14 は最後に1回だけ掛けるのが、算数マスターの秘密ワザです！" },
                        new MathQuestionData { Id="ch1_04", StageId="ch1_s1", Category="分数の計算", Color=PanelColor.Yellow, Difficulty=1, Prompt="次の計算をしましょう。\n(2/3 + 3/4) × 12", Choices=new[]{"15","17","19","21"}, AnswerIndex=1, Hint="カッコの中のそれぞれの分数に 12 を掛けて約分すると整数になります！", ExplanationSteps=new[]{"2/3 × 12 = 8","3/4 × 12 = 9","8 + 9 = 17"}, YoumuComment="分母の公倍数が外に掛けてあるときは、それぞれに掛けて約分するとスッキリしますね！" },
                        new MathQuestionData { Id="ch1_05", StageId="ch1_s1", Category="計算の工夫", Color=PanelColor.Blue, Difficulty=2, Prompt="次の計算を 工夫して 求めましょう。\n125 × 24 × 5", Choices=new[]{"12000","14500","15000","16000"}, AnswerIndex=2, Hint="125 × 8 = 1000 を作るために、24 を「8 × 3」に分けてみましょう！", ExplanationSteps=new[]{"24 を 8 × 3 に分けます。","(125 × 8) × (3 × 5) = 1000 × 15 = 15000"}, YoumuComment="「25 × 4 = 100」と「125 × 8 = 1000」は最強ペアです！" },
                        new MathQuestionData { Id="ch1_06", StageId="ch1_s1", Category="小数の工夫", Color=PanelColor.Yellow, Difficulty=1, Prompt="次の計算を 工夫して 求めましょう。\n2.5 × 3.6 − 1.5 × 3.6", Choices=new[]{"3.2","3.6","4.2","5.4"}, AnswerIndex=1, Hint="同じ「3.6」でまとめてみると…？", ExplanationSteps=new[]{"(2.5 − 1.5) × 3.6 = 1 × 3.6 = 3.6"}, YoumuComment="一瞬で答えが見えましたね！計算の前に式全体を見るクセをつけましょう。" }
                    }
                },
                new StageData
                {
                    Id = "ch1_s2",
                    ChapterNumber = 1,
                    ChapterTitle = "第1章：魔法教室の計算トレーニング",
                    Title = "1-2 □を求める計算と 分数・小数【BOSS】",
                    Subtitle = "うしろからたどる計算と 分数・小数のまざった問題！",
                    LevelLabel = "レベル ★★☆",
                    EnemyName = "さかさま計算ナイト",
                    EnemyTitle = "第1章のボス",
                    EnemyArt = "Art/enemy_boss_sword",
                    EnemyMaxHp = 760,
                    EnemyAttack = 170,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="さあ、2時間目は「□を求める計算」と「分数・小数のまざった計算」です！第1章のボス戦ですよ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="normal", Text="うわぁ、分数と小数がまざってるのって、見るだけで頭がぐるぐるしそう…。" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="happy", Text="だいじょうぶだぜ、霊夢！妖夢先生が黒板でわかりやすく教えてくれるから、まずは説明を聞こうぜ！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：□（しかく）を求める「さかさま計算」",
                            BoardTitle = "まちがえやすい2つのワナに気をつけよう！",
                            BoardPoints = new[]
                            {
                                "最後に計算する「＋・−」から ぎゃくにたどっていく",
                                "ワナ①： A − □ ＝ B のときは「□ ＝ A − B」（足し算にしない！）",
                                "ワナ②： A ÷ □ ＝ B のときは「□ ＝ A ÷ B」（掛け算にしない！）"
                            },
                            ExampleProblem = "例題： 30 − □ × 2 ＝ 14",
                            ExampleSteps = new[] { "「□ × 2」を ひとつのかたまりと見る", "30 − かたまり ＝ 14 → かたまり ＝ 16", "□ × 2 ＝ 16 → □ ＝ 8" },
                            ExampleAnswer = "□ ＝ 8",
                            YoumuText = "引き算や割り算の「うしろ」に□があるときだけ気をつければ、さかさま計算はバッチリです！",
                            YoumuExp = "serious",
                            StudentChar = "reimu",
                            StudentExp = "normal",
                            StudentText = "うしろに□があるときだけそのまま引く・割るのね！おぼえたわ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：小数と分数をパッとなおそう！",
                            BoardTitle = "おぼえておくとべんりな 小数⇔分数",
                            BoardPoints = new[]
                            {
                                "0.5 ＝ 1/2 ／ 0.25 ＝ 1/4 ／ 0.75 ＝ 3/4",
                                "0.2 ＝ 1/5 ／ 0.4 ＝ 2/5 ／ 0.6 ＝ 3/5 ／ 0.8 ＝ 4/5",
                                "0.125 ＝ 1/8 ／ 1.5 ＝ 3/2",
                                "分数の割り算は「分母と分子をひっくり返した掛け算」にして約分！"
                            },
                            YoumuText = "分数にそろえて約分するのがミスをなくすコツです。さあ、第1章のボスをたおしましょう！",
                            YoumuExp = "happy",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "バッチリ頭に入ったぜ！いくぞ霊夢、ボスを吹き飛ばしてやろう！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="おみごとー！！「さかさま計算ナイト」をたおして、第1章クリアです！二人ともよくがんばりました！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぁ！約束のお団子タイムね！もぐもぐ…おいしい〜！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="normal", Text="休み時間がおわったら、次は第2章「数の秘密」の授業ですよ！おたのしみに！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch1_07", StageId="ch1_s2", Category="□を求める計算", Color=PanelColor.Yellow, Difficulty=2, Prompt="次の式の □ にあてはまる数を求めましょう。\n(□ − 7) × 6 + 14 = 62", Choices=new[]{"13","14","15","16"}, AnswerIndex=2, Hint="最後に計算する「+ 14」から ぎゃくにもどしていきましょう！", ExplanationSteps=new[]{"(□ − 7) × 6 = 62 − 14 = 48","□ − 7 = 48 ÷ 6 = 8","□ = 8 + 7 = 15"}, YoumuComment="答えが出たら もとの式に入れて確かめるとバッチリです！" },
                        new MathQuestionData { Id="ch1_08", StageId="ch1_s2", Category="□と割り算", Color=PanelColor.Red, Difficulty=2, Prompt="次の式の □ にあてはまる数を求めましょう。\n48 ÷ (□ + 5) = 4", Choices=new[]{"6","7","8","9"}, AnswerIndex=1, Hint="「48 を何かで割ると 4 になる」ので、カッコの中全体が 48 ÷ 4 です！", ExplanationSteps=new[]{"□ + 5 = 48 ÷ 4 = 12","□ = 12 − 5 = 7"}, YoumuComment="割り算のうしろに□があるときは「そのまま割る」のがルールです！" },
                        new MathQuestionData { Id="ch1_09", StageId="ch1_s2", Category="分数と小数", Color=PanelColor.Multi, Difficulty=2, Prompt="次の計算を 分数で求めましょう。\n0.75 + 5/6 − 1/4", Choices=new[]{"7/6","4/3","3/2","5/3"}, AnswerIndex=1, Hint="0.75 = 3/4 になおすと、うしろの − 1/4 と先に引き算できてラクになります！", ExplanationSteps=new[]{"0.75 = 3/4 なので (3/4 − 1/4) + 5/6","1/2 + 5/6 = 3/6 + 5/6 = 8/6 = 4/3"}, YoumuComment="0.75 = 3/4 はパッと言えるようにしておきましょうね！" },
                        new MathQuestionData { Id="ch1_10", StageId="ch1_s2", Category="分数と小数", Color=PanelColor.Multi, Difficulty=3, Prompt="次の計算を 小数で求めましょう。\n2/3 ÷ 4/9 + 1.5 × 2/5", Choices=new[]{"1.8","2.1","2.4","2.7"}, AnswerIndex=1, Hint="前の割り算は ひっくり返した掛け算に。うしろは 1.5 = 3/2 にすると約分できます！", ExplanationSteps=new[]{"前：2/3 × 9/4 = 3/2 = 1.5","うしろ：3/2 × 2/5 = 3/5 = 0.6","合計：1.5 + 0.6 = 2.1"}, YoumuComment="ボス級の計算も、分数にそろえて約分すればコワくありません！" },
                        new MathQuestionData { Id="ch1_11", StageId="ch1_s2", Category="計算の工夫", Color=PanelColor.Yellow, Difficulty=2, Prompt="次の計算を 工夫して 求めましょう。\n99 × 47 + 47", Choices=new[]{"4600","4653","4700","4747"}, AnswerIndex=2, Hint="うしろの「+ 47」は「+ 1 × 47」と同じことですよ！", ExplanationSteps=new[]{"99 × 47 + 1 × 47 = (99 + 1) × 47 = 4700"}, YoumuComment="かくれた「× 1」を見ぬく、おもしろいひっかけ問題ですね！" },
                        new MathQuestionData { Id="ch1_12", StageId="ch1_s2", Category="□と引き算", Color=PanelColor.Blue, Difficulty=2, Prompt="次の式の □ にあてはまる数を求めましょう。\n36 − □ × 3 = 15", Choices=new[]{"5","6","7","8"}, AnswerIndex=2, Hint="「36 からいくつを引くと 15 になるか」をまず考えましょう！", ExplanationSteps=new[]{"□ × 3 = 36 − 15 = 21","□ = 21 ÷ 3 = 7"}, YoumuComment="引き算のうしろに□があるときは「そのまま引く」で落ち着いて解けましたね！" }
                    }
                },

                // ============================================================
                // 第2章：魔法の黒板と数の秘密（既存ボイス 36..67 完全維持）
                // ============================================================
                new StageData
                {
                    Id = "ch2_s1",
                    ChapterNumber = 2,
                    ChapterTitle = "第2章：魔法の黒板と数の秘密",
                    Title = "2-1 約数・倍数と くりかえしの決まり",
                    Subtitle = "公倍数・あまりの秘密・石並べのルールを解こう！",
                    LevelLabel = "レベル ★★☆",
                    EnemyName = "魔法の教科書・グリモア",
                    EnemyTitle = "図書室から来たモンスター",
                    EnemyArt = "Art/enemy_book",
                    EnemyMaxHp = 620,
                    EnemyAttack = 150,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 午後の教室では、黒板がキラキラと青く光りだした！どうやら「数の秘密」の授業がはじまるみたい。" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="normal", RightChar="marisa", RightExp="happy", Text="おおっ！約数とか倍数とか、パズルみたいな問題は大とくいだぜ！まかせてくれ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="normal", Text="ゆだんはダメですよ、魔理沙さん！あまりのある問題や、石がくりかえし並ぶ問題にはちょっとしたワナがあるんです。" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="normal", RightChar="marisa", RightExp="happy", Text="ふーん、それならバトルの前に黒板でワナの見やぶりかたを教えてちょうだい、妖夢先生！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：公倍数と あまりの秘密！",
                            BoardTitle = "倍数の3つのコツ",
                            BoardPoints = new[]
                            {
                                "「AでもBでも割り切れる」→ AとBの最小公倍数を探す！",
                                "「Aで割ると1たりない、Bで割っても1たりない」→ 最小公倍数 − 1",
                                "「AかBの倍数」＝ Aの個数 ＋ Bの個数 − (かさなった公倍数の個数)"
                            },
                            ExampleProblem = "例題： 3で割ると2あまり、4で割ると3あまる 一番小さい数は？",
                            ExampleSteps = new[] { "どちらも「あと1足せば割り切れる」ことに気づく！", "3と4の最小公倍数は 12 → 12 − 1 ＝ 11" },
                            ExampleAnswer = "11",
                            YoumuText = "「たりない数が同じ」ことに気づければ、最小公倍数から引くだけで一瞬です！",
                            YoumuExp = "normal",
                            StudentChar = "reimu",
                            StudentExp = "surprised",
                            StudentText = "あ、あまりがちがうように見えても「あと1たりない」でそろってるのね！すごい！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：くりかえしの決まりは「1組」と「あまり」で！",
                            BoardTitle = "くりかえし問題の3ステップ",
                            BoardPoints = new[]
                            {
                                "① 1組に何個並んでいるか 数える",
                                "② 「全部の数 ÷ 1組の個数 ＝ 何組 あまり 何個」を計算",
                                "③ 1組の中の数 × 組数 ＋ あまりのぶんを先頭から数えて足す！"
                            },
                            YoumuText = "図に区切り線を入れて1組ずつわけて考えるのがコツですよ！さあ、バトル開始です！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "1組ずつわければカンタンだな！よし、魔法の教科書と勝負だぜ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="「あと1足すと割り切れる」って考え方、なんだかなぞときみたいでおもしろかったわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="その調子です、霊夢さん！次はいよいよ第2章のボス戦！「数の並び」と「ピラミッドのなぞ」に挑戦しますよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch2_01", StageId="ch2_s1", Category="公倍数", Color=PanelColor.Blue, Difficulty=1, Prompt="1から100までの整数のうち、6でも8でも割り切れる数は何個ありますか。", Choices=new[]{"3個","4個","5個","6個"}, AnswerIndex=1, Hint="6と8の最小公倍数を求めて、100をその数で割りましょう！", ExplanationSteps=new[]{"6と8の最小公倍数は 24 です。","100 ÷ 24 = 4 あまり 4 → 4個"}, YoumuComment="6 × 8 = 48 ではなく、最小公倍数の 24 を使うのが大切なポイントですよ！" },
                        new MathQuestionData { Id="ch2_02", StageId="ch2_s1", Category="あまりと公倍数", Color=PanelColor.Multi, Difficulty=2, Prompt="4で割ると3あまり、5で割ると4あまる整数のうち、一番小さい数はいくつですか。", Choices=new[]{"15","19","23","39"}, AnswerIndex=1, Hint="どちらも「あと1たりない」数です！", ExplanationSteps=new[]{"1を足すと4と5の公倍数（20の倍数）になります。","20 − 1 = 19"}, YoumuComment="最小公倍数から たりないぶんを引けばOKです！" },
                        new MathQuestionData { Id="ch2_03", StageId="ch2_s1", Category="くりかえしの決まり", Color=PanelColor.Red, Difficulty=2, Prompt="黒石(●)と白石(○)が「●●○○○」の5個1組で並んでいます。\n左から37番目までに、黒石(●)は全部で何個ありますか。", Choices=new[]{"14個","15個","16個","17個"}, AnswerIndex=2, Hint="37 ÷ 5 ＝ 7組 あまり 2個。あまりの2個はどちらも…？", ExplanationSteps=new[]{"1組（5個）に●は2個。","37 ÷ 5 = 7組 あまり 2個","2 × 7 + 2 = 16個"}, YoumuComment="「何組できるか」と「あまりの並び」をていねいに見ればバッチリです！" },
                        new MathQuestionData { Id="ch2_04", StageId="ch2_s1", Category="約数と倍数", Color=PanelColor.Blue, Difficulty=2, Prompt="36と48の「最大公約数」と「最小公倍数」を足すと いくつですか。", Choices=new[]{"144","150","156","168"}, AnswerIndex=2, Hint="36と48を同じ数（12）で割ってみましょう！", ExplanationSteps=new[]{"最大公約数 ＝ 12","最小公倍数 ＝ 12 × 3 × 4 ＝ 144","12 + 144 ＝ 156"}, YoumuComment="まとめて割るやりかたを使うとすぐ見つかりますね！" },
                        new MathQuestionData { Id="ch2_05", StageId="ch2_s1", Category="倍数の個数", Color=PanelColor.Multi, Difficulty=2, Prompt="1から50までの整数のうち、3の倍数でも5の倍数でもない数は何個ありますか。", Choices=new[]{"23個","25個","27個","29個"}, AnswerIndex=2, Hint="「3の倍数」と「5の倍数」を足すと、15の倍数を2回数えてしまいますよ！", ExplanationSteps=new[]{"3の倍数：16個、5の倍数：10個、15の倍数：3個","3か5の倍数：16 + 10 − 3 = 23個","どちらでもない：50 − 23 = 27個"}, YoumuComment="かさなったぶん（15の倍数）を引くのを忘れないのがポイントです！" },
                        new MathQuestionData { Id="ch2_06", StageId="ch2_s1", Category="約数の個数", Color=PanelColor.Blue, Difficulty=1, Prompt="24の約数は 全部で何個ありますか。", Choices=new[]{"6個","7個","8個","10個"}, AnswerIndex=2, Hint="掛けて24になるペア（1×24, 2×12, ...）を書き出してみましょう！", ExplanationSteps=new[]{"1×24, 2×12, 3×8, 4×6","よって 8個 です。"}, YoumuComment="ペアで探すと数え忘れがなくなって安心ですね！" }
                    }
                },
                new StageData
                {
                    Id = "ch2_s2",
                    ChapterNumber = 2,
                    ChapterTitle = "第2章：魔法の黒板と数の秘密",
                    Title = "2-2 数の並びと ピラミッドのなぞ【BOSS】",
                    Subtitle = "同じ数ずつ増える並びや ピラミッドの決まりを見ぬけ！",
                    LevelLabel = "レベル ★★★",
                    EnemyName = "きらめく数のクリスタル",
                    EnemyTitle = "第2章のボス",
                    EnemyArt = "Art/enemy_boss_crystal",
                    EnemyMaxHp = 880,
                    EnemyAttack = 185,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="黒板のまえに「きらめく数のクリスタル」があらわれました！ここでは数の並びやピラミッドの問題が出ますよ！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="serious", RightChar="marisa", RightExp="serious", Text="決まりを見つけちゃえばこっちのもんだぜ！霊夢、2人で協力してクリアしようぜ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="serious", Text="ええ、まかせて！まずは妖夢先生の黒板説明を聞いて、バッチリ準備しましょう！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：同じ数ずつ増える並びと 合計のワザ",
                            BoardTitle = "数の並びの3つの式",
                            BoardPoints = new[]
                            {
                                "N番目の数 ＝ はじめの数 ＋ 増える数 × (N − 1)",
                                "何番目？ ＝ (その数 − はじめの数) ÷ 増える数 ＋ 1",
                                "全部の合計 ＝ (はじめの数 ＋ おわりの数) × 個数 ÷ 2"
                            },
                            ExampleProblem = "例題： 2, 5, 8, 11, … の10番目の数は？",
                            ExampleSteps = new[] { "はじめの数＝2、増える数＝3、間の数＝10 − 1 ＝ 9", "2 ＋ 3 × 9 ＝ 29" },
                            ExampleAnswer = "29",
                            YoumuText = "間の数は「番目 − 1」になることを覚えておけばカンタンです！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "normal",
                            StudentText = "「(番目 − 1)」を忘れないのがポイントだな！よし、覚えたぜ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：ピラミッドの並びと「0が何個並ぶ？」",
                            BoardTitle = "ボスをたおす2つの秘密ワザ",
                            BoardPoints = new[]
                            {
                                "ピラミッド：N段目の一番左 ＝「1つ前の段までの合計」＋ 1",
                                "おわりの0の個数：0は「2×5」で生まれる →「5で割れる回数」を数える！",
                                "※25（＝5×5）は「5」を2回もっているから、25の倍数のぶんも足し忘れないでね！"
                            },
                            YoumuText = "この2つのワザがあれば、第2章のボスもきっとたおせます！いってらっしゃい！",
                            YoumuExp = "happy",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "妖夢先生の黒板説明のおかげでバッチリわかったわ！さあ魔理沙、ボス戦いくわよ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぜー！！ピラミッドのなぞも「1つ前の段までの合計＋1」でバシッと解けたな！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="最初は難しそうに見えたけど、決まりがわかると気持ちいいわね！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="二人とも本当によくできました！はなまる満点です！これからの授業も楽しみにしていてくださいね！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch2_07", StageId="ch2_s2", Category="数の並び", Color=PanelColor.Yellow, Difficulty=2, Prompt="3, 7, 11, 15, 19, … のように4ずつ増える数の並びがあります。\n最初から数えて25番目の数はいくつですか。", Choices=new[]{"95","99","103","107"}, AnswerIndex=1, Hint="「はじめの数 ＋ 増える数 × (番目 − 1)」を使いましょう！", ExplanationSteps=new[]{"3 + 4 × (25 − 1) = 3 + 96 = 99"}, YoumuComment="25ではなく「25 − 1 = 24」を掛けるのが大切なポイントですよ！" },
                        new MathQuestionData { Id="ch2_08", StageId="ch2_s2", Category="マッチぼうの決まり", Color=PanelColor.Red, Difficulty=2, Prompt="マッチぼうで正方形を横に20個つなげて作るとき、マッチぼうは全部で何本いりますか。\n（1個で4本、2個で7本、3個で10本…）", Choices=new[]{"58本","60本","61本","64本"}, AnswerIndex=2, Hint="1個目は4本、2個目からは正方形が1個増えるごとに3本ずつ増えます！", ExplanationSteps=new[]{"4 + 3 × (20 − 1) = 4 + 57 = 61本"}, YoumuComment="「左はしの1本 ＋ 3本×20個 ＝ 61本」と見るとスッキリしますね！" },
                        new MathQuestionData { Id="ch2_09", StageId="ch2_s2", Category="ピラミッドのなぞ", Color=PanelColor.Multi, Difficulty=3, Prompt="1段目に「1」、2段目に「2, 3」、3段目に「4, 5, 6」…と数が並んでいます。\n10段目の「一番左の数」はいくつですか。", Choices=new[]{"45","46","55","56"}, AnswerIndex=1, Hint="まず「9段目までに全部で何個並んでいるか」を求めて、それに 1 を足しましょう！", ExplanationSteps=new[]{"9段目までの合計：(1 + 9) × 9 ÷ 2 = 45","10段目の一番左：45 + 1 = 46"}, YoumuComment="「1つ前の段の最後の数を求める」のがピラミッド攻略の秘密ワザです！" },
                        new MathQuestionData { Id="ch2_10", StageId="ch2_s2", Category="足し算のワザ", Color=PanelColor.Yellow, Difficulty=2, Prompt="次の合計を求めましょう。\n1 + 2 + 3 + … + 20", Choices=new[]{"190","200","210","220"}, AnswerIndex=2, Hint="「(はじめの数 ＋ おわりの数) × 個数 ÷ 2」を使いましょう！", ExplanationSteps=new[]{"(1 + 20) × 20 ÷ 2 = 21 × 10 = 210"}, YoumuComment="このワザを覚えておくと、長い足し算も一瞬で解けますよ！" },
                        new MathQuestionData { Id="ch2_11", StageId="ch2_s2", Category="0は何個並ぶ？", Color=PanelColor.Multi, Difficulty=3, Prompt="1から30までの整数を全部掛け合わせたとき、答えの一の位から「0」はつづけて何個並びますか。", Choices=new[]{"6個","7個","8個","9個"}, AnswerIndex=1, Hint="0は「2 × 5」で1個生まれます。5が何回掛けられているか数えましょう。25に注意！", ExplanationSteps=new[]{"5の倍数：30 ÷ 5 = 6個","25の倍数：30 ÷ 25 = 1個（5がもう1回ある）","合計：6 + 1 = 7個"}, YoumuComment="「25の倍数」を足し忘れないのが超ポイント！見ぬけたらすごいぞー！" },
                        new MathQuestionData { Id="ch2_12", StageId="ch2_s2", Category="何番目？", Color=PanelColor.Blue, Difficulty=2, Prompt="2, 5, 8, 11, … のように3ずつ増える数の並びがあります。\n62は最初から数えて何番目の数ですか。", Choices=new[]{"19番目","20番目","21番目","22番目"}, AnswerIndex=2, Hint="62は最初の2からいくつ増えていますか？3で割って「間の数」を出したら +1！", ExplanationSteps=new[]{"増えたぶん：62 − 2 = 60","間の数：60 ÷ 3 = 20","番目：20 + 1 = 21番目"}, YoumuComment="最後の「+ 1」を忘れないのがコツ！2 + 3 × 20 = 62 で確かめもOK！" }
                    }
                },

                // ============================================================
                // 第3章：校庭の速さと比の大レース
                // ============================================================
                new StageData
                {
                    Id = "ch3_s1",
                    ChapterNumber = 3,
                    ChapterTitle = "第3章：校庭の速さと比の大レース",
                    Title = "3-1 出会い・追いかけと 電車・川の速さ",
                    Subtitle = "2人の動きや 電車の通過・川の流れをスッキリ整理しよう！",
                    LevelLabel = "レベル ★★☆",
                    EnemyName = "風のウサギ式神・ハヤテ",
                    EnemyTitle = "校庭からかけこんだスピードモンスター",
                    EnemyArt = "Art/enemy_wind_runner",
                    EnemyMaxHp = 700,
                    EnemyAttack = 160,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 3時間目のチャイムが鳴ると、窓からさわやかな風がふきこみ、黒板に校庭のコースが浮かび上がった！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="normal", RightChar="marisa", RightExp="happy", Text="おっ、スピード勝負ならおれのホウキが一番速いぜ！どんな相手でも追いついてみせるぜ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="happy", Text="ちょっと魔理沙、黒板から金の時計をつけたウサギの式神がとび出してきたわよ！？なんだかすごく速そう…！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="あの子は「風のウサギ式神・ハヤテ」です！第3章では「速さ」の応用問題で競走しますよ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="2人が動く問題や、電車が橋をわたる問題も、図で整理すればびっくりするほどカンタンです。黒板を見てくださいね！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：向かい合う「出会い」と うしろから「追いかけ」",
                            BoardTitle = "2人が動くときの速さのルール",
                            BoardPoints = new[]
                            {
                                "向かい合って進む（反対向き）→ 1分で「速さの和（足し算）」ずつ近づく！",
                                "うしろから追いかける（同じ向き）→ 1分で「速さの差（引き算）」ずつ追いつく！",
                                "出会う・追いつく時間 ＝ はじめにはなれていた距離 ÷（速さの和 または 差）"
                            },
                            YoumuText = "「向かい合うなら足し算、追いかけるなら引き算」！1分あたりにどれだけ距離がちぢまるかを考えるのがコツですよ！",
                            YoumuExp = "normal",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "なるほどな！2人の速さを合わせたり引いたりすれば、いつもの「道のり÷速さ」で一発じゃないか！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：電車の通過と 川をのぼる船・くだる船",
                            BoardTitle = "電車と川のひっかけ防止ルール",
                            BoardPoints = new[]
                            {
                                "電車が橋やトンネルをわたりきる距離 ＝「橋の長さ ＋ 電車の長さ」！",
                                "川をくだる速さ ＝ 船の速さ ＋ 川の流れ ／ 川のぼり ＝ 船の速さ − 川の流れ",
                                "往復の平均の速さは「往復の合計距離 ÷ 往復の合計時間」で求める！（足して2で割らない！）"
                            },
                            YoumuText = "電車は「一番うしろが橋を出るまで」自分の長さのぶん余計に進みます。ここだけ気をつければハヤテにも勝てますよ！",
                            YoumuExp = "serious",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "自分の電車の長さを足すのね！ワナが見えたわ、いざスピード勝負よ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="よっしゃー！ウサギ式神のハヤテにスピード勝負で勝ったぜ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="電車の長さも往復の平均も、ワナにかからずスッキリ解けたわね！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="おみごとです！でも黒板の時計がカチコチ動きだしました…次は第3章のボス「からくり時計ナイト」との知恵くらべですよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch3_01", StageId="ch3_s1", Category="出会いの速さ", Color=PanelColor.Yellow, Difficulty=1, Prompt="1200mはなれた2つの場所から、霊夢は分速70m、魔理沙は分速80mで同時に向かい合って出発しました。\n2人が出会うのは何分後ですか。", Choices=new[]{"6分後","7分後","8分後","9分後"}, AnswerIndex=2, Hint="向かい合って進むときは、1分間に「70 + 80 = 150m」ずつ近づきます！", ExplanationSteps=new[]{"1分で近づく距離：70 + 80 = 150m","出会う時間：1200 ÷ 150 = 8分後"}, YoumuComment="向かい合って出会うときは「速さの和」で割れば一発ですね！" },
                        new MathQuestionData { Id="ch3_02", StageId="ch3_s1", Category="追いかけの速さ", Color=PanelColor.Yellow, Difficulty=2, Prompt="霊夢が分速60mで出発した6分後に、魔理沙が同じ場所から分速90mで追いかけました。\n魔理沙が出発してから何分後に追いつきますか。", Choices=new[]{"10分後","12分後","14分後","15分後"}, AnswerIndex=1, Hint="まず6分間で霊夢が何m先に進んでいるかを求めて、「速さの差」で割りましょう！", ExplanationSteps=new[]{"はじめの差：60 × 6 = 360m","1分でちぢまる差：90 − 60 = 30m","360 ÷ 30 = 12分後"}, YoumuComment="「先に進んだ距離 ÷ 速さの差」の2ステップでバッチリ解けます！" },
                        new MathQuestionData { Id="ch3_03", StageId="ch3_s1", Category="池のまわり", Color=PanelColor.Multi, Difficulty=3, Prompt="1周900mの池のまわりを2人が同じ場所から同時に回ります。\n反対向きだと5分で出会い、同じ向きだと15分で速い人が1周差をつけて追いつきます。速い人の分速は何mですか。", Choices=new[]{"分速100m","分速110m","分速120m","分速135m"}, AnswerIndex=2, Hint="900 ÷ 5 で「速さの和」、900 ÷ 15 で「速さの差」が出ます！和と差を足して2で割りましょう！", ExplanationSteps=new[]{"速さの和：900 ÷ 5 = 180m/分","速さの差：900 ÷ 15 = 60m/分","速い人：(180 + 60) ÷ 2 = 分速120m"}, YoumuComment="「和と差」がわかれば、(和＋差)÷2 で大きいほうがすぐ求まりますよ！" },
                        new MathQuestionData { Id="ch3_04", StageId="ch3_s1", Category="電車の通過", Color=PanelColor.Blue, Difficulty=2, Prompt="長さ140mの電車が、秒速20mで長さ360mの鉄橋をわたりはじめてから、一番うしろが完全にわたりおわるまでに何秒かかりますか。", Choices=new[]{"18秒","22秒","25秒","28秒"}, AnswerIndex=2, Hint="電車の先頭が進む距離は「鉄橋の長さ ＋ 電車の長さ」ですよ！", ExplanationSteps=new[]{"進む距離：360 + 140 = 500m","かかる時間：500 ÷ 20 = 25秒"}, YoumuComment="電車の自分の長さを足し忘れなかったですね！ナイスです！" },
                        new MathQuestionData { Id="ch3_05", StageId="ch3_s1", Category="川の流れと船", Color=PanelColor.Blue, Difficulty=2, Prompt="流れのない水の上では時速12kmで進む船があります。\n時速3kmで流れる川で、45kmはなれた上流と下流の町を往復すると、合計で何時間かかりますか。", Choices=new[]{"7時間","7.5時間","8時間","9時間"}, AnswerIndex=2, Hint="くだりは時速(12+3)km、のぼりは時速(12−3)kmになります！", ExplanationSteps=new[]{"くだり：45 ÷ (12 + 3) = 45 ÷ 15 = 3時間","のぼり：45 ÷ (12 − 3) = 45 ÷ 9 = 5時間","往復合計：3 + 5 = 8時間"}, YoumuComment="くだりとのぼりで速さが変わるのが川の問題のおもしろいところです！" },
                        new MathQuestionData { Id="ch3_06", StageId="ch3_s1", Category="往復の平均の速さ", Color=PanelColor.Multi, Difficulty=2, Prompt="家から公園まで、行きは時速4km、帰りは同じ道を時速6kmで往復しました。\n往復全体の平均の速さは時速何kmですか。", Choices=new[]{"時速4.5km","時速4.8km","時速5km","時速5.2km"}, AnswerIndex=1, Hint="時速5kmではありません！片道の距離を4と6の最小公倍数「12km」と決めて計算してみましょう！", ExplanationSteps=new[]{"片道を 12km とすると、行き3時間・帰り2時間で合計5時間","往復の距離 24km ÷ 5時間 = 時速4.8km"}, YoumuComment="距離が書いていないときは「最小公倍数で仮の距離を決める」と超カンタンです！" }
                    }
                },
                new StageData
                {
                    Id = "ch3_s2",
                    ChapterNumber = 3,
                    ChapterTitle = "第3章：校庭の速さと比の大レース",
                    Title = "3-2 比をそろえるワザと 仕事・食塩水【BOSS】",
                    Subtitle = "比の合体・協力する仕事・食塩水のビーカー計算をクリアしよう！",
                    LevelLabel = "レベル ★★★",
                    EnemyName = "からくり時計ナイト・クロノス",
                    EnemyTitle = "第3章のボス",
                    EnemyArt = "Art/enemy_boss_clock",
                    EnemyMaxHp = 920,
                    EnemyAttack = 190,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="黄金の歯車とともに、第3章のボス「からくり時計ナイト・クロノス」があらわれました！ここでは「割合と比」の文章題が出ます！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="normal", Text="うぅ…食塩水をまぜたり、何日かかる仕事を2人でやったりする問題って、式がごちゃごちゃになりやすいのよね…。" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="happy", Text="安心しろ霊夢！妖夢先生の「公倍数でそろえるワザ」と「ビーカー図」を使えば、分数を使わずにスッキリ解けるらしいぜ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="そのとおりです！黒板で3つの文章題を一気にカンタンにする魔法の整理術をお見せしますね！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：共通な比をそろえる ＆ 仕事全体を「公倍数」に！",
                            BoardTitle = "分数を使わずに解く2つのコツ",
                            BoardPoints = new[]
                            {
                                "A：B と B：C をつなぐときは、両方にある「B」を最小公倍数にそろえる！",
                                "やりとりをしても「2人の合計」が変わらないことに注目しよう！",
                                "仕事の問題は、全体の仕事量を「日数の最小公倍数」と決めると整数だけで解ける！"
                            },
                            YoumuText = "仕事全体を「1」ではなく「日数の最小公倍数（30など）」にするだけで、めんどうな分数計算がぜんぶ消えますよ！",
                            YoumuExp = "happy",
                            StudentChar = "reimu",
                            StudentExp = "surprised",
                            StudentText = "ほんとだ！10日と15日なら全体の仕事を30にすれば、1日に3と2進むだけね！わかりやすい！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：食塩水は「とけている塩の重さ」を追いかけよう！",
                            BoardTitle = "食塩水と割合の鉄則",
                            BoardPoints = new[]
                            {
                                "食塩の重さ ＝ 食塩水の重さ × こさ（10%なら × 0.1）",
                                "まぜた後のこさ(%) ＝ (塩の合計 ÷ 食塩水全体の合計) × 100",
                                "水をたしても「中にとけている塩の重さ」は変わらない！"
                            },
                            YoumuText = "ビーカーの中に「塩が何g入っているか」さえ書き出せば、どんなまぜ合わせも迷いません！ボス戦へいってらっしゃい！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "塩の重さだけ追いかければいいのか！よし、からくり時計ナイトと勝負だぜ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったわ！苦手だった食塩水も仕事の問題も、スラスラ解けて気持ちよかった〜！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="へへっ、これで第3章もクリアだな！さあ休み時間のおやつを食べたら、後半戦もこの調子でいくぜ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="二人ともたのもしくなりましたね！次は霊夢さんが大好きなひらめき分野、第4章「平面図形クラス」ですよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch3_07", StageId="ch3_s2", Category="比をそろえる", Color=PanelColor.Blue, Difficulty=2, Prompt="霊夢と魔理沙が持っているカードの枚数の比は 2：3、魔理沙と妖夢の比は 4：5 です。\n3人の合計が70枚のとき、魔理沙は何枚持っていますか。", Choices=new[]{"20枚","24枚","28枚","30枚"}, AnswerIndex=1, Hint="魔理沙の「3」と「4」を最小公倍数の「12」にそろえて、3人の比を作りましょう！", ExplanationSteps=new[]{"2：3 ＝ 8：12、4：5 ＝ 12：15 → 3人の比は 8：12：15","比の合計 8 + 12 + 15 = 35 → 1あたり 70 ÷ 35 = 2枚","魔理沙：12 × 2 = 24枚"}, YoumuComment="真ん中の人を最小公倍数でそろえれば、3人の比がピタッとつながります！" },
                        new MathQuestionData { Id="ch3_08", StageId="ch3_s2", Category="やりとりと比", Color=PanelColor.Yellow, Difficulty=2, Prompt="兄は900円、弟は500円持っています。\n兄から弟へ何円かあげたところ、兄と弟のお金の比が 4：3 になりました。兄は何円あげましたか。", Choices=new[]{"80円","100円","120円","150円"}, AnswerIndex=1, Hint="2人のあいだでお金をやりとりしても、「2人の合計1400円」は変わりません！", ExplanationSteps=new[]{"2人の合計：900 + 500 = 1400円（変わらない）","やりとり後の兄：1400 × 4/7 = 800円","あげた金額：900 − 800 = 100円"}, YoumuComment="「変わらない合計」に注目するのが、やりとり問題の黄金パターンです！" },
                        new MathQuestionData { Id="ch3_09", StageId="ch3_s2", Category="協力する仕事", Color=PanelColor.Multi, Difficulty=2, Prompt="ある花だんの手入れをするのに、霊夢1人では10日、魔理沙1人では15日かかります。\n2人でいっしょに作業すると何日で終わりますか。", Choices=new[]{"5日","6日","7日","8日"}, AnswerIndex=1, Hint="全体の仕事量を 10と15の最小公倍数「30」と決めてみましょう！", ExplanationSteps=new[]{"仕事全体を 30 とすると、1日に霊夢は3、魔理沙は2進む","2人いっしょなら 1日に 3 + 2 = 5 進む","30 ÷ 5 = 6日"}, YoumuComment="最小公倍数で仕事量を決めると、暗算で解けるくらいスッキリしますね！" },
                        new MathQuestionData { Id="ch3_10", StageId="ch3_s2", Category="食塩水のまぜ合わせ", Color=PanelColor.Blue, Difficulty=2, Prompt="こさ8%の食塩水200gと、こさ14%の食塩水100gをまぜ合わせると、こさ何%の食塩水になりますか。", Choices=new[]{"9%","10%","11%","12%"}, AnswerIndex=1, Hint="それぞれの食塩水にとけている「食塩の重さ(g)」を出して足し算しましょう！", ExplanationSteps=new[]{"食塩の重さ：200×0.08 = 16g と 100×0.14 = 14g（合計30g）","食塩水全体の重さ：200 + 100 = 300g","こさ：30 ÷ 300 × 100 = 10%"}, YoumuComment="塩が合計30g、全体が300g！ビーカーの中身を書き出せばバッチリです！" },
                        new MathQuestionData { Id="ch3_11", StageId="ch3_s2", Category="食塩水をうすめる", Color=PanelColor.Yellow, Difficulty=2, Prompt="こさ12%の食塩水300gに、水を100gたしてよくまぜると、こさは何%になりますか。", Choices=new[]{"8%","9%","10%","11%"}, AnswerIndex=1, Hint="水をたしても食塩の重さ（300 × 0.12）は変わりません。全体の重さだけ400gになります！", ExplanationSteps=new[]{"食塩の重さ：300 × 0.12 = 36g（変わらない）","全体の重さ：300 + 100 = 400g","こさ：36 ÷ 400 × 100 = 9%"}, YoumuComment="水をたすときは「塩の重さはそのまま、全体の重さだけ増える」のがポイントです！" },
                        new MathQuestionData { Id="ch3_12", StageId="ch3_s2", Category="割合と値段", Color=PanelColor.Multi, Difficulty=3, Prompt="仕入れ値が500円の品物に、4割（40%）の利益を見こんで定価をつけました。\nその後、定価の1割（10%）引きで売ったとき、売った値段は何円ですか。", Choices=new[]{"600円","615円","630円","650円"}, AnswerIndex=2, Hint="4割−1割＝3割ではありません！まず定価（500×1.4）を出してから、その0.9倍を計算しましょう！", ExplanationSteps=new[]{"定価：500 × 1.4 = 700円","1割引きの売り値：700 × 0.9 = 630円"}, YoumuComment="「何をもと（1）にした割合か」が変わるので、順番に掛けるのが正解です！" }
                    }
                },

                // ============================================================
                // 第4章：ひらめきの平面図形クラス
                // ============================================================
                new StageData
                {
                    Id = "ch4_s1",
                    ChapterNumber = 4,
                    ChapterTitle = "第4章：ひらめきの平面図形クラス",
                    Title = "4-1 角度のきまりと おうぎ形・葉っぱ形",
                    Subtitle = "補助線のひらめきと 円・おうぎ形の面積ワザをマスター！",
                    LevelLabel = "レベル ★★☆",
                    EnemyName = "折り紙コンパス妖精・オリツル",
                    EnemyTitle = "図形から生まれた魔法の折り鶴",
                    EnemyArt = "Art/enemy_origami_bird",
                    EnemyMaxHp = 760,
                    EnemyAttack = 165,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 4時間目の黒板には、光る三角形やコンパスでえがいた美しい円の魔法陣が浮かび上がった！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="normal", Text="待ってました、図形の授業！線を1本ピッと引くだけで答えが見えるから、図形パズルって大好きなのよね！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="いい意気ごみですね、霊夢さん！黒板から出てきた「折り紙コンパス妖精・オリツル」も勝負したそうに飛んでいますよ！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="normal", Text="おうぎ形とか葉っぱみたいな形の面積は 3.14 の計算もあるからな。おれの計算ワザと霊夢のひらめきを合わせるぜ！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：平行線の「くの字」補助線 ＆ 外角の合計は360度！",
                            BoardTitle = "角度を一瞬で求める2大ルール",
                            BoardPoints = new[]
                            {
                                "平行線のあいだで折れ曲がる角は、角の頂点に「平行な補助線」を引いてZの角を集める！",
                                "何角形でも「外角（外側の曲がる角）の合計」はいつでも 360度！",
                                "正N角形の1つの内角は「180度 − (360度 ÷ N)」で出すと超スピード！"
                            },
                            YoumuText = "正八角形や正十角形の内角を求めるときも、外角（360÷N）を先に求めて180度から引くのが一番ミスしないワザですよ！",
                            YoumuExp = "normal",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "外角の合計がいつでも360度ってすごく便利ね！大きな掛け算をしなくてすむわ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：おうぎ形と 正方形の中の「葉っぱ形」面積！",
                            BoardTitle = "3.14の図形を速く解くコツ",
                            BoardPoints = new[]
                            {
                                "おうぎ形の面積 ＝ 半径 × 半径 × 3.14 × (中心角/360) ※先に約分！",
                                "おうぎ形のまわりの長さ ＝ 曲線の長さ ＋「まっすぐな半径2本」を忘れない！",
                                "正方形の中の葉っぱ形 ＝ 四分円2つ − 正方形 ＝「1辺 × 1辺 × 0.57」！"
                            },
                            YoumuText = "おうぎ形は3.14を掛ける前に、半径と角度の分数をしっかり約分しましょう！それではオリツルと勝負です！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "葉っぱ形の「× 0.57」ワザ、めっちゃカッコいいぜ！よし、使ってみようぜ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="ふふん、やっぱり図形はひらめくと一瞬ね！オリツルとの勝負、楽しかったわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="さすが霊夢さんです！では次は第4章のボス「プリズムガーディアン」と、遅達学園でとっても大事な「面積の比」にチャレンジしますよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch4_01", StageId="ch4_s1", Category="平行線と角度", Color=PanelColor.Red, Difficulty=1, Prompt="平行な2本の直線のあいだで、折れ線が上の直線と38度、下の直線と47度の角を作っています。\nまん中の折れ曲がった部分の角度は何度ですか。", Choices=new[]{"75度","80度","85度","95度"}, AnswerIndex=2, Hint="折れ曲がった頂点を通る平行な補助線を引くと、上が38度、下が47度になります！", ExplanationSteps=new[]{"まん中に平行な補助線を引きます。","Zの角（さっ角）より 38 + 47 = 85度"}, YoumuComment="くの字を見たら「まん中に平行な補助線」！これだけでスッキリ解けますね！" },
                        new MathQuestionData { Id="ch4_02", StageId="ch4_s1", Category="正多角形の角", Color=PanelColor.Red, Difficulty=2, Prompt="正八角形の「1つの内角」の大きさは何度ですか。", Choices=new[]{"120度","128度","135度","144度"}, AnswerIndex=2, Hint="まず「1つの外角 ＝ 360度 ÷ 8」を求めて、180度から引きましょう！", ExplanationSteps=new[]{"1つの外角：360 ÷ 8 = 45度","1つの内角：180 − 45 = 135度"}, YoumuComment="外角の和360度を使うと、10秒で正確に求められますよ！" },
                        new MathQuestionData { Id="ch4_03", StageId="ch4_s1", Category="三角形の角度", Color=PanelColor.Red, Difficulty=1, Prompt="AB＝ACの二等辺三角形ABCで、頂点の角Aが52度のとき、底角Bの大きさは何度ですか。", Choices=new[]{"58度","64度","68度","76度"}, AnswerIndex=1, Hint="二等辺三角形の2つの底角は同じ大きさです。180度から52度を引いて2で割りましょう！", ExplanationSteps=new[]{"残りの2つの角の和：180 − 52 = 128度","角B：128 ÷ 2 = 64度"}, YoumuComment="二等辺三角形を見つけたら「2つの角が同じ」をすぐ使いましょう！" },
                        new MathQuestionData { Id="ch4_04", StageId="ch4_s1", Category="おうぎ形の面積", Color=PanelColor.Multi, Difficulty=2, Prompt="半径6cm、中心角120度のおうぎ形の面積は何cm²ですか。（円周率は3.14）", Choices=new[]{"37.68cm²","39.25cm²","56.52cm²","75.36cm²"}, AnswerIndex=0, Hint="120/360 ＝ 1/3 です！先に 6 × 6 × 1/3 を約分してから 3.14 を掛けましょう！", ExplanationSteps=new[]{"6 × 6 × 1/3 = 12","12 × 3.14 = 37.68cm²"}, YoumuComment="先に約分して「12 × 3.14」にするから、速くてミスもしないんですね！" },
                        new MathQuestionData { Id="ch4_05", StageId="ch4_s1", Category="葉っぱ形の面積", Color=PanelColor.Red, Difficulty=2, Prompt="1辺が10cmの正方形の中に、向かい合う頂点を中心とする半径10cmの四分円を2つかいて重なった「葉っぱ形」の面積は何cm²ですか。（円周率は3.14）", Choices=new[]{"43cm²","52cm²","57cm²","78.5cm²"}, AnswerIndex=2, Hint="「半径10cmの四分円2つ（半円）」から「正方形の面積」を引きます！（×0.57ワザでもOK！）", ExplanationSteps=new[]{"四分円2つ：10 × 10 × 3.14 ÷ 2 = 157cm²","正方形を引く：157 − 100 = 57cm²"}, YoumuComment="正方形の中の葉っぱ形は「1辺×1辺×0.57」でも確かめられますよ！" },
                        new MathQuestionData { Id="ch4_06", StageId="ch4_s1", Category="おうぎ形のまわり", Color=PanelColor.Multi, Difficulty=2, Prompt="半径10cm、中心角90度のおうぎ形の「まわりの長さ」は何cmですか。（円周率は3.14）", Choices=new[]{"15.7cm","25.7cm","35.7cm","41.4cm"}, AnswerIndex=2, Hint="まがった線の長さ（直径20×3.14÷4）に、「まっすぐな半径2本ぶん」を足し忘れないでね！", ExplanationSteps=new[]{"曲線の部分：20 × 3.14 ÷ 4 = 15.7cm","半径2本を足す：15.7 + 10 × 2 = 35.7cm"}, YoumuComment="「まわりの長さ」で半径2本を足し忘れないのは上級者の証です！" }
                    }
                },
                new StageData
                {
                    Id = "ch4_s2",
                    ChapterNumber = 4,
                    ChapterTitle = "第4章：ひらめきの平面図形クラス",
                    Title = "4-2 三角形の面積比と 砂時計型のなぞ【BOSS】",
                    Subtitle = "底辺の比・砂時計型・ピラミッド型で 面積をスマートに求めよう！",
                    LevelLabel = "レベル ★★★",
                    EnemyName = "プリズムガーディアン",
                    EnemyTitle = "第4章のボス",
                    EnemyArt = "Art/enemy_boss_prism",
                    EnemyMaxHp = 960,
                    EnemyAttack = 195,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="きらめく光を放って、第4章のボス「プリズムガーディアン」があらわれました！ここのテーマは「図形と面積の比」です！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="normal", RightChar="marisa", RightExp="troubled", Text="あれっ、縦や横の長さがぜんぶ書いてないのに、面積を求めろっていう問題があるぞ！？どうやって解くんだ？" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="troubled", Text="ふふっ、全体の面積と「辺の長さの比」さえわかれば、分けていくだけで面積が出せるのよ！ねっ、妖夢先生？" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="大正解です！とくに「砂時計型」と「ピラミッド型」の面積比のルールは超強力なので、黒板でしっかり覚えましょう！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：高さが同じ三角形は「底辺の比 ＝ 面積の比」！",
                            BoardTitle = "三角形を切りわける面積比ワザ",
                            BoardPoints = new[]
                            {
                                "頂点が同じで、底辺が1本の直線に並んでいる2つの三角形は「高さが同じ」！",
                                "高さが同じなら、底辺の長さの比が 2：3 のとき、面積の比もそのまま 2：3！",
                                "全体の面積 × (自分の比 / 比の合計) で順番に切りわけよう！"
                            },
                            YoumuText = "2段階で線が引いてあっても、「まず半分に分けて、次に1：2に分ける」のように大きい三角形から順番に切りわければカンタンです！",
                            YoumuExp = "normal",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "おおー！ケーキを順番に切りわけるみたいに考えればいいのか！それなら迷わないぜ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：砂時計型・ピラミッド型は「辺×辺」の面積比！",
                            BoardTitle = "同じ形で大きさがちがう図形のルール",
                            BoardPoints = new[]
                            {
                                "平行線にはさまれた「砂時計型」や「ピラミッド型」は、同じ形で大きさがちがう三角形！",
                                "辺の長さの比が a：b なら、底辺も高さも何倍かになるので 面積の比は「(a×a)：(b×b)」！",
                                "例：辺の比が 2：3 なら、面積の比は 2×2 ： 3×3 ＝ 4：9 になる！（2：3にしない！）"
                            },
                            YoumuText = "「高さが同じならそのまま a：b」「同じ形の拡大・縮小なら (a×a)：(b×b)」！この使いわけで第4章ボスをクリアしましょう！",
                            YoumuExp = "serious",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "辺を2回掛けた比になるのね！プリズムガーディアン、わたしたちがたおしてあげるわ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったー！砂時計型もピラミッド型もバシッと見ぬいて、プリズムガーディアンに勝ったわ！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="「辺の比が2：3なら面積は4：9」、これを知ってるだけで解くスピードが段ちがいだな！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="素晴らしいコンビネーションでした！次は遅達学園で大人気のテーマ、第5章「立体図形チャレンジ」に進みますよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch4_07", StageId="ch4_s2", Category="底辺の比と面積", Color=PanelColor.Red, Difficulty=1, Prompt="面積が60cm²の三角形ABCがあります。\n辺BCを 3：2 に分ける点をDとするとき、三角形ABDの面積は何cm²ですか。", Choices=new[]{"24cm²","30cm²","36cm²","40cm²"}, AnswerIndex=2, Hint="高さが同じなので、面積も 3：2 に分かれます。全体を 3＋2＝5 等分したうちの3つぶんです！", ExplanationSteps=new[]{"面積の比も 3：2 になります。","60 × 3/(3 + 2) = 60 × 3/5 = 36cm²"}, YoumuComment="頂点が共通で高さが同じなら、底辺の比でそのまま分けられますね！" },
                        new MathQuestionData { Id="ch4_08", StageId="ch4_s2", Category="2段階の面積比", Color=PanelColor.Red, Difficulty=2, Prompt="面積が72cm²の三角形ABCで、辺BCのまん中の点をMとし、さらに線AMを 1：2（AP：PM＝1：2）に分ける点をPとします。\n三角形PBMの面積は何cm²ですか。", Choices=new[]{"12cm²","18cm²","24cm²","30cm²"}, AnswerIndex=2, Hint="まず三角形ABMの面積（全体の半分）を出してから、それを 1：2 に分けましょう！", ExplanationSteps=new[]{"三角形ABM：72 ÷ 2 = 36cm²","AP：PM ＝ 1：2 より 三角形PBM ＝ 36 × 2/3 = 24cm²"}, YoumuComment="大きい三角形から順番にケーキを切りわけるように求めるとカンタンです！" },
                        new MathQuestionData { Id="ch4_09", StageId="ch4_s2", Category="砂時計型の面積比", Color=PanelColor.Multi, Difficulty=3, Prompt="上底4cm、下底6cmの台形ABCDの対角線ACとBDが交わる点をOとします。\n上の三角形OABの面積が12cm²のとき、下の三角形OCDの面積は何cm²ですか。", Choices=new[]{"18cm²","24cm²","27cm²","36cm²"}, AnswerIndex=2, Hint="砂時計型です！辺の比は 4：6 ＝ 2：3 なので、面積の比は「2×2 ： 3×3」になります！", ExplanationSteps=new[]{"辺の比 4：6 ＝ 2：3","面積の比は (2×2)：(3×3) ＝ 4：9","12 × 9/4 = 27cm²"}, YoumuComment="18cm²ではなく27cm²！「辺×辺」のルールをしっかり使えましたね！" },
                        new MathQuestionData { Id="ch4_10", StageId="ch4_s2", Category="台形と4つの三角形", Color=PanelColor.Multi, Difficulty=3, Prompt="上底と下底の長さの比が 1：2 の台形を、2本の対角線で4つの三角形に分けました。\n一番上の三角形の面積が5cm²のとき、台形全体の面積は何cm²ですか。", Choices=new[]{"35cm²","45cm²","50cm²","55cm²"}, AnswerIndex=1, Hint="上と下の面積比は 1×1：2×2 ＝ 1：4。左右の三角形は底辺比からどちらも「2」になります！", ExplanationSteps=new[]{"4つの三角形の面積比は 上1：左2：右2：下4（合計9）","台形全体：5 × 9 = 45cm²"}, YoumuComment="台形の4分割「a×a ： a×b ： a×b ： b×b」を知っていると無敵ですよ！" },
                        new MathQuestionData { Id="ch4_11", StageId="ch4_s2", Category="ピラミッド型の面積", Color=PanelColor.Red, Difficulty=2, Prompt="面積が40cm²の三角形ABCで、辺ABのまん中の点をD、辺ACのまん中の点をEとしてDEを結びました。\n下の台形DBCEの面積は何cm²ですか。", Choices=new[]{"20cm²","25cm²","30cm²","32cm²"}, AnswerIndex=2, Hint="上の小さい三角形ADEと全体ABCの辺の比は 1：2 なので、面積の比は 1：4 です！", ExplanationSteps=new[]{"三角形ADE ： 全体ABC ＝ (1×1)：(2×2) ＝ 1：4","下の台形は 4 − 1 ＝ 3 にあたるので 40 × 3/4 = 30cm²"}, YoumuComment="全体から上の小さい三角形を引いた「4 − 1 ＝ 3」に注目するのがコツです！" },
                        new MathQuestionData { Id="ch4_12", StageId="ch4_s2", Category="図形の重なり", Color=PanelColor.Blue, Difficulty=1, Prompt="面積50cm²のカードAと、面積38cm²のカードBを一部重ねて机に置いたところ、重なった部分の面積は15cm²でした。\n2枚のカードが机をおおっている全体の面積は何cm²ですか。", Choices=new[]{"73cm²","78cm²","88cm²","103cm²"}, AnswerIndex=0, Hint="AとBを足すと、重なった15cm²を2回数えてしまうので、1回ぶん引きましょう！", ExplanationSteps=new[]{"50 + 38 − 15 = 73cm²"}, YoumuComment="倍数の個数と同じく「足して、重なりを1回引く」でスッキリ解けますね！" }
                    }
                },

                // ============================================================
                // 第5章：魔法工作！立体図形チャレンジ
                // ============================================================
                new StageData
                {
                    Id = "ch5_s1",
                    ChapterNumber = 5,
                    ChapterTitle = "第5章：魔法工作！立体図形チャレンジ",
                    Title = "5-1 柱とすいの体積・水そうの深さ",
                    Subtitle = "円すいの体積や 水そうに石をしずめる問題をマスターしよう！",
                    LevelLabel = "レベル ★★☆",
                    EnemyName = "積み木ゴーレム・キューブん",
                    EnemyTitle = "空中にうかぶ立体ブロックの妖精",
                    EnemyArt = "Art/enemy_cube_golem",
                    EnemyMaxHp = 820,
                    EnemyAttack = 175,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 5時間目の教室では、光る立方体や円すいのブロックが魔法陣からプカプカと宙にうかびあがった！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="happy", Text="うわあっ、積み木が合体してゴーレムになったぞ！第5章は3Dの立体図形バトルだな！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="はい！遅達学園の算数といえば、立体図形がとってもよく出る大事な単元なんです！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="normal", RightChar="marisa", RightExp="happy", Text="立体って計算が大変そうに見えるけど、これも工夫のワザがあるんでしょう？教えて、妖夢先生！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：柱の形と すいの形の体積（÷3 を先に約分！）",
                            BoardTitle = "体積の基本と 計算をラクにするコツ",
                            BoardPoints = new[]
                            {
                                "角柱・円柱の体積 ＝ 底面積 × 高さ",
                                "先がとがった角すい・円すいの体積 ＝ 底面積 × 高さ ÷ 3（3分の1になる！）",
                                "円すいは「半径 × 半径 × 高さ ÷ 3」を先に計算してから、最後に × 3.14！"
                            },
                            YoumuText = "3.14を最初に掛けてから3で割ろうとすると大変です。先に整数どうしで3を約分してしまいましょう！",
                            YoumuExp = "normal",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "第1章で習った「3.14は最後に1回だけ！」が、立体図形でも大かつやくするんだな！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：水そうに石をしずめると 水面は何cm上がる？",
                            BoardTitle = "水そうと石の体積ルール",
                            BoardPoints = new[]
                            {
                                "完全にしずめた石の体積 ＝「水そうの底面積 × ふえた水の深さ」！",
                                "ふえた深さ ＝ 石の体積 ÷ 水そうの底面積",
                                "穴があいた立体は「底面の穴あき面積 × 高さ」で一気に求まる！"
                            },
                            YoumuText = "しずめた石が水を押しのけるので、ふえた水の段の体積と石の体積がぴったり同じになります。さあキューブんとバトルです！",
                            YoumuExp = "serious",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "お風呂に入るとお湯が上がるのと同じね！イメージできたわ、いくわよ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぜ！先に3で約分してから 3.14 を掛けたら、円すいの体積もあっという間だったな！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="おみごとです！では次は第5章のボス戦…遅達学園で一番差がつく「くっつけた立体の表面積」と「回転体」を伝授しますよ！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch5_01", StageId="ch5_s1", Category="円すいの体積", Color=PanelColor.Red, Difficulty=1, Prompt="底面の半径が3cm、高さが10cmの円すいの体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"84.78cm³","94.2cm³","141.3cm³","282.6cm³"}, AnswerIndex=1, Hint="3 × 3 × 10 ÷ 3 を先に計算してから 3.14 を掛けましょう！", ExplanationSteps=new[]{"3 × 3 × 10 ÷ 3 = 30","30 × 3.14 = 94.2cm³"}, YoumuComment="3で約分してから3.14を掛ければ、暗算レベルで解けちゃいますね！" },
                        new MathQuestionData { Id="ch5_02", StageId="ch5_s1", Category="四角すいの体積", Color=PanelColor.Red, Difficulty=1, Prompt="底面が1辺6cmの正方形で、高さが8cmの四角すいの体積は何cm³ですか。", Choices=new[]{"72cm³","96cm³","144cm³","288cm³"}, AnswerIndex=1, Hint="四角すいも先がとがっているので「底面積 × 高さ ÷ 3」です！", ExplanationSteps=new[]{"底面積：6 × 6 = 36cm²","体積：36 × 8 ÷ 3 = 12 × 8 = 96cm³"}, YoumuComment="36 ÷ 3 = 12 を先に計算すると九九だけで答えが出ますよ！" },
                        new MathQuestionData { Id="ch5_03", StageId="ch5_s1", Category="水そうと石", Color=PanelColor.Blue, Difficulty=2, Prompt="たて20cm、よこ25cmの長方形の底面をもつ水そうに水が入っています。\nここに体積1500cm³の石を完全にしずめると、水面は何cm上がりますか。", Choices=new[]{"2cm","2.5cm","3cm","4cm"}, AnswerIndex=2, Hint="水そうの底面積（20 × 25）を求めて、石の体積をその底面積で割りましょう！", ExplanationSteps=new[]{"水そうの底面積：20 × 25 = 500cm²","上がる深さ：1500 ÷ 500 = 3cm"}, YoumuComment="「石の体積 ÷ 水そうの底面積 ＝ 上がる深さ」は超定番ワザです！" },
                        new MathQuestionData { Id="ch5_04", StageId="ch5_s1", Category="水面の変化", Color=PanelColor.Blue, Difficulty=2, Prompt="底面積が300cm²の水そうに金属のおもりを完全にしずめたところ、水の深さが12cmから16cmになりました。\nこのおもりの体積は何cm³ですか。", Choices=new[]{"900cm³","1200cm³","1500cm³","1800cm³"}, AnswerIndex=1, Hint="水の深さが何cm増えたかに注目しましょう！", ExplanationSteps=new[]{"増えた水の深さ：16 − 12 = 4cm","おもりの体積：300 × 4 = 1200cm³"}, YoumuComment="元の12cmではなく「増えた4cmぶん」だけを掛けるのがポイントです！" },
                        new MathQuestionData { Id="ch5_05", StageId="ch5_s1", Category="穴あき円柱の体積", Color=PanelColor.Multi, Difficulty=2, Prompt="底面が「半径5cmの円から同じ中心の半径3cmの円をくりぬいた形」で、高さが10cmのバウムクーヘン型の立体の体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"376.8cm³","439.6cm³","502.4cm³","565.2cm³"}, AnswerIndex=2, Hint="3.14は最後に！(5×5 − 3×3) × 10 を先に計算してから 3.14 を掛けましょう！", ExplanationSteps=new[]{"5×5 − 3×3 = 25 − 9 = 16","16 × 10 × 3.14 = 160 × 3.14 = 502.4cm³"}, YoumuComment="3.14でまとめて引き算すると、計算量が半分以下になりますよ！" },
                        new MathQuestionData { Id="ch5_06", StageId="ch5_s1", Category="L字型角柱の体積", Color=PanelColor.Red, Difficulty=2, Prompt="たて6cm・よこ8cmの長方形の1つの角から、たて3cm・よこ4cmの長方形を切り取ったL字型を底面とする、高さ5cmの角柱の体積は何cm³ですか。", Choices=new[]{"150cm³","180cm³","200cm³","240cm³"}, AnswerIndex=1, Hint="どんな形の角柱でも「底面積 × 高さ」で体積が求まります！", ExplanationSteps=new[]{"L字型の底面積：6×8 − 3×4 = 48 − 12 = 36cm²","体積：36 × 5 = 180cm³"}, YoumuComment="どんな底面の柱でも「底面積 × 高さ」が使えるのを覚えておきましょう！" }
                    }
                },
                new StageData
                {
                    Id = "ch5_s2",
                    ChapterNumber = 5,
                    ChapterTitle = "第5章：魔法工作！立体図形チャレンジ",
                    Title = "5-2 段々立体の表面積と 回転体【BOSS】",
                    Subtitle = "外から見た3方向ワザ・円すいの側面積・くるっと回す立体！",
                    LevelLabel = "レベル ★★★",
                    EnemyName = "星めぐりの立体魔導機・スピン",
                    EnemyTitle = "第5章のボス",
                    EnemyArt = "Art/enemy_boss_galaxy_cone",
                    EnemyMaxHp = 1020,
                    EnemyAttack = 200,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="ぐるぐると光の輪を回しながら、第5章のボス「星めぐりの立体魔導機・スピン」があらわれました！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="troubled", RightChar="marisa", RightExp="serious", Text="段々になった立体とか、2段ケーキ型の表面積って、面がいっぱいあって数え忘れちゃいそうなのよね…。" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="ふふっ、実は1枚ずつバラバラに足さなくていい「外から見る秘密ワザ」があるんです！黒板に注目してください！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ポイント①：段々立体の表面積 ＆ 円すいの側面積ワザ！",
                            BoardTitle = "表面積をミスなく一気に求める魔法",
                            BoardPoints = new[]
                            {
                                "角を切り取ったり段々になった立体（くぼみなし）の表面積 ＝ (上から＋前から＋横から)×2！",
                                "2段ケーキ型の円柱も「上から見た面積の合計」は一番大きい下の円1つぶんと同じ！",
                                "円すいの側面積（まわりの面積）＝ ななめの長さ(母線) × 底面の半径 × 3.14！"
                            },
                            YoumuText = "円すいの側面積「ななめ × 半径 × 3.14」と、段々立体の「3方向から見た面積 × 2」は最強の時短ワザですよ！",
                            YoumuExp = "happy",
                            StudentChar = "reimu",
                            StudentExp = "surprised",
                            StudentText = "えっ、上から見たらドーナツ部分と上の円がぴったり合体して下の円と同じになるのね！天才的だわ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ポイント②：直線のまわりで 1回転させてできる立体（回転体）",
                            BoardTitle = "くるっと1回転すると何の形になる？",
                            BoardPoints = new[]
                            {
                                "回転の線（じく）にくっついた「長方形」を1回転 →「円柱」ができる！（よこの辺が半径！）",
                                "回転の線（じく）にくっついた「直角三角形」を1回転 →「円すい」ができる！",
                                "回転の線からはなれて回ると、まん中に円柱の穴があいた立体になる！"
                            },
                            YoumuText = "回転の線の反対側にも同じ形をうつして、丸い輪っかをかきこむと立体がはっきり見えますよ！さあ第5章ボス戦です！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "長方形なら円柱、直角三角形なら円すいだな！よし、立体魔導機スピンを止めてやるぜ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="すごいわ！あんなに複雑に見えた2段ケーキや段々の表面積が、外から見るだけでスッキリ解けちゃった！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="これで第1章から第5章まで、ぜんぶの単元をクリアしたぞ！残るはいよいよ最後の章だけだぜ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="二人とも本当にりっぱになりました！さあ、夕焼けの魔法教室で、最終章「遅達学園 卒業マスター試練」へチャレンジしましょう！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch5_07", StageId="ch5_s2", Category="円すいの表面積", Color=PanelColor.Multi, Difficulty=2, Prompt="底面の半径が4cm、ななめの線（母線）の長さが9cmの円すいの「表面積（側面積＋底面積）」は何cm²ですか。（円周率は3.14）", Choices=new[]{"113.04cm²","150.72cm²","163.28cm²","175.84cm²"}, AnswerIndex=2, Hint="側面積は「9 × 4 × 3.14」、底面積は「4 × 4 × 3.14」です！3.14でまとめて足しましょう！", ExplanationSteps=new[]{"側面積：9 × 4 × 3.14 = 36 × 3.14","底面積：4 × 4 × 3.14 = 16 × 3.14","合計：(36 + 16) × 3.14 = 52 × 3.14 = 163.28cm²"}, YoumuComment="「ななめ×半径＋半径×半径」に3.14を1回掛けるだけで一発ですね！" },
                        new MathQuestionData { Id="ch5_08", StageId="ch5_s2", Category="切り取った表面積", Color=PanelColor.Red, Difficulty=2, Prompt="たて5cm、よこ6cm、高さ4cmの直方体の1つの角（かど）から、1辺2cmの立方体を切り取ってできた立体の表面積は何cm²ですか。", Choices=new[]{"136cm²","140cm²","148cm²","156cm²"}, AnswerIndex=2, Hint="角から切り取っても、上・前・横から見える面積は「もとの直方体の表面積」とまったく同じになります！", ExplanationSteps=new[]{"上・前・横から見える面積は切り取る前と変わりません。","(5×6 + 6×4 + 4×5) × 2 = (30 + 24 + 20) × 2 = 148cm²"}, YoumuComment="奥にへこんだ面を手前に押し出すと、もとの直方体とぴったり同じ表面積になるんです！" },
                        new MathQuestionData { Id="ch5_09", StageId="ch5_s2", Category="2段円柱の表面積", Color=PanelColor.Multi, Difficulty=3, Prompt="半径5cm・高さ3cmの円柱の真上に、半径2cm・高さ5cmの円柱をのせた「2段ケーキ型」の立体の表面積は何cm²ですか。（円周率は3.14）", Choices=new[]{"288.88cm²","314cm²","326.56cm²","339.12cm²"}, AnswerIndex=1, Hint="上から見た面積の合計は半径5cmの円と同じなので、上下合わせて「25×2×3.14」！これに2つの側面積を足しましょう！", ExplanationSteps=new[]{"上下の面：5×5×2 × 3.14 = 50 × 3.14","下の側面：10×3×3.14 = 30×3.14 ／ 上の側面：4×5×3.14 = 20×3.14","合計：(50 + 30 + 20) × 3.14 = 100 × 3.14 = 314cm²"}, YoumuComment="なんとカッコの中がぴったり100になって 314cm²！気持ちいい計算の工夫ですね！" },
                        new MathQuestionData { Id="ch5_10", StageId="ch5_s2", Category="長方形の回転体", Color=PanelColor.Red, Difficulty=2, Prompt="たて5cm、よこ4cmの長方形を、たての辺（5cmの辺）を回転の線（じく）として1回転させてできる立体の体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"200.96cm³","251.2cm³","314cm³","401.92cm³"}, AnswerIndex=1, Hint="よこの4cmが「半径」、たての5cmが「高さ」の円柱になります！", ExplanationSteps=new[]{"半径4cm、高さ5cmの円柱になります。","4 × 4 × 5 × 3.14 = 80 × 3.14 = 251.2cm³"}, YoumuComment="どの辺を中心に回すかで「半径」が決まるので、図をかいて確認すると安心です！" },
                        new MathQuestionData { Id="ch5_11", StageId="ch5_s2", Category="三角形の回転体", Color=PanelColor.Red, Difficulty=2, Prompt="直角をはさむ2辺が「たて8cm、よこ6cm」の直角三角形を、たての辺（8cmの辺）を回転の線（じく）として1回転させてできる立体の体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"301.44cm³","314cm³","452.16cm³","904.32cm³"}, AnswerIndex=0, Hint="半径6cm、高さ8cmの「円すい」になります！（÷3 を忘れずに！）", ExplanationSteps=new[]{"半径6cm、高さ8cmの円すいになります。","6 × 6 × 8 ÷ 3 = 96","96 × 3.14 = 301.44cm³"}, YoumuComment="直角三角形を回すと円すいになる！÷3もしっかり覚えていましたね！" },
                        new MathQuestionData { Id="ch5_12", StageId="ch5_s2", Category="積み木の表面積", Color=PanelColor.Blue, Difficulty=2, Prompt="1辺1cmの立方体を、1段目に4個（たて2個×よこ2個）並べ、その上の2段目のかどに1個のせた立体（合計5個）の表面積は何cm²ですか。", Choices=new[]{"18cm²","20cm²","22cm²","24cm²"}, AnswerIndex=1, Hint="上から見ると4マス、前から見ると3マス、横から見ても3マス見えます！（3方向の合計 × 2）", ExplanationSteps=new[]{"上から：4cm²、前から：3cm²、横から：3cm²","(4 + 3 + 3) × 2 = 20cm²"}, YoumuComment="3方向から見えるマスの数を足して2倍するだけ！数えもれゼロの必殺ワザです！" }
                    }
                },

                // ============================================================
                // 第6章（最終章）：遅達学園 卒業マスター試練！
                // ============================================================
                new StageData
                {
                    Id = "ch6_s1",
                    ChapterNumber = 6,
                    ChapterTitle = "最終章：遅達学園 卒業マスター試練！",
                    Title = "6-1 遅達学園 総合ちから試し！",
                    Subtitle = "これまで学んだ5つの章のワザをフル活用する実戦ステージ！",
                    LevelLabel = "レベル ★★★",
                    EnemyName = "知恵のフクロウ博士・オウル",
                    EnemyTitle = "魔法図書室の守り手",
                    EnemyArt = "Art/enemy_grimoire_owl",
                    EnemyMaxHp = 950,
                    EnemyAttack = 185,
                    EnemyInterval = 2,
                    IsBoss = false,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 放課後のチャイムがひびき、窓から差しこむ夕焼けと桜の花びらが魔法教室を黄金色に染めあげた。" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="霊夢さん、魔理沙さん、ついに最終章までやってきましたね！ここからは全単元がミックスで出る「卒業マスター試練」です！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="serious", RightChar="marisa", RightExp="happy", Text="計算、数の決まり、速さと比、平面図形、立体図形…全部まとめてかかってこいだぜ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="黒板からとんがりぼうしの「知恵のフクロウ博士・オウル」が出てきたわ！まずは総合ちから試しをクリアしましょう！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "最終確認①：計算・数の秘密・速さと比の 黄金チェック！",
                            BoardTitle = "迷ったらここを思い出そう！",
                            BoardPoints = new[]
                            {
                                "計算：同じ数や 3.14 はまとめる！分数・割り算は先に約分！",
                                "数の秘密：「あと何個たりないか」と「間の数＝(番目−1)」を確認！",
                                "速さ・比：出会いは和、追いかけは差！食塩水は塩の重さを書き出す！"
                            },
                            YoumuText = "どの単元の問題が出ても、「まず何の決まりを使う問題かな？」と一呼吸おいて見わけるのがコツですよ！",
                            YoumuExp = "normal",
                            StudentChar = "marisa",
                            StudentExp = "happy",
                            StudentText = "よしっ、問題を見たらどの引き出しのワザを使うかパッと選べばいいんだな！"
                        },
                        new LectureSlideData
                        {
                            Heading = "最終確認②：平面図形・立体図形の スピード攻略チェック！",
                            BoardTitle = "図形問題のひらめきチェック",
                            BoardPoints = new[]
                            {
                                "高さが同じ三角形は「底辺の比」、砂時計・ピラミッド型は「(辺×辺)の比」！",
                                "円すいの体積は「÷3」、側面積は「ななめ × 半径 × 3.14」！",
                                "くりぬいた立体や残った立体は「全体の何分のいくつが残るか」でまとめよう！"
                            },
                            YoumuText = "二人なら知恵のフクロウ博士にもきっと認められます！力を合わせていってらっしゃい！",
                            YoumuExp = "happy",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "まかせて妖夢先生！これまでの授業の成果をぜんぶぶつけるわよ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぜ！フクロウ博士のオウルがぼうしをとっておじぎしてくれたぞ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="serious", Text="あっ、見て！黒板の魔法陣がこれまでで一番大きく輝いて…天井まで光が広がっていくわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="ついに黒板のひみつのとびらが開きました…！遅達学園のすべてを見守る「守護竜アルカディア」との最後の授業がはじまります！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch6_01", StageId="ch6_s1", Category="計算の工夫と□", Color=PanelColor.Yellow, Difficulty=2, Prompt="次の式の □ にあてはまる数を求めましょう。\n3.14 × 38 + 3.14 × 12 = □ × 1.57", Choices=new[]{"50","75","100","150"}, AnswerIndex=2, Hint="左側は 3.14 × 50 です。3.14 は 1.57 のちょうど2倍ですよ！", ExplanationSteps=new[]{"左側：3.14 × (38 + 12) = 3.14 × 50 = 157","157 ÷ 1.57 = 100"}, YoumuComment="3.14 ＝ 1.57 × 2 に気づくと、筆算なしで □＝50×2＝100 とわかりますね！" },
                        new MathQuestionData { Id="ch6_02", StageId="ch6_s1", Category="あまりと公倍数", Color=PanelColor.Blue, Difficulty=2, Prompt="6で割ると4あまり、8で割ると6あまる整数のうち、100に一番近い数はいくつですか。", Choices=new[]{"92","94","98","102"}, AnswerIndex=1, Hint="どちらも「あと2足すと割り切れる」数です！6と8の最小公倍数（24）の倍数から 2 を引きましょう！", ExplanationSteps=new[]{"2を足すと 24 の倍数になります。","24 × 4 − 2 = 96 − 2 = 94（次は118なので94が一番近い）"}, YoumuComment="「最小公倍数の倍数 − たりない数」で100の近くを探せばバッチリです！" },
                        new MathQuestionData { Id="ch6_03", StageId="ch6_s1", Category="速さと比", Color=PanelColor.Yellow, Difficulty=2, Prompt="兄と弟が1800mはなれた場所から同時に向かい合って歩くと、12分で出会いました。\n兄と弟の歩く速さの比が 3：2 のとき、兄の分速は何mですか。", Choices=new[]{"分速60m","分速75m","分速90m","分速100m"}, AnswerIndex=2, Hint="まず 1800 ÷ 12 で「2人の速さの和」を出して、それを 3：2 に分けましょう！", ExplanationSteps=new[]{"2人の速さの和：1800 ÷ 12 = 150m/分","兄の速さ：150 × 3/(3 + 2) = 分速90m"}, YoumuComment="速さの問題と比の問題が合体しても、1つずつ順番に解けばカンタンですね！" },
                        new MathQuestionData { Id="ch6_04", StageId="ch6_s1", Category="食塩水の応用", Color=PanelColor.Multi, Difficulty=3, Prompt="こさ8%の食塩水200gに、こさ20%の食塩水を何gまぜると、こさ12%の食塩水になりますか。", Choices=new[]{"100g","120g","150g","200g"}, AnswerIndex=0, Hint="12%を目標にすると、8%の食塩水200gは塩が「4%ぶん（8g）」足りません。20%の食塩水は100gにつき「8%ぶん（8g）」余っています！", ExplanationSteps=new[]{"8%の200gは12%より塩が 200×0.04 = 8g たりない","20%の食塩水1gあたり 0.20 − 0.12 = 0.08g の塩をおぎなえる","8 ÷ 0.08 = 100g（確かめ：36g ÷ 300g = 12%）"}, YoumuComment="目標のこさとの「たりない塩・あまる塩」がつり合う量を考える名人の解き方です！" },
                        new MathQuestionData { Id="ch6_05", StageId="ch6_s1", Category="平行四辺形と比", Color=PanelColor.Red, Difficulty=3, Prompt="面積が60cm²の平行四辺形ABCDで、上の辺ADのまん中の点をMとし、直線MBと対角線ACが交わる点をPとします。\n三角形AMPの面積は何cm²ですか。", Choices=new[]{"4cm²","5cm²","6cm²","7.5cm²"}, AnswerIndex=1, Hint="砂時計型より AM：BC ＝ 1：2 なので AP：PC ＝ 1：2 です！三角形ACMの面積（60の4分の1＝15cm²）を 1：2 に分けましょう！", ExplanationSteps=new[]{"三角形ACD＝30cm²、その半分の三角形ACM＝15cm²","砂時計型（AM：CB＝1：2）より AP：PC ＝ 1：2","三角形AMP ＝ 15 × 1/(1 + 2) = 5cm²"}, YoumuComment="平行四辺形の中の砂時計型を見つける、図形マスターの代表問題です！" },
                        new MathQuestionData { Id="ch6_06", StageId="ch6_s1", Category="くりぬいた立体", Color=PanelColor.Red, Difficulty=2, Prompt="底面の半径3cm、高さ6cmの円柱から、同じ底面・同じ高さの円すいをくりぬいて残った立体の体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"56.52cm³","84.78cm³","113.04cm³","169.56cm³"}, AnswerIndex=2, Hint="円すいは円柱の 1/3 なので、くりぬいて残った体積は「円柱の 2/3」になります！", ExplanationSteps=new[]{"円柱の 1 − 1/3 ＝ 2/3 が残ります。","3 × 3 × 6 × 2/3 = 36","36 × 3.14 = 113.04cm³"}, YoumuComment="別々に3.14を掛けずに「円柱の 2/3」とまとめれば一瞬で求まりますね！" }
                    }
                },
                new StageData
                {
                    Id = "ch6_s2",
                    ChapterNumber = 6,
                    ChapterTitle = "最終章：遅達学園 卒業マスター試練！",
                    Title = "6-2 守護竜アルカディアと 最後の授業【LAST BOSS】",
                    Subtitle = "全ストーリー完結！3人の力でチャレンジする 遅達学園ラストバトル！",
                    LevelLabel = "レベル ★★★ MAX",
                    EnemyName = "遅達学園の守護竜・アルカディア",
                    EnemyTitle = "魔法教室の最終守護神",
                    EnemyArt = "Art/enemy_boss_final_dragon",
                    EnemyMaxHp = 1250,
                    EnemyAttack = 205,
                    EnemyInterval = 2,
                    IsBoss = true,
                    IsFinalStage = true,
                    IntroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="ゴゴゴゴゴ…！魔法教室の黒板いっぱいに黄金とライム色の大魔法陣が輝き、伝説の「遅達学園の守護竜・アルカディア」が姿をあらわした！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="serious", Text="す、すごいオーラ…！これが遅達学園の算数教室を守っている最後のボスなのね！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="happy", Text="ワクワクしてきたぜ！第1章のときは筆算をめんどうがってたおれたちが、ここまで来られたんだからな！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="ちょっと、めんどうがってたのはわたしだけみたいに言わないでよ！今はどんな問題が来てもワクワクしてるわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="ふふっ、お二人とも最高にいい顔をしていますよ！守護竜アルカディアも、お二人の成長をよろこんで試練を与えてくれています。" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="serious", Text="これが遅達学園の最後の黒板授業です！最終決戦を勝ちぬくラストポイントを伝えて、バトルへ向かいましょう！" }
                    },
                    Lecture = new[]
                    {
                        new LectureSlideData
                        {
                            Heading = "ラスト授業①：初めて見る応用問題も「知ってるワザの組み合わせ」！",
                            BoardTitle = "最終ボスを破る3つのひらめき",
                            BoardPoints = new[]
                            {
                                "時計の針の角度：長針は1分で「6度」、短針は1分で「0.5度」進む追いかけっこ！",
                                "電車が電車を追いこす距離 ＝「2本の電車の長さの和」を「速さの差」で割る！",
                                "円の中のぴったり正方形 ＝「対角線 × 対角線 ÷ 2」で面積が出る！"
                            },
                            YoumuText = "時計の問題も、実は第3章で習った「追いかけっこ」と同じなんです！1分間に針が何度進むかさえわかればバッチリですよ！",
                            YoumuExp = "serious",
                            StudentChar = "marisa",
                            StudentExp = "surprised",
                            StudentText = "おおっ、時計の針も分速6度と分速0.5度の追いかけ算なんだな！ぜんぶつながってるぜ！"
                        },
                        new LectureSlideData
                        {
                            Heading = "ラスト授業②：「もし全部〇〇だったら？」で解く つるかめワザ！",
                            BoardTitle = "合計の個数と代金から求めるワザ",
                            BoardPoints = new[]
                            {
                                "2種類の合計個数と合計金額がわかっているときは「もし全部安いほうだったら？」と考える！",
                                "実際の金額との差 ÷ 1個あたりの値段の差 ＝ 高いほうの個数！",
                                "出た答えをもとの条件にもどして「確かめ算」をすれば100点満点！"
                            },
                            YoumuText = "さあ、これで妖夢先生から伝えるひみつのワザはすべて教えました！霊夢さん、魔理沙さん、最後の魔法クイズバトルへいってらっしゃい！",
                            YoumuExp = "happy",
                            StudentChar = "reimu",
                            StudentExp = "happy",
                            StudentText = "ありがとう妖夢先生！いくわよ魔理沙、3人の力を合わせて最終試練クリアよ！"
                        }
                    },
                    OutroStory = new[]
                    {
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="まばゆい光が教室をつつみこみ、守護竜アルカディアがやさしくうなずくと、黒板に『祝・遅達学園 算数マスター認定！』の黄金の文字が浮かび上がった！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="やったぜーーーっ！！守護竜アルカディアに勝ったぞー！霊夢、妖夢先生、おれたちついに算数マスターだぜ！！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="ふふん、最初は算数が苦手だなんて思ってたけど…工夫や図のひらめきでパッと答えが出ると、ほんとに気持ちいいわね！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="霊夢さん、魔理沙さん、全6章の授業クリア、本当におめでとうございます！お二人が最後まであきらめずに考えぬいた力ですよ！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="surprised", RightChar="marisa", RightExp="happy", Text="あっ、そういえば妖夢先生！最終試練をクリアしたってことは…約束のスペシャルごほうび、もちろん用意してあるわよね！？" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="ふふっ、もちろんです！今日はお祝いに、特製の三色お団子タワーと温かいお茶をたっぷり用意してありますよ！" },
                        new StoryLineData { Speaker="marisa", SpeakerName="魔理沙", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="surprised", Text="うおおおっ、黒板のまえに特大お団子タワーが出てきたぜ！！いただきまーす！…もぐもぐ、最高にうまいぜー！" },
                        new StoryLineData { Speaker="reimu", SpeakerName="霊夢", LeftChar="reimu", LeftExp="happy", RightChar="marisa", RightExp="happy", Text="もぐもぐ…甘くておいし〜い！妖夢先生の授業なら、またいつでも受けに来たいくらいだわ！" },
                        new StoryLineData { Speaker="youmu", SpeakerName="妖夢先生", CenterChar="youmu", CenterExp="happy", Text="そして、画面のまえで最後までいっしょに問題を解きぬいてくれたあなたにも、妖夢先生から特大のはなまる満点をプレゼントします！" },
                        new StoryLineData { Speaker="narrator", SpeakerName="ナレーション", Text="キーンコーンカーンコーン♪ 桜舞う魔法教室に3人の笑顔と笑い声がひびきわたる。『遅達学園のふしぎな算数教室』全ストーリー完結！遊んでくれてありがとう！" }
                    },
                    Questions = new[]
                    {
                        new MathQuestionData { Id="ch6_07", StageId="ch6_s2", Category="分数の秘密ワザ", Color=PanelColor.Multi, Difficulty=3, Prompt="次の分数の足し算を 工夫して 求めましょう。\n1/2 + 1/6 + 1/12 + 1/20", Choices=new[]{"3/4","4/5","5/6","9/10"}, AnswerIndex=1, Hint="1/6 ＝ 1/2 − 1/3、1/12 ＝ 1/3 − 1/4、1/20 ＝ 1/4 − 1/5 に分けられると、まん中が全部消えます！", ExplanationSteps=new[]{"(1 − 1/2) + (1/2 − 1/3) + (1/3 − 1/4) + (1/4 − 1/5)","途中の分数がすべて打ち消し合って 1 − 1/5 = 4/5"}, YoumuComment="通分しなくてもドミノ倒しのように消える、分数計算の最高峰マジックです！" },
                        new MathQuestionData { Id="ch6_08", StageId="ch6_s2", Category="時計の針の角度", Color=PanelColor.Blue, Difficulty=3, Prompt="時計が「3時20分」をさしているとき、長針と短針が作る小さいほうの角度は何度ですか。\n（長針は1分で6度、短針は1分で0.5度進みます）", Choices=new[]{"15度","20度","25度","30度"}, AnswerIndex=1, Hint="12の位置を0度とすると、20分で長針は 6×20＝120度。短針は3の位置（90度）から 0.5×20度 進んでいます！", ExplanationSteps=new[]{"長針の位置：6 × 20 = 120度","短針の位置：90 + 0.5 × 20 = 100度","角度の差：120 − 100 = 20度"}, YoumuComment="短針も20分で「10度」進むことを見落とさなかったですね！素晴らしい！" },
                        new MathQuestionData { Id="ch6_09", StageId="ch6_s2", Category="電車の追いこし", Color=PanelColor.Yellow, Difficulty=3, Prompt="秒速25mで走る長さ150mの特急電車が、同じ向きに秒速15mで走る長さ100mの各駅電車に追いついてから、完全に追いこすまでに何秒かかりますか。", Choices=new[]{"15秒","20秒","25秒","30秒"}, AnswerIndex=2, Hint="追いついてから完全に追いこすまでにちぢめる距離は「2本の電車の長さの和（150＋100）」です！", ExplanationSteps=new[]{"追いこす距離：150 + 100 = 250m","速さの差：25 − 15 = 秒速10m","250 ÷ 10 = 25秒"}, YoumuComment="2本の電車の追いこしは「長さの和 ÷ 速さの差」！落ち着いて解けましたね！" },
                        new MathQuestionData { Id="ch6_10", StageId="ch6_s2", Category="円と正方形の面積", Color=PanelColor.Red, Difficulty=3, Prompt="半径6cmの円の中にぴったり入る正方形（4つの頂点が円周の上にある正方形）をかきました。\n円からこの正方形をくりぬいた残りの面積は何cm²ですか。（円周率は3.14）", Choices=new[]{"39.04cm²","41.04cm²","43.04cm²","56.52cm²"}, AnswerIndex=1, Hint="正方形の1辺はわからなくても、「対角線の長さ」が円の直径（12cm）です！ひし形と同じ「対角線×対角線÷2」を使いましょう！", ExplanationSteps=new[]{"円の面積：6 × 6 × 3.14 = 113.04cm²","正方形の面積：対角線12 × 対角線12 ÷ 2 = 72cm²","113.04 − 72 = 41.04cm²"}, YoumuComment="正方形を「対角線×対角線÷2」で求めるひらめき、とっても美しい解き方です！" },
                        new MathQuestionData { Id="ch6_11", StageId="ch6_s2", Category="組み合わせ立体", Color=PanelColor.Red, Difficulty=3, Prompt="底面の半径が3cm、高さが6cmの円柱の上に、同じ底面（半径3cm）で高さが6cmの円すいをぴったり重ねた「ロケット型」の立体の体積は何cm³ですか。（円周率は3.14）", Choices=new[]{"169.56cm³","197.82cm³","226.08cm³","254.34cm³"}, AnswerIndex=2, Hint="円柱は 3×3×6×3.14、円すいは 3×3×6÷3×3.14 です。3.14でまとめて最後に1回だけ掛けましょう！", ExplanationSteps=new[]{"円柱：3×3×6 = 54（×3.14） ／ 円すい：3×3×6÷3 = 18（×3.14）","合計：(54 + 18) × 3.14 = 72 × 3.14 = 226.08cm³"}, YoumuComment="別々に3.14を掛けずに (54＋18)×3.14 とまとめたあなたは立派な計算達人です！" },
                        new MathQuestionData { Id="ch6_12", StageId="ch6_s2", Category="ごほうび団子の数", Color=PanelColor.Multi, Difficulty=3, Prompt="1本80円のみたらし団子と、1本130円の三色団子を合わせて20本買ったところ、代金はちょうど2000円でした。\n1本130円の三色団子は何本買いましたか。", Choices=new[]{"6本","8本","10本","12本"}, AnswerIndex=1, Hint="「もし20本ぜんぶ80円のみたらし団子だったら？」と考えると、代金は1600円で400円たりません！1本取りかえるごとに50円増えます！", ExplanationSteps=new[]{"20本すべて80円だとすると 80 × 20 = 1600円","実際の2000円との差 400円 ÷ (130 − 80)円 = 8本"}, YoumuComment="見事正解！ごほうびの三色団子タワーをめしあがれ！算数マスター達成です！" }
                    }
                }
            };

            // 各スライド・各問題へ対応する黒板図解を自動割り当て
            string[][] lecDiagrams =
            {
                new[] { "Diagrams/diag_ch1_distributive", "Diagrams/diag_ch1_pairs" },
                new[] { "Diagrams/diag_ch1_reverse", "Diagrams/diag_ch1_frac_dec" },
                new[] { "Diagrams/diag_ch2_remainder", "Diagrams/diag_ch2_cycle" },
                new[] { "Diagrams/diag_ch2_sequence", "Diagrams/diag_ch2_pyramid" },
                new[] { "Diagrams/diag_ch3_tabibito", "Diagrams/diag_ch3_train_river" },
                new[] { "Diagrams/diag_ch3_ratio_work", "Diagrams/diag_ch3_salt_water" },
                new[] { "Diagrams/diag_ch4_angles", "Diagrams/diag_ch4_leaf_sector" },
                new[] { "Diagrams/diag_ch4_tri_ratio", "Diagrams/diag_ch4_similarity" },
                new[] { "Diagrams/diag_ch5_volume_cone", "Diagrams/diag_ch5_volume_cone" },
                new[] { "Diagrams/diag_ch5_surface_stack", "Diagrams/diag_ch5_revolution" },
                new[] { "Diagrams/diag_ch6_master_tips", "Diagrams/diag_ch5_surface_stack" },
                new[] { "Diagrams/diag_ch6_master_tips", "Diagrams/diag_ch4_similarity" },
            };
            var qDiagramMap = new Dictionary<string, string>
            {
                ["ch1_01"] = "Diagrams/diag_ch1_distributive",
                ["ch1_02"] = "Diagrams/diag_ch1_pairs",
                ["ch1_03"] = "Diagrams/diag_ch1_distributive",
                ["ch1_04"] = "Diagrams/diag_ch1_pairs",
                ["ch1_05"] = "Diagrams/diag_ch1_pairs",
                ["ch1_06"] = "Diagrams/diag_ch1_distributive",
                ["ch1_07"] = "Diagrams/diag_ch1_reverse",
                ["ch1_08"] = "Diagrams/diag_ch1_reverse",
                ["ch1_09"] = "Diagrams/diag_ch1_frac_dec",
                ["ch1_10"] = "Diagrams/diag_ch1_frac_dec",
                ["ch1_11"] = "Diagrams/diag_ch1_distributive",
                ["ch1_12"] = "Diagrams/diag_ch1_reverse",

                ["ch2_01"] = "Diagrams/diag_ch2_remainder",
                ["ch2_02"] = "Diagrams/diag_ch2_remainder",
                ["ch2_03"] = "Diagrams/diag_ch2_cycle",
                ["ch2_04"] = "Diagrams/diag_ch2_remainder",
                ["ch2_05"] = "Diagrams/diag_ch2_remainder",
                ["ch2_06"] = "Diagrams/diag_ch2_remainder",
                ["ch2_07"] = "Diagrams/diag_ch2_sequence",
                ["ch2_08"] = "Diagrams/diag_ch2_sequence",
                ["ch2_09"] = "Diagrams/diag_ch2_pyramid",
                ["ch2_10"] = "Diagrams/diag_ch2_sequence",
                ["ch2_11"] = "Diagrams/diag_ch2_pyramid",
                ["ch2_12"] = "Diagrams/diag_ch2_sequence",

                ["ch3_01"] = "Diagrams/diag_ch3_tabibito",
                ["ch3_02"] = "Diagrams/diag_ch3_tabibito",
                ["ch3_03"] = "Diagrams/diag_ch3_tabibito",
                ["ch3_04"] = "Diagrams/diag_ch3_train_river",
                ["ch3_05"] = "Diagrams/diag_ch3_train_river",
                ["ch3_06"] = "Diagrams/diag_ch3_train_river",
                ["ch3_07"] = "Diagrams/diag_ch3_ratio_work",
                ["ch3_08"] = "Diagrams/diag_ch3_ratio_work",
                ["ch3_09"] = "Diagrams/diag_ch3_ratio_work",
                ["ch3_10"] = "Diagrams/diag_ch3_salt_water",
                ["ch3_11"] = "Diagrams/diag_ch3_salt_water",
                ["ch3_12"] = "Diagrams/diag_ch3_ratio_work",

                ["ch4_01"] = "Diagrams/diag_ch4_angles",
                ["ch4_02"] = "Diagrams/diag_ch4_angles",
                ["ch4_03"] = "Diagrams/diag_ch4_angles",
                ["ch4_04"] = "Diagrams/diag_ch4_leaf_sector",
                ["ch4_05"] = "Diagrams/diag_ch4_leaf_sector",
                ["ch4_06"] = "Diagrams/diag_ch4_leaf_sector",
                ["ch4_07"] = "Diagrams/diag_ch4_tri_ratio",
                ["ch4_08"] = "Diagrams/diag_ch4_tri_ratio",
                ["ch4_09"] = "Diagrams/diag_ch4_similarity",
                ["ch4_10"] = "Diagrams/diag_ch4_similarity",
                ["ch4_11"] = "Diagrams/diag_ch4_similarity",
                ["ch4_12"] = "Diagrams/diag_ch2_remainder",

                ["ch5_01"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_02"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_03"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_04"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_05"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_06"] = "Diagrams/diag_ch5_volume_cone",
                ["ch5_07"] = "Diagrams/diag_ch5_surface_stack",
                ["ch5_08"] = "Diagrams/diag_ch5_surface_stack",
                ["ch5_09"] = "Diagrams/diag_ch5_surface_stack",
                ["ch5_10"] = "Diagrams/diag_ch5_revolution",
                ["ch5_11"] = "Diagrams/diag_ch5_revolution",
                ["ch5_12"] = "Diagrams/diag_ch5_surface_stack",

                ["ch6_01"] = "Diagrams/diag_ch1_distributive",
                ["ch6_02"] = "Diagrams/diag_ch2_remainder",
                ["ch6_03"] = "Diagrams/diag_ch3_tabibito",
                ["ch6_04"] = "Diagrams/diag_ch3_salt_water",
                ["ch6_05"] = "Diagrams/diag_ch4_similarity",
                ["ch6_06"] = "Diagrams/diag_ch5_volume_cone",
                ["ch6_07"] = "Diagrams/diag_ch1_frac_dec",
                ["ch6_08"] = "Diagrams/diag_ch3_tabibito",
                ["ch6_09"] = "Diagrams/diag_ch3_train_river",
                ["ch6_10"] = "Diagrams/diag_ch4_leaf_sector",
                ["ch6_11"] = "Diagrams/diag_ch5_volume_cone",
                ["ch6_12"] = "Diagrams/diag_ch6_master_tips",
            };

            // export_dialogues.mjs と完全同一の出現順で 1..N のボイスIDを自動割り当て（1..67は既存ファイルと完全一致）
            int voiceNo = 1;
            for (int si = 0; si < stages.Count; si++)
            {
                var st = stages[si];
                if (st.IntroStory != null)
                    foreach (var line in st.IntroStory) line.VoiceId = voiceNo++;
                if (st.Lecture != null)
                {
                    for (int li = 0; li < st.Lecture.Length; li++)
                    {
                        var lec = st.Lecture[li];
                        lec.YoumuVoiceId = voiceNo++;
                        lec.StudentVoiceId = voiceNo++;
                        if (si < lecDiagrams.Length && li < lecDiagrams[si].Length)
                            lec.DiagramArt = lecDiagrams[si][li];
                    }
                }
                if (st.OutroStory != null)
                    foreach (var line in st.OutroStory) line.VoiceId = voiceNo++;
                if (st.Questions != null)
                {
                    foreach (var q in st.Questions)
                    {
                        q.CommentVoiceId = voiceNo++;
                        if (qDiagramMap.TryGetValue(q.Id, out string dArt))
                            q.DiagramArt = dArt;
                    }
                }
            }
            return stages;
        }
    }
}

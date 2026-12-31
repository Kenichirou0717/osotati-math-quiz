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
                new StageData
                {
                    Id = "ch1_s1",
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
                new StageData
                {
                    Id = "ch2_s1",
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
                }
            };

            // 各スライド・各問題へ対応する黒板図解を自動割り当て
            string[][] lecDiagrams =
            {
                new[] { "Diagrams/diag_ch1_distributive", "Diagrams/diag_ch1_pairs" },
                new[] { "Diagrams/diag_ch1_reverse", "Diagrams/diag_ch1_frac_dec" },
                new[] { "Diagrams/diag_ch2_remainder", "Diagrams/diag_ch2_cycle" },
                new[] { "Diagrams/diag_ch2_sequence", "Diagrams/diag_ch2_pyramid" },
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
            };

            // export_dialogues.mjs と完全同一の出現順で 1..67 のボイスIDを自動割り当て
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

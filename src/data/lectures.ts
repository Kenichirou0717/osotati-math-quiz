import { StageLecture } from '../types/game';

export const LECTURES: Record<string, StageLecture> = {
  ch1_s1: {
    stageId: 'ch1_s1',
    title: '1-1 妖夢先生の黒板授業：まとめて計算するワザ',
    background: 'hakugyokurou',
    slides: [
      {
        heading: 'ポイント①：同じ数でまとめるワザ！',
        youmuText:
          'そのまま筆算するとたいへんな計算も、「同じ数がかけられていないかな？」とさがすだけで、あっという間にとけちゃうんですよ！',
        youmuExpression: 'normal',
        boardTitle: 'まとめて計算する決まり',
        boardPoints: [
          '○ × A ＋ ○ × B ＝ ○ × (A ＋ B)',
          '○ × A − ○ × B ＝ ○ × (A − B)',
          'とくに「3.14」は 途中でかけず、最後に1回だけかけるのがコツ！',
        ],
        example: {
          problem: '例題： 3.14 × 17 ＋ 3.14 × 3',
          solutionSteps: [
            '同じ「3.14」でまとめる → 3.14 × (17 ＋ 3)',
            'カッコの中は 20 → 3.14 × 20',
          ],
          answer: '62.8',
        },
        studentReaction: {
          character: 'marisa',
          expression: 'happy',
          text: 'おおっ！カッコの中が 20 や 100 みたいなキリのいい数になるようにできてるんだな！',
        },
      },
      {
        heading: 'ポイント②：100・1000を作るペアと 計算の順番',
        youmuText:
          '掛け算の順番を入れかえて「100」や「1000」を作るワザと、計算する順番も黒板で確認しておきましょう！',
        youmuExpression: 'serious',
        boardTitle: 'おぼえておきたいペアと 順番',
        boardPoints: [
          '25 × 4 ＝ 100 ／ 125 × 8 ＝ 1000（これを作ると超カンタン！）',
          '分数のカッコの外に 掛け算があるときは、中にかけて約分しよう！',
          '計算の順番：①カッコの中 → ② ×・÷ → ③ ＋・−',
        ],
        example: {
          problem: '例題： 25 × 12 × 3',
          solutionSteps: [
            '12 を「4 × 3」にわける → (25 × 4) × (3 × 3)',
            '100 × 9 ＝ 900',
          ],
          answer: '900',
        },
        studentReaction: {
          character: 'reimu',
          expression: 'happy',
          text: 'へぇ〜、これなら筆算しなくてもサクッととけそうね！よし、モンスターをたおしにいくわよ！',
        },
      },
    ],
  },

  ch1_s2: {
    stageId: 'ch1_s2',
    title: '1-2 妖夢先生の黒板授業：□を求める計算と 分数・小数',
    background: 'hakugyokurou',
    slides: [
      {
        heading: 'ポイント①：□（しかく）を求める「さかさま計算」',
        youmuText:
          '□にあてはまる数を求めるときは、ふだんの計算とは「ぎゃくの順番」で、大きなかたまりからほどいていくのがコツですよ！',
        youmuExpression: 'serious',
        boardTitle: 'まちがえやすい2つのワナに気をつけよう！',
        boardPoints: [
          '最後に計算する「＋・−」から ぎゃくにたどっていく',
          'ワナ①： A − □ ＝ B のときは「□ ＝ A − B」（足し算にしない！）',
          'ワナ②： A ÷ □ ＝ B のときは「□ ＝ A ÷ B」（掛け算にしない！）',
        ],
        example: {
          problem: '例題： 30 − □ × 2 ＝ 14',
          solutionSteps: [
            '「□ × 2」を ひとつのかたまりと見る',
            '30 − かたまり ＝ 14 → かたまり ＝ 30 − 14 ＝ 16',
            '□ × 2 ＝ 16 → □ ＝ 16 ÷ 2 ＝ 8',
          ],
          answer: '□ ＝ 8',
        },
        studentReaction: {
          character: 'reimu',
          expression: 'normal',
          text: '引き算や割り算の「うしろ」に□があるときだけ、そのままひく・わるのね！おぼえたわ！',
        },
      },
      {
        heading: 'ポイント②：小数と分数をパッとなおそう！',
        youmuText:
          '分数と小数がまざった計算は、分数にそろえて約分するとミスがへります。よく出る小数はパッとなおせるようにしましょう！',
        youmuExpression: 'happy',
        boardTitle: 'おぼえておくとべんりな 小数⇔分数',
        boardPoints: [
          '0.5 ＝ 1/2 ／ 0.25 ＝ 1/4 ／ 0.75 ＝ 3/4',
          '0.2 ＝ 1/5 ／ 0.4 ＝ 2/5 ／ 0.6 ＝ 3/5 ／ 0.8 ＝ 4/5',
          '0.125 ＝ 1/8 ／ 1.5 ＝ 3/2',
          '分数の割り算は「分母と分子をひっくり返した 掛け算」にして約分！',
        ],
        studentReaction: {
          character: 'marisa',
          expression: 'happy',
          text: 'バッチリ頭に入ったぜ！さあ、第1章のボスをたおしにいこう！',
        },
      },
    ],
  },

  ch2_s1: {
    stageId: 'ch2_s1',
    title: '2-1 妖夢先生の黒板授業：約数・倍数と くりかえしの決まり',
    background: 'forest',
    slides: [
      {
        heading: 'ポイント①：公倍数と あまりの秘密！',
        youmuText:
          'ここからは「数の秘密」です！「割り切れる数」や「あまりが出る数」は、最小公倍数をつかうとスッキリ解けるんですよ！',
        youmuExpression: 'normal',
        boardTitle: '倍数の3つのコツ',
        boardPoints: [
          '「AでもBでも割り切れる」→ AとBの最小公倍数をさがす！',
          '「Aでわると1たりない、Bでわっても1たりない」→ 最小公倍数 − 1',
          '「AかBの倍数」＝ Aの個数 ＋ Bの個数 − (かさなった公倍数の個数)',
        ],
        example: {
          problem: '例題： 3でわると2あまり、4でわると3あまる 一番小さい数は？',
          solutionSteps: [
            'どちらも「あと1たせば割り切れる」ことに気づく！',
            '3と4の最小公倍数は 12',
            '12 − 1 ＝ 11（確かめ：11÷3＝3あまり2、11÷4＝2あまり3）',
          ],
          answer: '11',
        },
        studentReaction: {
          character: 'reimu',
          expression: 'surprised',
          text: 'あ、あまりがちがうように見えても「あと1たりない」でそろってるのね！すごい！',
        },
      },
      {
        heading: 'ポイント②：くりかえしの決まりは「1組」と「あまり」で！',
        youmuText:
          '石や数字がくりかえし並ぶ問題では、まず「1組（くりかえしのまとまり）」を見つけて、割り算で考えましょう！',
        youmuExpression: 'serious',
        boardTitle: 'くりかえし問題の3ステップ',
        boardPoints: [
          '① 1組に何個ならんでいるか 数える',
          '② 「全部の数 ÷ 1組の個数 ＝ 何組 あまり 何個」を計算',
          '③ 1組の中の数 × 組数 ＋ あまりのぶんを先頭から数えてたす！',
        ],
        diagramId: 'ch2_tile_pattern',
        studentReaction: {
          character: 'marisa',
          expression: 'happy',
          text: '図に線を入れて1組ずつわければカンタンだな！よし、バトルにいこうぜ！',
        },
      },
    ],
  },

  ch2_s2: {
    stageId: 'ch2_s2',
    title: '2-2 妖夢先生の黒板授業：数の並びと ピラミッドのなぞ',
    background: 'forest',
    slides: [
      {
        heading: 'ポイント①：同じ数ずつ増える並びと 合計のワザ',
        youmuText:
          'いよいよ第2章のボス戦です！同じ数ずつ増える数の並びは、「間の数＝(番目 − 1)」をおぼえておけばカンタンに計算できますよ！',
        youmuExpression: 'serious',
        boardTitle: '数の並びの3つの式',
        boardPoints: [
          'N番目の数 ＝ はじめの数 ＋ 増える数 × (N − 1)',
          '何番目？ ＝ (その数 − はじめの数) ÷ 増える数 ＋ 1',
          '全部の合計 ＝ (はじめの数 ＋ おわりの数) × 個数 ÷ 2',
        ],
        example: {
          problem: '例題： 2, 5, 8, 11, … の10番目の数は？',
          solutionSteps: [
            'はじめの数＝2、増える数＝3、間の数＝10 − 1 ＝ 9',
            '2 ＋ 3 × 9 ＝ 2 ＋ 27 ＝ 29',
          ],
          answer: '29',
        },
        studentReaction: {
          character: 'marisa',
          expression: 'normal',
          text: '「(番目 − 1)」をわすれないのがポイントだな！よし、おぼえたぜ！',
        },
      },
      {
        heading: 'ポイント②：ピラミッドの並びと「0が何個並ぶ？」',
        youmuText:
          '最後に2つの秘密ワザを教えます！「ピラミッド形の数の並び」と「掛け算のおわりに0が何個並ぶか」のとくべつな考え方です！',
        youmuExpression: 'happy',
        boardTitle: 'ボスをたおす2つの秘密ワザ',
        boardPoints: [
          'ピラミッド：N段目の一番左 ＝「1つ前の段までの合計」＋ 1',
          'おわりの0の個数：0は「2×5」で生まれる →「5でわれる回数」を数える！',
          '※25（＝5×5）は「5」を2回もっているから、25の倍数のぶんもたしわすれないでね！',
        ],
        diagramId: 'ch2_group_sequence',
        studentReaction: {
          character: 'reimu',
          expression: 'happy',
          text: '妖夢先生の黒板説明のおかげでバッチリわかったわ！さあ魔理沙、ボス戦いくわよ！',
        },
      },
    ],
  },
};

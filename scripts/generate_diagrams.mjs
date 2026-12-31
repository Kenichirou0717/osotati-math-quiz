import fs from 'node:fs';
import os from 'node:os';
import path from 'node:path';
import { execFileSync } from 'node:child_process';

const outDir = path.resolve('unity_osotati', 'Assets', 'Resources', 'Diagrams');
const tmpDir = path.join(os.tmpdir(), 'osotati_svg_tmp');
fs.mkdirSync(outDir, { recursive: true });
fs.mkdirSync(tmpDir, { recursive: true });

const FONT = "Meiryo, 'Yu Gothic UI', sans-serif";

const wrapSvg = (body) => `<?xml version="1.0" encoding="UTF-8"?>
<svg xmlns="http://www.w3.org/2000/svg" width="900" height="320" viewBox="0 0 900 320">
  <defs>
    <marker id="arrowY" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#fde047"/>
    </marker>
    <marker id="arrowC" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#38bdf8"/>
    </marker>
  </defs>
  <rect x="4" y="4" width="892" height="312" rx="18" fill="#103828" stroke="#d97706" stroke-width="5"/>
  ${body}
</svg>`;

const DIAGRAMS = {
  // 1. まとめて計算（面積図）
  diag_ch1_distributive: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">図でわかる！同じ高さなら「横にくっつけて1つ」にできる！</text>
    <!-- 左：2つの長方形 -->
    <rect x="55" y="95" width="175" height="125" fill="#0ea5e9" fill-opacity="0.35" stroke="#38bdf8" stroke-width="4" rx="6"/>
    <text x="142" y="165" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">3.14 × 17</text>
    <text x="142" y="84" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="20" font-weight="bold">よこ 17</text>
    <text x="32" y="162" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="19" font-weight="bold">3.14</text>

    <text x="252" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="34" font-weight="bold">＋</text>

    <rect x="275" y="95" width="95" height="125" fill="#f43f5e" fill-opacity="0.35" stroke="#fb7185" stroke-width="4" rx="6"/>
    <text x="322" y="165" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">3.14×3</text>
    <text x="322" y="84" text-anchor="middle" fill="#fda4af" font-family="${FONT}" font-size="20" font-weight="bold">よこ 3</text>

    <!-- 矢印 -->
    <line x1="395" y1="158" x2="465" y2="158" stroke="#fde047" stroke-width="6" marker-end="url(#arrowY)"/>
    <text x="430" y="142" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="18" font-weight="bold">合体！</text>

    <!-- 右：合体した1つの長方形 -->
    <rect x="520" y="95" width="225" height="125" fill="#0ea5e9" fill-opacity="0.30" stroke="#38bdf8" stroke-width="4"/>
    <rect x="745" y="95" width="95" height="125" fill="#f43f5e" fill-opacity="0.30" stroke="#fb7185" stroke-width="4"/>
    <rect x="520" y="95" width="320" height="125" fill="none" stroke="#fde047" stroke-width="5" rx="6"/>
    <text x="495" y="162" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="19" font-weight="bold">3.14</text>
    <text x="680" y="82" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="23" font-weight="bold">よこ合計：17 ＋ 3 ＝ 20！</text>
    <text x="680" y="166" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="26" font-weight="bold">3.14 × 20 ＝ 62.8</text>
    <text x="450" y="282" text-anchor="middle" fill="#a7f3d0" font-family="${FONT}" font-size="21" font-weight="bold">★ 3.14 を最後に1回だけ掛けるだけでOK！</text>
  `),

  // 2. 最強ペアと計算の順番
  diag_ch1_pairs: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">おぼえると超ラク！100・1000を作るペア ＆ 計算の順番</text>
    <!-- 左：最強ペア -->
    <rect x="35" y="62" width="405" height="225" rx="14" fill="#0f2942" stroke="#38bdf8" stroke-width="3"/>
    <text x="237" y="96" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="21" font-weight="bold">★ キリのいい数を作るペア</text>
    <rect x="60" y="116" width="150" height="58" rx="12" fill="#f59e0b" fill-opacity="0.3" stroke="#fbbf24" stroke-width="3"/>
    <text x="135" y="153" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">25 × 4</text>
    <text x="235" y="153" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="28" font-weight="bold">＝</text>
    <rect x="260" y="116" width="155" height="58" rx="12" fill="#10b981" fill-opacity="0.35" stroke="#34d399" stroke-width="3"/>
    <text x="337" y="154" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="28" font-weight="bold">100</text>

    <rect x="60" y="196" width="150" height="58" rx="12" fill="#f43f5e" fill-opacity="0.3" stroke="#fb7185" stroke-width="3"/>
    <text x="135" y="233" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">125 × 8</text>
    <text x="235" y="233" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="28" font-weight="bold">＝</text>
    <rect x="260" y="196" width="155" height="58" rx="12" fill="#10b981" fill-opacity="0.35" stroke="#34d399" stroke-width="3"/>
    <text x="337" y="234" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="28" font-weight="bold">1000</text>

    <!-- 右：計算の順番 -->
    <rect x="465" y="62" width="400" height="225" rx="14" fill="#1e1b4b" stroke="#a78bfa" stroke-width="3"/>
    <text x="665" y="96" text-anchor="middle" fill="#ddd6fe" font-family="${FONT}" font-size="21" font-weight="bold">★ 計算する順番のルール</text>
    <rect x="495" y="114" width="340" height="44" rx="10" fill="#ec4899" fill-opacity="0.35" stroke="#f472b6" stroke-width="2.5"/>
    <text x="665" y="144" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">① カッコ (　) の中がいちばん先！</text>
    <rect x="495" y="170" width="340" height="44" rx="10" fill="#f59e0b" fill-opacity="0.35" stroke="#fbbf24" stroke-width="2.5"/>
    <text x="665" y="200" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">② つぎに 掛け算(×)・割り算(÷)</text>
    <rect x="495" y="226" width="340" height="44" rx="10" fill="#10b981" fill-opacity="0.35" stroke="#34d399" stroke-width="2.5"/>
    <text x="665" y="256" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">③ さいごに 足し算(＋)・引き算(−)</text>
  `),

  // 3. □を求めるさかさま計算（線分図）
  diag_ch1_reverse: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">線分図で見よう！  30 − (□ × 2) ＝ 14</text>
    <!-- 全体30のアーチ -->
    <path d="M 90 108 Q 450 55 810 108" fill="none" stroke="#fde047" stroke-width="3" stroke-dasharray="8,5"/>
    <rect x="380" y="62" width="140" height="34" rx="10" fill="#103828"/>
    <text x="450" y="87" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="23" font-weight="bold">ぜんたい 30</text>

    <!-- 線分バー -->
    <rect x="90" y="120" width="384" height="62" rx="8" fill="#f43f5e" fill-opacity="0.45" stroke="#fb7185" stroke-width="4"/>
    <text x="282" y="160" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">ひくかたまり（□ × 2）</text>

    <rect x="474" y="120" width="336" height="62" rx="8" fill="#0ea5e9" fill-opacity="0.45" stroke="#38bdf8" stroke-width="4"/>
    <text x="642" y="160" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">のこり 14</text>

    <!-- 下の解説ステップ -->
    <rect x="90" y="206" width="350" height="82" rx="12" fill="#0f2942" stroke="#fb7185" stroke-width="3"/>
    <text x="265" y="238" text-anchor="middle" fill="#fda4af" font-family="${FONT}" font-size="19" font-weight="bold">ステップ① かたまりを求める</text>
    <text x="265" y="272" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">30 − 14 ＝ 16</text>

    <line x1="450" y1="248" x2="495" y2="248" stroke="#fde047" stroke-width="5" marker-end="url(#arrowY)"/>

    <rect x="510" y="206" width="300" height="82" rx="12" fill="#0f2942" stroke="#34d399" stroke-width="3"/>
    <text x="660" y="238" text-anchor="middle" fill="#6ee7b7" font-family="${FONT}" font-size="19" font-weight="bold">ステップ② 2で割る</text>
    <text x="660" y="272" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="24" font-weight="bold">□ ＝ 16 ÷ 2 ＝ 8</text>
  `),

  // 4. 小数⇔分数 数直線チャート
  diag_ch1_frac_dec: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">パッとわかる！小数と分数の ものさし図（0 〜 1）</text>
    <!-- 数直線本体 -->
    <line x1="80" y1="165" x2="820" y2="165" stroke="#ffffff" stroke-width="5"/>
    <circle cx="80" cy="165" r="7" fill="#ffffff"/>
    <circle cx="820" cy="165" r="7" fill="#ffffff"/>
    <text x="80" y="205" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">0</text>
    <text x="820" y="205" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">1</text>

    <!-- 上段：4分の〇（0.25, 0.5, 0.75） -->
    ${[
      { x: 265, dec: '0.25', num: '1', den: '4' },
      { x: 450, dec: '0.5', num: '1', den: '2' },
      { x: 635, dec: '0.75', num: '3', den: '4' },
    ]
      .map(
        (p) => `
      <line x1="${p.x}" y1="145" x2="${p.x}" y2="165" stroke="#fde047" stroke-width="4"/>
      <rect x="${p.x - 52}" y="66" width="104" height="74" rx="10" fill="#f59e0b" fill-opacity="0.3" stroke="#fde047" stroke-width="2.5"/>
      <text x="${p.x - 16}" y="112" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="21" font-weight="bold">${p.dec}＝</text>
      <text x="${p.x + 28}" y="94" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">${p.num}</text>
      <line x1="${p.x + 15}" y1="101" x2="${p.x + 41}" y2="101" stroke="#ffffff" stroke-width="2.5"/>
      <text x="${p.x + 28}" y="124" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">${p.den}</text>
    `
      )
      .join('')}

    <!-- 下段：5分の〇（0.2, 0.4, 0.6, 0.8） -->
    ${[
      { x: 228, dec: '0.2', num: '1', den: '5' },
      { x: 376, dec: '0.4', num: '2', den: '5' },
      { x: 524, dec: '0.6', num: '3', den: '5' },
      { x: 672, dec: '0.8', num: '4', den: '5' },
    ]
      .map(
        (p) => `
      <line x1="${p.x}" y1="165" x2="${p.x}" y2="188" stroke="#38bdf8" stroke-width="4"/>
      <rect x="${p.x - 48}" y="196" width="96" height="70" rx="10" fill="#0ea5e9" fill-opacity="0.3" stroke="#38bdf8" stroke-width="2.5"/>
      <text x="${p.x - 14}" y="238" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="19" font-weight="bold">${p.dec}＝</text>
      <text x="${p.x + 26}" y="222" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">${p.num}</text>
      <line x1="${p.x + 14}" y1="229" x2="${p.x + 38}" y2="229" stroke="#ffffff" stroke-width="2.5"/>
      <text x="${p.x + 26}" y="251" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">${p.den}</text>
    `
      )
      .join('')}

    <text x="450" y="298" text-anchor="middle" fill="#a7f3d0" font-family="${FONT}" font-size="18" font-weight="bold">★ 0.125 ＝ 1/8、1.5 ＝ 3/2 もおぼえると最強！</text>
  `),

  // 5. 公倍数・ベン図とあまりの秘密
  diag_ch2_remainder: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">図でわかる！重なりを引くベン図 ＆ あと1足りないブロック</text>
    <!-- 左：ベン図 -->
    <rect x="30" y="56" width="420" height="238" rx="14" fill="#0f2942" stroke="#38bdf8" stroke-width="3"/>
    <text x="240" y="88" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① 3の倍数・5の倍数のベン図</text>
    <circle cx="185" cy="172" r="72" fill="#f43f5e" fill-opacity="0.35" stroke="#fb7185" stroke-width="3.5"/>
    <circle cx="295" cy="172" r="72" fill="#38bdf8" fill-opacity="0.35" stroke="#38bdf8" stroke-width="3.5"/>
    <text x="152" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">3の倍数</text>
    <text x="328" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">5の倍数</text>
    <text x="240" y="166" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="17" font-weight="bold">15の</text>
    <text x="240" y="188" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="17" font-weight="bold">倍数</text>
    <text x="240" y="276" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="17" font-weight="bold">2回数えた「15の倍数」を1回引く！</text>

    <!-- 右：あと1足りない図 -->
    <rect x="470" y="56" width="400" height="238" rx="14" fill="#1e1b4b" stroke="#fbbf24" stroke-width="3"/>
    <text x="670" y="88" text-anchor="middle" fill="#fde68a" font-family="${FONT}" font-size="19" font-weight="bold">②「あと1足すと割り切れる」図</text>
    <rect x="505" y="120" width="265" height="54" rx="8" fill="#10b981" fill-opacity="0.45" stroke="#34d399" stroke-width="3"/>
    <text x="637" y="155" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">求める数（11）</text>
    <rect x="774" y="120" width="60" height="54" rx="8" fill="#f59e0b" fill-opacity="0.3" stroke="#fde047" stroke-width="3" stroke-dasharray="6,4"/>
    <text x="804" y="155" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="20" font-weight="bold">＋1</text>

    <path d="M 505 186 L 505 200 L 834 200 L 834 186" fill="none" stroke="#fde047" stroke-width="3"/>
    <text x="670" y="232" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="21" font-weight="bold">3と4の最小公倍数 ＝ 12！</text>
    <text x="670" y="268" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">だから 12 − 1 ＝ 11</text>
  `),

  // 6. くりかえしの決まり（石並べ図）
  diag_ch2_cycle: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">くりかえしは「1組ごと」に区切り線を引こう！</text>
    <!-- 1組目 -->
    <rect x="42" y="68" width="290" height="96" rx="12" fill="#0f2942" stroke="#fde047" stroke-width="3.5"/>
    <text x="187" y="94" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="18" font-weight="bold">1組目（5個：●が2個）</text>
    ${[0, 1, 2, 3, 4]
      .map((i) => {
        const cx = 75 + i * 56;
        const blk = i < 2;
        return `<circle cx="${cx}" cy="130" r="18" fill="${blk ? '#1e293b' : '#f8fafc'}" stroke="${blk ? '#38bdf8' : '#94a3b8'}" stroke-width="3"/>`;
      })
      .join('')}

    <!-- 2組目 -->
    <rect x="352" y="68" width="290" height="96" rx="12" fill="#0f2942" stroke="#38bdf8" stroke-width="3"/>
    <text x="497" y="94" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="18" font-weight="bold">2組目（5個：●が2個）</text>
    ${[0, 1, 2, 3, 4]
      .map((i) => {
        const cx = 385 + i * 56;
        const blk = i < 2;
        return `<circle cx="${cx}" cy="130" r="18" fill="${blk ? '#1e293b' : '#f8fafc'}" stroke="${blk ? '#38bdf8' : '#94a3b8'}" stroke-width="3"/>`;
      })
      .join('')}

    <text x="676" y="136" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="28" font-weight="bold">…</text>

    <!-- あまりの2個 -->
    <rect x="708" y="68" width="150" height="96" rx="12" fill="#4c1d95" fill-opacity="0.6" stroke="#f472b6" stroke-width="3.5"/>
    <text x="783" y="94" text-anchor="middle" fill="#fbcfe8" font-family="${FONT}" font-size="18" font-weight="bold">あまり2個</text>
    <circle cx="752" cy="130" r="18" fill="#1e293b" stroke="#f472b6" stroke-width="3.5"/>
    <circle cx="814" cy="130" r="18" fill="#1e293b" stroke="#f472b6" stroke-width="3.5"/>

    <!-- 下の計算式ボックス -->
    <rect x="65" y="190" width="770" height="98" rx="14" fill="#0f2942" stroke="#34d399" stroke-width="3"/>
    <text x="450" y="226" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="23" font-weight="bold">37 ÷ 5 ＝ 7組 あまり 2個</text>
    <text x="450" y="266" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">黒石(●) ＝ 2個 × 7組 ＋ あまりの2個 ＝ 16個！</text>
  `),

  // 7. 同じ数ずつ増える並び（間の数アーチ図）
  diag_ch2_sequence: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">「間の数」は いつでも (番目 − 1) になる！</text>
    ${[
      { x: 105, val: '2', idx: '1番目' },
      { x: 245, val: '5', idx: '2番目' },
      { x: 385, val: '8', idx: '3番目' },
      { x: 525, val: '11', idx: '4番目' },
      { x: 775, val: '?', idx: '10番目' },
    ]
      .map(
        (n, i) => `
      <circle cx="${n.x}" cy="162" r="34" fill="${i === 4 ? '#f59e0b' : '#0ea5e9'}" fill-opacity="0.45" stroke="${i === 4 ? '#fde047' : '#38bdf8'}" stroke-width="4"/>
      <text x="${n.x}" y="172" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="28" font-weight="bold">${n.val}</text>
      <text x="${n.x}" y="222" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="18" font-weight="bold">${n.idx}</text>
    `
      )
      .join('')}

    ${[105, 245, 385]
      .map(
        (x) => `
      <path d="M ${x + 28} 132 Q ${x + 70} 82 ${x + 112} 132" fill="none" stroke="#fde047" stroke-width="3.5" marker-end="url(#arrowY)"/>
      <text x="${x + 70}" y="96" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="20" font-weight="bold">＋3</text>
    `
      )
      .join('')}
    <text x="650" y="170" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="30" font-weight="bold">……</text>

    <rect x="115" y="242" width="670" height="54" rx="12" fill="#0f2942" stroke="#34d399" stroke-width="3"/>
    <text x="450" y="277" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="23" font-weight="bold">10番目までの「＋3」は (10 − 1) ＝ 9回！ → 2 ＋ 3×9 ＝ 29</text>
  `),

  // 8. ピラミッドの並び＆0の個数図
  diag_ch2_pyramid: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="22" font-weight="bold">ピラミッドのなぞ ＆ 0は何個並ぶ？の図解</text>
    <!-- 左：ピラミッド -->
    <rect x="30" y="56" width="420" height="240" rx="14" fill="#0f2942" stroke="#38bdf8" stroke-width="3"/>
    <text x="240" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① 1つ前の段の「最後の数」＋ 1</text>
    <text x="240" y="122" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">1段目：       1</text>
    <text x="240" y="152" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="20" font-weight="bold">2段目：     2   3</text>
    <text x="240" y="182" text-anchor="middle" fill="#a7f3d0" font-family="${FONT}" font-size="20" font-weight="bold">3段目：   4   5   6</text>
    <text x="240" y="212" text-anchor="middle" fill="#fde68a" font-family="${FONT}" font-size="20" font-weight="bold">4段目： 7   8   9  10</text>
    <text x="240" y="252" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="18" font-weight="bold">9段目の最後＝1+2+…+9＝45</text>
    <text x="240" y="280" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">→ 10段目の左はしは 45＋1＝46！</text>

    <!-- 右：0の個数 -->
    <rect x="470" y="56" width="400" height="240" rx="14" fill="#1e1b4b" stroke="#f472b6" stroke-width="3"/>
    <text x="670" y="86" text-anchor="middle" fill="#fbcfe8" font-family="${FONT}" font-size="19" font-weight="bold">② 末尾の「0」は「5の個数」で決まる！</text>
    <rect x="500" y="106" width="340" height="48" rx="10" fill="#10b981" fill-opacity="0.35" stroke="#34d399" stroke-width="2.5"/>
    <text x="670" y="138" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">2 × 5 ＝ 10（0が1個できる！）</text>
    <rect x="500" y="166" width="340" height="58" rx="10" fill="#f43f5e" fill-opacity="0.35" stroke="#fb7185" stroke-width="2.5"/>
    <text x="670" y="192" text-anchor="middle" fill="#fef08a" font-family="${FONT}" font-size="19" font-weight="bold">★ 25 ＝ 5 × 5（5が2個もある！）</text>
    <text x="670" y="216" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">30÷5＝6個 ＋ 30÷25＝1個</text>
    <text x="670" y="268" text-anchor="middle" fill="#fde047" font-family="${FONT}" font-size="24" font-weight="bold">合計：6 ＋ 1 ＝ 7個！</text>
  `),
};

for (const [name, svg] of Object.entries(DIAGRAMS)) {
  const svgPath = path.join(tmpDir, `${name}.svg`);
  const tmpPng = path.join(tmpDir, `${name}.png`);
  const pngPath = path.join(outDir, `${name}.png`);
  fs.writeFileSync(svgPath, svg, 'utf8');
  execFileSync('magick', ['-background', 'none', svgPath, tmpPng]);
  fs.copyFileSync(tmpPng, pngPath);
  console.log(`Generated: ${pngPath}`);
}

fs.rmSync(tmpDir, { recursive: true, force: true });

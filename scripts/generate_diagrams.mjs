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
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#bef264"/>
    </marker>
    <marker id="arrowC" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#38bdf8"/>
    </marker>
    <marker id="arrowR" viewBox="0 0 10 10" refX="8" refY="5" markerWidth="7" markerHeight="7" orient="auto-start-reverse">
      <path d="M 0 1 L 10 5 L 0 9 z" fill="#fb7185"/>
    </marker>
  </defs>
  <rect x="4" y="4" width="892" height="312" rx="18" fill="#0b1d32" stroke="#84cc16" stroke-width="5"/>
  ${body}
</svg>`;

const DIAGRAMS = {
  // ==================== 第1章 ====================
  diag_ch1_distributive: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">図でわかる！同じ高さなら「横にくっつけて1つ」にできる！</text>
    <rect x="55" y="95" width="175" height="125" fill="#0ea5e9" fill-opacity="0.35" stroke="#38bdf8" stroke-width="4" rx="6"/>
    <text x="142" y="165" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">3.14 × 17</text>
    <text x="142" y="84" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="20" font-weight="bold">よこ 17</text>
    <text x="32" y="162" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">3.14</text>
    <text x="252" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="34" font-weight="bold">＋</text>
    <rect x="275" y="95" width="95" height="125" fill="#84cc16" fill-opacity="0.32" stroke="#a3e635" stroke-width="4" rx="6"/>
    <text x="322" y="165" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">3.14×3</text>
    <text x="322" y="84" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">よこ 3</text>
    <line x1="395" y1="158" x2="465" y2="158" stroke="#bef264" stroke-width="6" marker-end="url(#arrowY)"/>
    <text x="430" y="142" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">合体！</text>
    <rect x="520" y="95" width="225" height="125" fill="#0ea5e9" fill-opacity="0.30" stroke="#38bdf8" stroke-width="4"/>
    <rect x="745" y="95" width="95" height="125" fill="#84cc16" fill-opacity="0.30" stroke="#a3e635" stroke-width="4"/>
    <rect x="520" y="95" width="320" height="125" fill="none" stroke="#bef264" stroke-width="5" rx="6"/>
    <text x="495" y="162" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">3.14</text>
    <text x="680" y="82" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="23" font-weight="bold">よこ合計：17 ＋ 3 ＝ 20！</text>
    <text x="680" y="166" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="26" font-weight="bold">3.14 × 20 ＝ 62.8</text>
    <text x="450" y="282" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="21" font-weight="bold">★ 3.14 を最後に1回だけ掛けるだけでOK！</text>
  `),

  diag_ch1_pairs: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">おぼえると超ラク！100・1000を作るペア ＆ 計算の順番</text>
    <rect x="35" y="62" width="405" height="225" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="237" y="96" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="21" font-weight="bold">★ キリのいい数を作るペア</text>
    <rect x="60" y="116" width="150" height="58" rx="12" fill="#0ea5e9" fill-opacity="0.3" stroke="#38bdf8" stroke-width="3"/>
    <text x="135" y="153" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">25 × 4</text>
    <text x="235" y="153" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="28" font-weight="bold">＝</text>
    <rect x="260" y="116" width="155" height="58" rx="12" fill="#65a30d" fill-opacity="0.38" stroke="#a3e635" stroke-width="3"/>
    <text x="337" y="154" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="28" font-weight="bold">100</text>
    <rect x="60" y="196" width="150" height="58" rx="12" fill="#0ea5e9" fill-opacity="0.3" stroke="#38bdf8" stroke-width="3"/>
    <text x="135" y="233" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">125 × 8</text>
    <text x="235" y="233" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="28" font-weight="bold">＝</text>
    <rect x="260" y="196" width="155" height="58" rx="12" fill="#65a30d" fill-opacity="0.38" stroke="#a3e635" stroke-width="3"/>
    <text x="337" y="234" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="28" font-weight="bold">1000</text>
    <rect x="465" y="62" width="400" height="225" rx="14" fill="#102744" stroke="#84cc16" stroke-width="3"/>
    <text x="665" y="96" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">★ 計算する順番のルール</text>
    <rect x="495" y="114" width="340" height="44" rx="10" fill="#65a30d" fill-opacity="0.4" stroke="#a3e635" stroke-width="2.5"/>
    <text x="665" y="144" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">① カッコ (　) の中がいちばん先！</text>
    <rect x="495" y="170" width="340" height="44" rx="10" fill="#0284c7" fill-opacity="0.4" stroke="#38bdf8" stroke-width="2.5"/>
    <text x="665" y="200" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">② つぎに 掛け算(×)・割り算(÷)</text>
    <rect x="495" y="226" width="340" height="44" rx="10" fill="#1e3a5f" stroke="#7dd3fc" stroke-width="2.5"/>
    <text x="665" y="256" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">③ さいごに 足し算(＋)・引き算(−)</text>
  `),

  diag_ch1_reverse: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">線分図で見よう！  30 − (□ × 2) ＝ 14</text>
    <path d="M 90 108 Q 450 55 810 108" fill="none" stroke="#bef264" stroke-width="3" stroke-dasharray="8,5"/>
    <rect x="380" y="62" width="140" height="34" rx="10" fill="#0b1d32"/>
    <text x="450" y="87" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="23" font-weight="bold">ぜんたい 30</text>
    <rect x="90" y="120" width="384" height="62" rx="8" fill="#65a30d" fill-opacity="0.45" stroke="#a3e635" stroke-width="4"/>
    <text x="282" y="160" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">ひくかたまり（□ × 2）</text>
    <rect x="474" y="120" width="336" height="62" rx="8" fill="#0ea5e9" fill-opacity="0.45" stroke="#38bdf8" stroke-width="4"/>
    <text x="642" y="160" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="25" font-weight="bold">のこり 14</text>
    <rect x="90" y="206" width="350" height="82" rx="12" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="265" y="238" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">ステップ① かたまりを求める</text>
    <text x="265" y="272" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">30 − 14 ＝ 16</text>
    <line x1="450" y1="248" x2="495" y2="248" stroke="#bef264" stroke-width="5" marker-end="url(#arrowY)"/>
    <rect x="510" y="206" width="300" height="82" rx="12" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="660" y="238" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">ステップ② 2で割る</text>
    <text x="660" y="272" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="24" font-weight="bold">□ ＝ 16 ÷ 2 ＝ 8</text>
  `),

  diag_ch1_frac_dec: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">パッとわかる！小数と分数の ものさし図（0 〜 1）</text>
    <line x1="80" y1="165" x2="820" y2="165" stroke="#ffffff" stroke-width="5"/>
    <circle cx="80" cy="165" r="7" fill="#ffffff"/>
    <circle cx="820" cy="165" r="7" fill="#ffffff"/>
    <text x="80" y="205" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">0</text>
    <text x="820" y="205" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">1</text>
    ${[
      { x: 265, dec: '0.25', num: '1', den: '4' },
      { x: 450, dec: '0.5', num: '1', den: '2' },
      { x: 635, dec: '0.75', num: '3', den: '4' },
    ]
      .map(
        (p) => `
      <line x1="${p.x}" y1="145" x2="${p.x}" y2="165" stroke="#bef264" stroke-width="4"/>
      <rect x="${p.x - 52}" y="66" width="104" height="74" rx="10" fill="#65a30d" fill-opacity="0.35" stroke="#a3e635" stroke-width="2.5"/>
      <text x="${p.x - 16}" y="112" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">${p.dec}＝</text>
      <text x="${p.x + 28}" y="94" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">${p.num}</text>
      <line x1="${p.x + 15}" y1="101" x2="${p.x + 41}" y2="101" stroke="#ffffff" stroke-width="2.5"/>
      <text x="${p.x + 28}" y="124" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">${p.den}</text>
    `
      )
      .join('')}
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
    <text x="450" y="298" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">★ 0.125 ＝ 1/8、1.5 ＝ 3/2 もおぼえると最強！</text>
  `),

  // ==================== 第2章 ====================
  diag_ch2_remainder: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">図でわかる！重なりを引く図 ＆ あと1たりないブロック</text>
    <rect x="30" y="56" width="420" height="238" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="240" y="88" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① 3の倍数・5の倍数の重なり</text>
    <circle cx="185" cy="172" r="72" fill="#84cc16" fill-opacity="0.35" stroke="#a3e635" stroke-width="3.5"/>
    <circle cx="295" cy="172" r="72" fill="#38bdf8" fill-opacity="0.35" stroke="#38bdf8" stroke-width="3.5"/>
    <text x="152" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">3の倍数</text>
    <text x="328" y="168" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">5の倍数</text>
    <text x="240" y="166" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="17" font-weight="bold">15の</text>
    <text x="240" y="188" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="17" font-weight="bold">倍数</text>
    <text x="240" y="276" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">2回数えた「15の倍数」を1回引く！</text>
    <rect x="470" y="56" width="400" height="238" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="670" y="88" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">②「あと1足すと割り切れる」図</text>
    <rect x="505" y="120" width="265" height="54" rx="8" fill="#0ea5e9" fill-opacity="0.45" stroke="#38bdf8" stroke-width="3"/>
    <text x="637" y="155" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">求める数（11）</text>
    <rect x="774" y="120" width="60" height="54" rx="8" fill="#65a30d" fill-opacity="0.35" stroke="#bef264" stroke-width="3" stroke-dasharray="6,4"/>
    <text x="804" y="155" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">＋1</text>
    <path d="M 505 186 L 505 200 L 834 200 L 834 186" fill="none" stroke="#bef264" stroke-width="3"/>
    <text x="670" y="232" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">3と4の最小公倍数 ＝ 12！</text>
    <text x="670" y="268" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">だから 12 − 1 ＝ 11</text>
  `),

  diag_ch2_cycle: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">くりかえしは「1組ごと」に区切り線を引こう！</text>
    <rect x="42" y="68" width="290" height="96" rx="12" fill="#102744" stroke="#a3e635" stroke-width="3.5"/>
    <text x="187" y="94" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">1組目（5個：●が2個）</text>
    ${[0, 1, 2, 3, 4]
      .map((i) => {
        const cx = 75 + i * 56;
        const blk = i < 2;
        return `<circle cx="${cx}" cy="130" r="18" fill="${blk ? '#1e293b' : '#f8fafc'}" stroke="${blk ? '#a3e635' : '#94a3b8'}" stroke-width="3"/>`;
      })
      .join('')}
    <rect x="352" y="68" width="290" height="96" rx="12" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="497" y="94" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="18" font-weight="bold">2組目（5個：●が2個）</text>
    ${[0, 1, 2, 3, 4]
      .map((i) => {
        const cx = 385 + i * 56;
        const blk = i < 2;
        return `<circle cx="${cx}" cy="130" r="18" fill="${blk ? '#1e293b' : '#f8fafc'}" stroke="${blk ? '#38bdf8' : '#94a3b8'}" stroke-width="3"/>`;
      })
      .join('')}
    <text x="676" y="136" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="28" font-weight="bold">…</text>
    <rect x="708" y="68" width="150" height="96" rx="12" fill="#1e3a5f" stroke="#bef264" stroke-width="3.5"/>
    <text x="783" y="94" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="18" font-weight="bold">あまり2個</text>
    <circle cx="752" cy="130" r="18" fill="#1e293b" stroke="#bef264" stroke-width="3.5"/>
    <circle cx="814" cy="130" r="18" fill="#1e293b" stroke="#bef264" stroke-width="3.5"/>
    <rect x="65" y="190" width="770" height="98" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="450" y="226" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="23" font-weight="bold">37 ÷ 5 ＝ 7組 あまり 2個</text>
    <text x="450" y="266" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">黒石(●) ＝ 2個 × 7組 ＋ あまりの2個 ＝ 16個！</text>
  `),

  diag_ch2_sequence: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">「間の数」は いつでも (番目 − 1) になる！</text>
    ${[
      { x: 105, val: '2', idx: '1番目' },
      { x: 245, val: '5', idx: '2番目' },
      { x: 385, val: '8', idx: '3番目' },
      { x: 525, val: '11', idx: '4番目' },
      { x: 775, val: '?', idx: '10番目' },
    ]
      .map(
        (n, i) => `
      <circle cx="${n.x}" cy="162" r="34" fill="${i === 4 ? '#65a30d' : '#0ea5e9'}" fill-opacity="0.45" stroke="${i === 4 ? '#bef264' : '#38bdf8'}" stroke-width="4"/>
      <text x="${n.x}" y="172" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="28" font-weight="bold">${n.val}</text>
      <text x="${n.x}" y="222" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="18" font-weight="bold">${n.idx}</text>
    `
      )
      .join('')}
    ${[105, 245, 385]
      .map(
        (x) => `
      <path d="M ${x + 28} 132 Q ${x + 70} 82 ${x + 112} 132" fill="none" stroke="#bef264" stroke-width="3.5" marker-end="url(#arrowY)"/>
      <text x="${x + 70}" y="96" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="20" font-weight="bold">＋3</text>
    `
      )
      .join('')}
    <text x="650" y="170" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="30" font-weight="bold">……</text>
    <rect x="115" y="242" width="670" height="54" rx="12" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="450" y="277" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="23" font-weight="bold">10番目までの「＋3」は (10 − 1) ＝ 9回！ → 2 ＋ 3×9 ＝ 29</text>
  `),

  diag_ch2_pyramid: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">ピラミッドのなぞ ＆ 0は何個並ぶ？の図解</text>
    <rect x="30" y="56" width="420" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="240" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① 1つ前の段の「最後の数」＋ 1</text>
    <text x="240" y="122" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">1段目：       1</text>
    <text x="240" y="152" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="20" font-weight="bold">2段目：     2   3</text>
    <text x="240" y="182" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">3段目：   4   5   6</text>
    <text x="240" y="212" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">4段目： 7   8   9  10</text>
    <text x="240" y="252" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">9段目の最後＝1+2+…+9＝45</text>
    <text x="240" y="280" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">→ 10段目の左はしは 45＋1＝46！</text>
    <rect x="470" y="56" width="400" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="670" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">② おわりの「0」は「5の個数」で決まる！</text>
    <rect x="500" y="106" width="340" height="48" rx="10" fill="#0ea5e9" fill-opacity="0.35" stroke="#38bdf8" stroke-width="2.5"/>
    <text x="670" y="138" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">2 × 5 ＝ 10（0が1個できる！）</text>
    <rect x="500" y="166" width="340" height="58" rx="10" fill="#65a30d" fill-opacity="0.38" stroke="#a3e635" stroke-width="2.5"/>
    <text x="670" y="192" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">★ 25 ＝ 5 × 5（5が2個もある！）</text>
    <text x="670" y="216" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">30÷5＝6個 ＋ 30÷25＝1個</text>
    <text x="670" y="268" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="24" font-weight="bold">合計：6 ＋ 1 ＝ 7個！</text>
  `),

  // ==================== 第3章：速さと比 ====================
  diag_ch3_tabibito: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">2人の進み方で変わる！「出会い」と「追いかけ」の図</text>
    <!-- 左：出会い -->
    <rect x="30" y="56" width="415" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="237" y="88" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">① 向かい合って出会う（速さの和）</text>
    <line x1="65" y1="168" x2="410" y2="168" stroke="#ffffff" stroke-width="4"/>
    <circle cx="80" cy="142" r="16" fill="#84cc16"/>
    <line x1="102" y1="142" x2="215" y2="142" stroke="#bef264" stroke-width="5" marker-end="url(#arrowY)"/>
    <text x="155" y="122" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">分速70m</text>
    <circle cx="395" cy="142" r="16" fill="#38bdf8"/>
    <line x1="373" y1="142" x2="260" y2="142" stroke="#38bdf8" stroke-width="5" marker-end="url(#arrowC)"/>
    <text x="320" y="122" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="17" font-weight="bold">分速50m</text>
    <text x="237" y="216" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">1分で「70＋50＝120m」近づく！</text>
    <text x="237" y="264" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="21" font-weight="bold">時間 ＝ はなれた道のり ÷ 速さの和</text>

    <!-- 右：追いかけ -->
    <rect x="465" y="56" width="405" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="667" y="88" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="20" font-weight="bold">② うしろから追いかける（速さの差）</text>
    <line x1="495" y1="168" x2="840" y2="168" stroke="#ffffff" stroke-width="4"/>
    <circle cx="515" cy="142" r="16" fill="#84cc16"/>
    <line x1="536" y1="142" x2="700" y2="142" stroke="#bef264" stroke-width="5" marker-end="url(#arrowY)"/>
    <text x="605" y="120" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">追う：分速90m</text>
    <circle cx="660" cy="142" r="14" fill="#38bdf8"/>
    <line x1="678" y1="142" x2="780" y2="142" stroke="#38bdf8" stroke-width="4" marker-end="url(#arrowC)"/>
    <text x="748" y="120" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="16" font-weight="bold">前：分速60m</text>
    <text x="667" y="216" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">1分で「90−60＝30m」追いつく！</text>
    <text x="667" y="264" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="21" font-weight="bold">時間 ＝ はじめの差 ÷ 速さの差</text>
  `),

  diag_ch3_train_river: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">電車の通過（橋＋自分の長さ） ＆ 川くだり・川のぼり</text>
    <!-- 左：電車 -->
    <rect x="30" y="56" width="420" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="240" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">① 電車が橋をわたりきる道のり</text>
    <rect x="145" y="152" width="185" height="24" fill="#334155" stroke="#94a3b8" stroke-width="2"/>
    <text x="237" y="170" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="15" font-weight="bold">橋の長さ</text>
    <rect x="55" y="122" width="90" height="28" rx="6" fill="#65a30d" fill-opacity="0.5" stroke="#bef264" stroke-width="2.5" stroke-dasharray="5,3"/>
    <rect x="330" y="122" width="90" height="28" rx="6" fill="#0ea5e9" fill-opacity="0.7" stroke="#7dd3fc" stroke-width="3"/>
    <text x="375" y="142" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="14" font-weight="bold">電車</text>
    <line x1="145" y1="200" x2="420" y2="200" stroke="#bef264" stroke-width="4" marker-end="url(#arrowY)"/>
    <text x="240" y="236" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">先頭が進む距離 ＝ 橋 ＋ 電車の長さ！</text>
    <text x="240" y="272" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">（おしりが出るまで自分の長さぶん余計に進む）</text>

    <!-- 右：川の流れ -->
    <rect x="470" y="56" width="400" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="670" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">② 川の流れと 船の速さ</text>
    <rect x="498" y="108" width="344" height="52" rx="10" fill="#0284c7" fill-opacity="0.35" stroke="#38bdf8" stroke-width="2.5"/>
    <text x="670" y="141" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">くだり ＝ 船の速さ ＋ 川の流れ</text>
    <rect x="498" y="174" width="344" height="52" rx="10" fill="#65a30d" fill-opacity="0.35" stroke="#a3e635" stroke-width="2.5"/>
    <text x="670" y="207" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">のぼり ＝ 船の速さ − 川の流れ</text>
    <text x="670" y="268" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">★ 船の速さ ＝ (くだり ＋ のぼり) ÷ 2</text>
  `),

  diag_ch3_ratio_work: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">比をそろえるワザ ＆ 全体の仕事を「公倍数」にするワザ</text>
    <!-- 左：連比 -->
    <rect x="30" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="235" y="88" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="18" font-weight="bold">① 真ん中の「B」を最小公倍数にそろえる！</text>
    <text x="145" y="132" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">A ： B ＝ 2 ：</text>
    <text x="242" y="132" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">3</text>
    <text x="348" y="132" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="18" font-weight="bold">（×4）</text>
    <text x="172" y="168" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="21" font-weight="bold">B ： C ＝</text>
    <text x="242" y="168" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">4</text>
    <text x="325" y="168" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="20" font-weight="bold">： 5（×3）</text>
    <rect x="220" y="106" width="44" height="74" rx="8" fill="none" stroke="#bef264" stroke-width="2.5" stroke-dasharray="5,3"/>
    <line x1="58" y1="190" x2="412" y2="190" stroke="#bef264" stroke-width="3"/>
    <text x="235" y="232" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="23" font-weight="bold">A ： B ： C ＝ 8 ： 12 ： 15</text>
    <text x="235" y="272" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">3と4の最小公倍数「12」にそろえれば合体！</text>

    <!-- 右：仕事算 -->
    <rect x="460" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="665" y="88" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="18" font-weight="bold">② 仕事全体を「日数の最小公倍数」とおく！</text>
    <rect x="488" y="110" width="354" height="46" rx="10" fill="#0ea5e9" fill-opacity="0.32" stroke="#38bdf8" stroke-width="2.5"/>
    <text x="665" y="140" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">10日と15日 → 仕事全体を「30」にする！</text>
    <text x="665" y="188" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">Aは1日に 3、Bは1日に 2 進む</text>
    <text x="665" y="224" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">2人なら1日に「3 ＋ 2 ＝ 5」進む！</text>
    <text x="665" y="268" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="20" font-weight="bold">30 ÷ 5 ＝ 6日で完了！（分数いらず！）</text>
  `),

  diag_ch3_salt_water: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">食塩水は ビーカーに「とけている塩の重さ」を書きこもう！</text>
    <!-- ビーカー1 -->
    <rect x="65" y="82" width="180" height="150" rx="12" fill="#0ea5e9" fill-opacity="0.28" stroke="#38bdf8" stroke-width="4"/>
    <rect x="69" y="186" width="172" height="42" rx="8" fill="#bef264" fill-opacity="0.45"/>
    <text x="155" y="122" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">10% の食塩水</text>
    <text x="155" y="156" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="23" font-weight="bold">200g</text>
    <text x="155" y="215" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">塩：20g</text>

    <text x="282" y="166" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="36" font-weight="bold">＋</text>

    <!-- ビーカー2 -->
    <rect x="320" y="82" width="180" height="150" rx="12" fill="#0ea5e9" fill-opacity="0.38" stroke="#38bdf8" stroke-width="4"/>
    <rect x="324" y="176" width="172" height="52" rx="8" fill="#bef264" fill-opacity="0.55"/>
    <text x="410" y="122" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">15% の食塩水</text>
    <text x="410" y="156" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="23" font-weight="bold">300g</text>
    <text x="410" y="212" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">塩：45g</text>

    <line x1="522" y1="158" x2="585" y2="158" stroke="#bef264" stroke-width="6" marker-end="url(#arrowY)"/>

    <!-- 合計ビーカー -->
    <rect x="605" y="72" width="235" height="165" rx="14" fill="#65a30d" fill-opacity="0.28" stroke="#a3e635" stroke-width="4.5"/>
    <rect x="610" y="172" width="225" height="60" rx="8" fill="#bef264" fill-opacity="0.55"/>
    <text x="722" y="112" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">まぜた食塩水</text>
    <text x="722" y="148" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="24" font-weight="bold">全体：500g</text>
    <text x="722" y="210" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">塩合計：65g</text>

    <text x="450" y="284" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">★ こさ(%) ＝ 塩の合計(65g) ÷ 全体の重さ(500g) × 100 ＝ 13%！</text>
  `),

  // ==================== 第4章：平面図形 ====================
  diag_ch4_angles: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">平行線の「くの字」は 真ん中に補助線！ ＆ 外角の合計は360°</text>
    <!-- 左：平行線のくの字 -->
    <rect x="30" y="56" width="420" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="240" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">① Zの角（さっ角）で真ん中に集める！</text>
    <line x1="65" y1="118" x2="415" y2="118" stroke="#ffffff" stroke-width="3.5"/>
    <line x1="65" y1="242" x2="415" y2="242" stroke="#ffffff" stroke-width="3.5"/>
    <line x1="65" y1="180" x2="415" y2="180" stroke="#bef264" stroke-width="3" stroke-dasharray="8,5"/>
    <polyline points="145,118 260,180 165,242" fill="none" stroke="#38bdf8" stroke-width="4.5"/>
    <text x="198" y="138" fill="#7dd3fc" font-family="${FONT}" font-size="18" font-weight="bold">35°</text>
    <text x="205" y="174" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">35°</text>
    <text x="205" y="204" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">45°</text>
    <text x="202" y="236" fill="#7dd3fc" font-family="${FONT}" font-size="18" font-weight="bold">45°</text>
    <text x="345" y="172" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">35°＋45°</text>
    <text x="345" y="198" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="21" font-weight="bold">＝ 80°！</text>

    <!-- 右：多角形の外角 -->
    <rect x="470" y="56" width="400" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="670" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">② 何角形でも「外角の和」は 360°！</text>
    <polygon points="670,112 742,162 714,238 626,238 598,162" fill="#0ea5e9" fill-opacity="0.28" stroke="#38bdf8" stroke-width="3.5"/>
    <circle cx="670" cy="180" r="56" fill="none" stroke="#bef264" stroke-width="2.5" stroke-dasharray="5,4"/>
    <text x="670" y="186" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">正N角形</text>
    <text x="670" y="272" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">1つの外角 ＝ 360° ÷ N（内角 ＝ 180° − 外角）</text>
  `),

  diag_ch4_leaf_sector: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">おうぎ形の面積 ＆ 正方形の中の「葉っぱ形（0.57ワザ）」</text>
    <!-- 左：おうぎ形 -->
    <rect x="30" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="235" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① おうぎ形は「円の何分のいくつ？」</text>
    <path d="M 145 225 L 285 225 A 140 140 0 0 0 215 104 Z" fill="#0ea5e9" fill-opacity="0.4" stroke="#38bdf8" stroke-width="4"/>
    <text x="190" y="214" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">60°</text>
    <text x="215" y="252" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="19" font-weight="bold">半径 6cm</text>
    <text x="235" y="280" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">6×6×3.14 × (60/360) ＝ 6×3.14 ＝ 18.84</text>

    <!-- 右：葉っぱ形 -->
    <rect x="460" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="665" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">② 葉っぱ形 ＝ おうぎ形2つ − 正方形</text>
    <rect x="505" y="108" width="130" height="130" fill="#1e293b" stroke="#94a3b8" stroke-width="3"/>
    <path d="M 505 238 A 130 130 0 0 1 635 108 A 130 130 0 0 1 505 238 Z" fill="#84cc16" fill-opacity="0.6" stroke="#bef264" stroke-width="3.5"/>
    <text x="570" y="264" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">1辺 10cm</text>
    <text x="748" y="148" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="18" font-weight="bold">四分円2つ − 正方形</text>
    <text x="748" y="182" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">＝ 1辺×1辺×0.57</text>
    <text x="748" y="222" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">10×10×0.57</text>
    <text x="748" y="254" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="24" font-weight="bold">＝ 57 cm²！</text>
  `),

  diag_ch4_tri_ratio: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">高さが同じ三角形は「底辺の比 ＝ 面積の比」になる！</text>
    <polygon points="240,72 80,238 430,238" fill="#102744" stroke="#ffffff" stroke-width="3.5"/>
    <polygon points="240,72 80,238 220,238" fill="#84cc16" fill-opacity="0.42" stroke="#bef264" stroke-width="3.5"/>
    <polygon points="240,72 220,238 430,238" fill="#0ea5e9" fill-opacity="0.42" stroke="#38bdf8" stroke-width="3.5"/>
    <text x="168" y="190" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="24" font-weight="bold">面積 ②</text>
    <text x="305" y="190" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="24" font-weight="bold">面積 ③</text>
    <text x="150" y="272" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">底辺 2</text>
    <text x="325" y="272" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="22" font-weight="bold">底辺 3</text>

    <rect x="475" y="76" width="385" height="205" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="667" y="116" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">★ 頂点がいっしょなら高さも同じ！</text>
    <text x="667" y="160" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="20" font-weight="bold">全体が 50cm² で 底辺が 2：3 なら</text>
    <text x="667" y="202" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="22" font-weight="bold">左 ＝ 50 × 2/(2＋3) ＝ 20cm²</text>
    <text x="667" y="244" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="22" font-weight="bold">右 ＝ 50 × 3/(2＋3) ＝ 30cm²</text>
  `),

  diag_ch4_similarity: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">同じ形で大きさがちがう三角形（砂時計型・ピラミッド型）</text>
    <!-- 左：砂時計 -->
    <rect x="30" y="56" width="415" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="237" y="84" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">① 平行線の「砂時計型」</text>
    <text x="235" y="110" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">上底 2</text>
    <polygon points="150,118 320,118 235,176" fill="#84cc16" fill-opacity="0.45" stroke="#bef264" stroke-width="3.5"/>
    <polygon points="235,176 115,258 355,258" fill="#0ea5e9" fill-opacity="0.45" stroke="#38bdf8" stroke-width="3.5"/>
    <text x="235" y="146" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="16" font-weight="bold">面積 4</text>
    <text x="235" y="238" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">面積 3×3＝9</text>
    <text x="235" y="282" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="17" font-weight="bold">下底 3</text>

    <!-- 右：ルールまとめ -->
    <rect x="465" y="56" width="405" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="667" y="92" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">② 辺の比と 面積の比のルール！</text>
    <rect x="495" y="114" width="345" height="58" rx="10" fill="#0ea5e9" fill-opacity="0.32" stroke="#38bdf8" stroke-width="2.5"/>
    <text x="667" y="151" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="23" font-weight="bold">辺の長さの比 ＝ a ： b</text>
    <rect x="495" y="190" width="345" height="78" rx="10" fill="#65a30d" fill-opacity="0.38" stroke="#a3e635" stroke-width="3"/>
    <text x="667" y="224" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="23" font-weight="bold">面積の比 ＝ (a×a) ： (b×b)！</text>
    <text x="667" y="254" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">例：辺が 2：3 なら 面積は 4：9！</text>
  `),

  // ==================== 第5章：立体図形 ====================
  diag_ch5_volume_cone: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">円柱・円すいの体積（×1/3） ＆ 水そうに石をしずめる問題</text>
    <!-- 左：円すい -->
    <rect x="30" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="235" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="19" font-weight="bold">① とがった「すい」の体積は 3分の1！</text>
    <polygon points="126,108 76,218 176,218" fill="#84cc16" fill-opacity="0.4" stroke="#bef264" stroke-width="3"/>
    <ellipse cx="126" cy="218" rx="50" ry="15" fill="#84cc16" fill-opacity="0.5" stroke="#bef264" stroke-width="3"/>
    <line x1="126" y1="108" x2="126" y2="218" stroke="#ffffff" stroke-width="2" stroke-dasharray="5,4"/>
    <text x="306" y="148" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">円柱 ＝ 底面積 × 高さ</text>
    <text x="306" y="190" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">円すい ＝ 底面積×高さ÷3</text>
    <text x="235" y="272" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="16.5" font-weight="bold">★ 半径×半径×高さ÷3 を先に約分してから ×3.14！</text>

    <!-- 右：水そうと石 -->
    <rect x="460" y="56" width="410" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="665" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="19" font-weight="bold">② しずめた石の体積 ＝ ふえた水の段！</text>
    <rect x="505" y="112" width="145" height="125" fill="none" stroke="#ffffff" stroke-width="3"/>
    <rect x="507" y="165" width="141" height="70" fill="#0ea5e9" fill-opacity="0.45"/>
    <rect x="507" y="140" width="141" height="25" fill="#84cc16" fill-opacity="0.55" stroke="#bef264" stroke-width="2"/>
    <circle cx="578" cy="212" r="20" fill="#94a3b8" stroke="#ffffff" stroke-width="2"/>
    <text x="578" y="218" text-anchor="middle" fill="#0f172a" font-family="${FONT}" font-size="15" font-weight="bold">石</text>
    <text x="758" y="156" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="19" font-weight="bold">ふえた深さ</text>
    <text x="665" y="272" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">ふえた深さ ＝ 石の体積 ÷ 水そうの底面積！</text>
  `),

  diag_ch5_surface_stack: wrapSvg(`
    <text x="450" y="36" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">遅達学園の大定番！段々立体の表面積 ＆ 円すいの側面積ワザ</text>
    <!-- 左：段々立体の表面積 -->
    <rect x="30" y="56" width="420" height="240" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="240" y="86" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="18.5" font-weight="bold">① 段々の表面積は「外から見た3方向×2」！</text>
    <path d="M 68 222 L 68 130 L 122 130 L 122 176 L 176 176 L 176 222 Z" fill="#0ea5e9" fill-opacity="0.45" stroke="#38bdf8" stroke-width="3.5"/>
    <line x1="68" y1="115" x2="176" y2="115" stroke="#bef264" stroke-width="4"/>
    <line x1="192" y1="130" x2="192" y2="222" stroke="#bef264" stroke-width="4"/>
    <text x="318" y="148" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">上から見た面 ＝ 下と同じ！</text>
    <text x="318" y="184" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="17" font-weight="bold">右から見た面 ＝ 左と同じ！</text>
    <text x="240" y="268" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">表面積 ＝ (上から ＋ 前から ＋ 横から) × 2！</text>

    <!-- 右：円すいの側面積 -->
    <rect x="470" y="56" width="400" height="240" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="670" y="86" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="18.5" font-weight="bold">② 円すいの側面積（まわりの面積）ワザ！</text>
    <polygon points="558,114 514,214 602,214" fill="#84cc16" fill-opacity="0.4" stroke="#bef264" stroke-width="3"/>
    <ellipse cx="558" cy="214" rx="44" ry="12" fill="#0ea5e9" fill-opacity="0.5" stroke="#38bdf8" stroke-width="3"/>
    <text x="514" y="152" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="16" font-weight="bold">ななめ L</text>
    <text x="558" y="244" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="16.5" font-weight="bold">半径 r</text>
    <rect x="622" y="124" width="224" height="90" rx="10" fill="#65a30d" fill-opacity="0.38" stroke="#a3e635" stroke-width="2.5"/>
    <text x="734" y="158" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="18" font-weight="bold">側面積のひみつの式</text>
    <text x="734" y="196" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="22" font-weight="bold">L × r × 3.14！</text>
    <text x="670" y="274" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="16.5" font-weight="bold">表面積 ＝ 側面積(L×r×3.14) ＋ 底面積(r×r×3.14)</text>
  `),

  diag_ch5_revolution: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="22" font-weight="bold">直線のまわりで 1回転させてできる立体（回転体）！</text>
    <!-- 左：長方形→円柱 -->
    <rect x="35" y="62" width="400" height="232" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3"/>
    <text x="235" y="94" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="20" font-weight="bold">① 長方形を1回転 → 円柱になる！</text>
    <line x1="120" y1="112" x2="120" y2="256" stroke="#ffffff" stroke-width="3"/>
    <rect x="120" y="136" width="55" height="92" fill="#0ea5e9" fill-opacity="0.55" stroke="#38bdf8" stroke-width="3"/>
    <line x1="195" y1="182" x2="245" y2="182" stroke="#bef264" stroke-width="5" marker-end="url(#arrowY)"/>
    <rect x="265" y="136" width="110" height="92" fill="#0ea5e9" fill-opacity="0.35" stroke="#38bdf8" stroke-width="3"/>
    <ellipse cx="320" cy="136" rx="55" ry="15" fill="#0ea5e9" fill-opacity="0.5" stroke="#38bdf8" stroke-width="3"/>
    <ellipse cx="320" cy="228" rx="55" ry="15" fill="#0ea5e9" fill-opacity="0.5" stroke="#38bdf8" stroke-width="3"/>
    <text x="235" y="276" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">よこの長さが「底面の円の半径」になる！</text>

    <!-- 右：直角三角形→円すい -->
    <rect x="465" y="62" width="400" height="232" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3"/>
    <text x="665" y="94" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="20" font-weight="bold">② 直角三角形を1回転 → 円すいになる！</text>
    <line x1="550" y1="112" x2="550" y2="256" stroke="#ffffff" stroke-width="3"/>
    <polygon points="550,132 550,228 605,228" fill="#84cc16" fill-opacity="0.55" stroke="#bef264" stroke-width="3"/>
    <line x1="625" y1="182" x2="675" y2="182" stroke="#bef264" stroke-width="5" marker-end="url(#arrowY)"/>
    <polygon points="750,132 695,228 805,228" fill="#84cc16" fill-opacity="0.38" stroke="#bef264" stroke-width="3"/>
    <ellipse cx="750" cy="228" rx="55" ry="15" fill="#84cc16" fill-opacity="0.5" stroke="#bef264" stroke-width="3"/>
    <text x="665" y="276" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="18" font-weight="bold">体積 ＝ 半径×半径×3.14 × 高さ ÷ 3！</text>
  `),

  // ==================== 第6章：総合マスター ====================
  diag_ch6_master_tips: wrapSvg(`
    <text x="450" y="38" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="23" font-weight="bold">★ 遅達学園 算数マスター 3つの黄金ルール ★</text>
    <rect x="30" y="64" width="268" height="226" rx="14" fill="#102744" stroke="#a3e635" stroke-width="3.5"/>
    <text x="164" y="102" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="21" font-weight="bold">① 計算と数の秘密</text>
    <text x="164" y="146" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・同じ数でまとめる</text>
    <text x="164" y="182" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・3.14は最後に1回！</text>
    <text x="164" y="218" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・間の数＝(番目−1)</text>
    <text x="164" y="258" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="17" font-weight="bold">約分してから掛けよう！</text>

    <rect x="316" y="64" width="268" height="226" rx="14" fill="#102744" stroke="#38bdf8" stroke-width="3.5"/>
    <text x="450" y="102" text-anchor="middle" fill="#7dd3fc" font-family="${FONT}" font-size="21" font-weight="bold">② 速さ・割合・比</text>
    <text x="450" y="146" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・出会いは「速さの和」</text>
    <text x="450" y="182" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・追いかけは「速さの差」</text>
    <text x="450" y="218" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・共通な比を公倍数に</text>
    <text x="450" y="258" text-anchor="middle" fill="#bae6fd" font-family="${FONT}" font-size="17" font-weight="bold">線分図とビーカー図！</text>

    <rect x="602" y="64" width="268" height="226" rx="14" fill="#102744" stroke="#bef264" stroke-width="3.5"/>
    <text x="736" y="102" text-anchor="middle" fill="#d9f99d" font-family="${FONT}" font-size="21" font-weight="bold">③ 平面・立体図形</text>
    <text x="736" y="146" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・面積比＝辺×辺の比</text>
    <text x="736" y="182" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・外から見た3方向×2</text>
    <text x="736" y="218" text-anchor="middle" fill="#ffffff" font-family="${FONT}" font-size="18" font-weight="bold">・円すい側面＝L×r×3.14</text>
    <text x="736" y="258" text-anchor="middle" fill="#bef264" font-family="${FONT}" font-size="17" font-weight="bold">補助線で形を分けよう！</text>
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

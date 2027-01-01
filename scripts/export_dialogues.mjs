import fs from 'node:fs';

const src = fs.readFileSync('unity_osotati/Assets/Scripts/GameData.cs', 'utf8');
const mapSpeaker = (s) =>
  s === 'youmu' ? '妖夢' : s === 'reimu' ? '霊夢' : s === 'marisa' ? '魔理沙' : 'ナレーション';

const events = [];

// 1. StoryLineData (IntroStory & OutroStory)
const storyRe = /new StoryLineData\s*\{[^}]*Speaker="([^"]+)"[^}]*Text="([^"]+)"[^}]*\}/g;
let m;
while ((m = storyRe.exec(src)) !== null) {
  events.push({ pos: m.index, text: `@${mapSpeaker(m[1])}:${m[2].replace(/\\n/g, ' ')}` });
}

// 2. LectureSlideData (YoumuText & StudentText)
const lecRe = /YoumuText\s*=\s*"([^"]+)"[\s\S]*?StudentChar\s*=\s*"([^"]+)"[\s\S]*?StudentText\s*=\s*"([^"]+)"/g;
while ((m = lecRe.exec(src)) !== null) {
  events.push({ pos: m.index, text: `@妖夢:${m[1].replace(/\\n/g, ' ')}` });
  events.push({ pos: m.index + 1, text: `@${mapSpeaker(m[2])}:${m[3].replace(/\\n/g, ' ')}` });
}

// 3. Question YoumuComment
const commentRe = /YoumuComment="([^"]+)"/g;
while ((m = commentRe.exec(src)) !== null) {
  events.push({ pos: m.index, text: `@妖夢:${m[1].replace(/\\n/g, ' ')}` });
}

events.sort((a, b) => a.pos - b.pos);

fs.writeFileSync('scripts/dialogues_all.txt', events.map((e) => e.text).join('\r\n') + '\r\n', 'utf8');
fs.writeFileSync('scripts/dialogues_ch3_to_ch6.txt', events.slice(67).map((e) => e.text).join('\r\n') + '\r\n', 'utf8');

console.log(`TOTAL_LINES=${events.length}`);
console.log(`LINE_67=${events[66]?.text}`);
console.log(`NEW_LINES_68_TO_END=${events.length - 67}`);

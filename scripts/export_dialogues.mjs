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

const outPath = 'C:\\Users\\kenis\\Downloads\\6fd0da9f25a438a2e55f2529576cbc201ee299ce939053edef7adcc3e53c59bf.txt';
const content = events.map((e) => e.text).join('\r\n') + '\r\n';
fs.writeFileSync(outPath, content, 'utf8');

console.log(`WROTE_LINES=${events.length}`);
console.log(events.slice(0, 6).map((e) => e.text).join('\n'));
console.log('...');
console.log(events.slice(-4).map((e) => e.text).join('\n'));

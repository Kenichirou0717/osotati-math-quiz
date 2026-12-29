// Web Audio API を使った軽量な効果音エンジン（外部ファイル不要）

class SoundEngine {
  private ctx: AudioContext | null = null;
  private enabled = true;

  public setEnabled(enabled: boolean) {
    this.enabled = enabled;
  }

  private getContext(): AudioContext | null {
    if (!this.enabled || typeof window === 'undefined') return null;
    if (!this.ctx) {
      const AudioCtx = window.AudioContext || (window as unknown as { webkitAudioContext: typeof AudioContext }).webkitAudioContext;
      if (AudioCtx) {
        this.ctx = new AudioCtx();
      }
    }
    if (this.ctx && this.ctx.state === 'suspended') {
      this.ctx.resume().catch(() => {});
    }
    return this.ctx;
  }

  private playTone(
    freq: number,
    duration: number,
    type: OscillatorType = 'sine',
    volume = 0.12,
    delay = 0
  ) {
    const ctx = this.getContext();
    if (!ctx) return;

    const now = ctx.currentTime + delay;
    const osc = ctx.createOscillator();
    const gain = ctx.createGain();

    osc.type = type;
    osc.frequency.setValueAtTime(freq, now);

    gain.gain.setValueAtTime(0.001, now);
    gain.gain.exponentialRampToValueAtTime(volume, now + 0.015);
    gain.gain.exponentialRampToValueAtTime(0.001, now + duration);

    osc.connect(gain);
    gain.connect(ctx.destination);

    osc.start(now);
    osc.stop(now + duration + 0.02);
  }

  public playClick() {
    this.playTone(660, 0.07, 'triangle', 0.09);
  }

  public playPanelSelect() {
    this.playTone(523.25, 0.08, 'sine', 0.1, 0);
    this.playTone(783.99, 0.11, 'sine', 0.1, 0.05);
  }

  public playCorrect() {
    // ピンポーン
    this.playTone(880, 0.13, 'sine', 0.14, 0);
    this.playTone(1174.66, 0.28, 'sine', 0.15, 0.1);
  }

  public playWrong() {
    // ブッブー
    this.playTone(190, 0.16, 'sawtooth', 0.1, 0);
    this.playTone(155, 0.24, 'sawtooth', 0.1, 0.13);
  }

  public playAttack() {
    this.playTone(420, 0.08, 'square', 0.08, 0);
    this.playTone(220, 0.12, 'sawtooth', 0.09, 0.05);
  }

  public playSkill() {
    const notes = [523.25, 659.25, 783.99, 1046.5];
    notes.forEach((n, idx) => {
      this.playTone(n, 0.18, 'triangle', 0.12, idx * 0.06);
    });
  }

  public playVictory() {
    const fanfare = [523.25, 659.25, 783.99, 1046.5, 987.77, 1046.5];
    const delays = [0, 0.1, 0.2, 0.32, 0.48, 0.6];
    fanfare.forEach((n, i) => {
      this.playTone(n, i === fanfare.length - 1 ? 0.45 : 0.14, 'triangle', 0.13, delays[i]);
    });
  }
}

export const sound = new SoundEngine();

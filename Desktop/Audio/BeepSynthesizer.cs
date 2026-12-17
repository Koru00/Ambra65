using Raylib_cs;

namespace Desktop.Audio;

/// <summary>
/// Real-time 1-channel square-wave synthesizer driven by Raylib's AudioStream.
/// </summary>
public sealed class BeepSynthesizer : IDisposable {
    private const int SAMPLE_RATE = 44100;
    private const int SAMPLE_BIT_SIZE = 16;
    private const int CHANNELS = 1;
    private const int BUFFER_SIZE = 1024;
    private const short AMPLITUDE = 12000;
    
    private readonly short[] _buffer = new short[BUFFER_SIZE];
    private AudioStream _stream;
    private float _phase;
    private bool _isInitialized;

    public void Initialize() {
        Raylib.InitAudioDevice();
        if (!Raylib.IsAudioDeviceReady()) {
            throw new InvalidOperationException("Raylib could not initialize an audio device.");
        }

        Raylib.SetAudioStreamBufferSizeDefault(BUFFER_SIZE);
        AudioStream stream = Raylib.LoadAudioStream(SAMPLE_RATE, SAMPLE_BIT_SIZE, CHANNELS);
        if (!Raylib.IsAudioStreamValid(stream)) {
            Raylib.CloseAudioDevice();
            throw new InvalidOperationException("Raylib could not create the audio stream.");
        }

        _stream = stream;
        Raylib.SetAudioStreamVolume(_stream, 1.0f);
        Raylib.PlayAudioStream(_stream);
        _isInitialized = true;
    }

    public void Update(float frequencyHz) {
        if (!_isInitialized) return;

        while (Raylib.IsAudioStreamProcessed(_stream)) {
            FillBuffer(frequencyHz);
            Raylib.UpdateAudioStream(_stream, _buffer, _buffer.Length);
        }
    }
    
    public void Dispose() {
        if (!_isInitialized) return;
        Raylib.StopAudioStream(_stream);
        Raylib.UnloadAudioStream(_stream);
        Raylib.CloseAudioDevice();
        _isInitialized = false;
    }

    private void FillBuffer(float frequencyHz) {
        // Muted
        if (frequencyHz <= 0.0f) {
            Array.Clear(_buffer);
            _phase = 0.0f;
            return;
        }
        
        float phaseIncrement = frequencyHz / SAMPLE_RATE;
        for (int i = 0; i < _buffer.Length; i++) {
            _buffer[i] = _phase < 0.5f ? AMPLITUDE : (short)-AMPLITUDE;
            _phase += phaseIncrement;
            if (_phase >= 1.0f) {
                _phase -= 1.0f;
            }
        }
    }
}
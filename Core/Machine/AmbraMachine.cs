using Core.Bus;
using Core.Cpu;
using Core.Devices;
using Core.Diagnostics;

namespace Core.Machine;

public sealed class AmbraMachine {
    public const int CPU_CLOCK_HZ = 1_000_000;
    public const int TARGET_FPS = 60;
    public const int CYCLES_PER_FRAME = CPU_CLOCK_HZ / TARGET_FPS;
    
    private KeyboardDevice _keyboard;
    private AudioDevice _audio;
    private SerialPort _serialPort;
    private SystemBus _bus;
    private Cpu6502 _cpu;
    private int _cycleOverShoot;

    public AmbraMachine(int? rngSeed = null) {
        _keyboard = new KeyboardDevice();
        _audio = new AudioDevice();
        _serialPort = new SerialPort();
        _bus = new SystemBus(_keyboard, _audio, _serialPort, rngSeed);
        _cpu = new Cpu6502(_bus);
        _cpu.Reset();
    }
    
    public bool EnableVBlankNmi {get; set;} = false;
    public bool IsPaused {get; set;}
    public ulong FrameCount {get; private set;}

    public void LoadRom(ReadOnlySpan<byte> romData, bool reset = true) {
        _bus.LoadRom(romData);
        if (reset) {
            _bus.ClearRam();
        }
    }

    public void Reset(bool clearRam = true) {
        _cycleOverShoot = 0;
        FrameCount = 0;
        _bus.FrameTick = 0;
        _keyboard.Clear();
        _audio.Reset();
        if (clearRam) {
            _bus.ClearRam();
        }
        
        _cpu.Reset();
    }

    public void RunFrame() {
        if (IsPaused) {
            return;
        }
        
        int targetCycles = CYCLES_PER_FRAME - _cycleOverShoot;
        int executed = 0;
        while (executed < targetCycles) {
            executed += _cpu.Step();
        }
        
        _cycleOverShoot = executed - targetCycles;
        FrameCount++;
        _bus.FrameTick++;
        if (EnableVBlankNmi) {
            _cycleOverShoot = _cpu.TriggerNmi();
        }
    }

    public int StepInstruction() {
        return _cpu.Step();
    }

    public void RenderVideo(Span<uint> rgbaDestination, uint colorOff = MonochromeVideoDecoder.AMBER_OFF,
        uint colorOn = MonochromeVideoDecoder.AMBER_ON) {
        MonochromeVideoDecoder.DecodeToRgba(_bus.VramSpan, rgbaDestination, colorOff, colorOn);
    }

    public void SendKey(byte asciiCode) {
        _keyboard.EnqueueKey(asciiCode);
    }

    public byte PeekMemory(ushort address) {
        return _bus.Peek(address);
    }

    public List<DisassembledInstruction> DisassembleRange(ushort startAddress, int count) {
        return Disassembler.DisassembleRange(_bus, startAddress, count);
    }

    public MachineSnapshot GetSnapshot() {
        return new MachineSnapshot(_cpu.GetState(), FrameCount, _audio.FrequencyRegister, _audio.GetFrequencyHz(),
            _keyboard.HasPendingKey(), IsPaused);
    }

    public void AddSerialPortListener(Action<byte> handler) {
        ArgumentNullException.ThrowIfNull(handler);
        _serialPort.ByteTransmitted += handler;
    }
    
    public void RemoveSerialPortListener(Action<byte> handler) {
        ArgumentNullException.ThrowIfNull(handler);
        _serialPort.ByteTransmitted -= handler;
    }

    public void SendDataToSerialPort(ReadOnlySpan<byte> data) {
        _serialPort.EnqueueRx(data);
    }
}
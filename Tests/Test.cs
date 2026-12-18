using Core.Bus;
using Core.Cpu;
using Core.Devices;

namespace Tests;

public class Test {
    private KeyboardDevice _keyboard = new();
    private AudioDevice _audio = new();
    private SerialPort _serialPort = new();
    private SystemBus _bus;
    
    [SetUp]
    public void Setup() {
        _bus = new SystemBus(_keyboard, _audio,  _serialPort);
    }

    [Test]
    public void RamAndVram() {
        _bus.Write(0xA000, 0xF);
        Assert.That(_bus.Read(0xA000), Is.EqualTo(0xF));
        Assert.That(_bus.VramSpan[0], Is.EqualTo(0xF));
    }

    [Test]
    public void RomProtection() {
        byte[] rom = {1, 2, 3};
        _bus.LoadRom(rom.AsSpan());
        _bus.Write(0xE000, 0xF);
        Assert.That(_bus.Read(0xE000), Is.EqualTo(1));
    }

    [Test]
    public void SideEffectsVsPeekOnKeyboard() {
        _keyboard.EnqueueKey((byte)'A');
        Assert.That(_bus.Read(MemoryMap.KeyStatusRegister), Is.EqualTo(1));
        Assert.That(_bus.Peek(MemoryMap.KeyDataRegister), Is.EqualTo((byte)'A'));
        _bus.Read(MemoryMap.KeyDataRegister);
        Assert.That(_bus.Peek(MemoryMap.KeyStatusRegister), Is.EqualTo(0));
    }

    [Test]
    public void AudioWritesUseTheBeepFrequencyRegister() {
        _bus.FrameTick = 7;

        _bus.Write(MemoryMap.FrameTickRegister, 123);
        Assert.That(_bus.FrameTick, Is.EqualTo(7));
        Assert.That(_audio.FrequencyRegister, Is.Zero);

        _bus.Write(MemoryMap.BeepFreqRegister, 123);
        Assert.That(_bus.Read(MemoryMap.BeepFreqRegister), Is.EqualTo(123));
        Assert.That(_audio.FrequencyRegister, Is.EqualTo(123));
    }

    [Test]
    public void Cpu() {
        byte[] rom = {0xA2, 0, 0xA9, 0xAA, 0x9D, 0, 0xA0, 0xE8, 0xE0, 0x20, 0xD0, 0xF8, 0xEA};
        byte[] romImage = new byte[MemoryMap.RomSize];
        rom.CopyTo(romImage, 0);
        romImage[MemoryMap.ResetVector - MemoryMap.RomStart] = 0x00;
        romImage[MemoryMap.ResetVector - MemoryMap.RomStart + 1] = (byte)(MemoryMap.RomStart >> 8);
        _bus.LoadRom(romImage);
        Cpu6502 cpu = new Cpu6502(_bus);
        cpu.Reset();
        for (int i = 0; i < 500; i++) {
            if (cpu.Pc == 0xE00C) {
                break;
            }
            
            cpu.Step();
        }

        for (int i = 0; i < 0x1F; i++) {
            Assert.That(_bus.Peek((ushort)(0xA000 + i)), Is.EqualTo(0xAA));
        }
        
        Assert.That(_bus.Peek(0xA020), Is.EqualTo(0x00));
        Assert.That(cpu.X, Is.EqualTo(0x20));
        Assert.That(cpu.Flags.HasFlag(CpuFlags.Zero), Is.EqualTo(true));
    }
}
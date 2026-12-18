using Core.Bus;
using Core.Cpu;
using Core.Devices;

namespace Tests;

public class InstructionTests {
    [Test]
    public void Instructions() {
        KeyboardDevice device = new KeyboardDevice();
        AudioDevice audio = new AudioDevice();
        SerialPort serialPort = new SerialPort();
        SystemBus bus = new SystemBus(device, audio, serialPort);
        Cpu6502 cpu6502 = new Cpu6502(bus);

        byte[] program = [0xA9, 0x02, 0x6D, 0x05, 0xE0, 0x02];
        byte[] rom = new byte[MemoryMap.RomSize];
        program.CopyTo(rom, 0);
        int resetOffset = MemoryMap.ResetVector - MemoryMap.RomStart;
        rom[resetOffset] = (byte)(MemoryMap.RomStart & 0xFF);
        rom[resetOffset + 1] = (byte)(MemoryMap.RomStart >> 8);
        bus.LoadRom(rom);
        cpu6502.Reset();

        for (int i = 0; i < 2; i++) {
            cpu6502.Step();
        }

        Assert.That(cpu6502.A, Is.EqualTo(4));
    }
}
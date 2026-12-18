using Core.Bus;
using Core.Cpu;
using Core.Devices;

namespace Tests;

public class CpuBehaviorTests
{
    private SystemBus _bus = null!;
    private Cpu6502 _cpu = null!;

    [SetUp]
    public void SetUp()
    {
        _bus = new SystemBus(new KeyboardDevice(), new AudioDevice(), new SerialPort());
        _cpu = new Cpu6502(_bus);
    }

    [Test]
    public void ResetLoadsVectorAndInitializesRegisters()
    {
        LoadProgramAt(0xE123, 0xEA);

        Assert.That(_cpu.Pc, Is.EqualTo(0xE123));
        Assert.That(_cpu.A, Is.Zero);
        Assert.That(_cpu.X, Is.Zero);
        Assert.That(_cpu.Y, Is.Zero);
        Assert.That(_cpu.Sp, Is.EqualTo(0xFD));
        Assert.That(_cpu.Flags, Is.EqualTo(CpuFlags.InterruptDisable | CpuFlags.Unused));
        Assert.That(_cpu.TotalCycles, Is.Zero);
    }

    [Test]
    public void IndexedIndirectXUsesOneByteOperandAndWrapsZeroPagePointer()
    {
        _bus.Write(0x00FF, 0x20);
        _bus.Write(0x0000, 0xA0);
        _bus.Write(0xA020, 0x42);
        LoadProgram(0xA2, 0x01, 0xA1, 0xFE, 0xEA);
        _cpu.Step();

        Assert.That(_cpu.Step(), Is.EqualTo(6));
        Assert.That(_cpu.A, Is.EqualTo(0x42));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE004));
    }

    [Test]
    public void IndexedAbsoluteLoadAddsPageCrossCycle()
    {
        _bus.Write(0x0200, 0x42);
        LoadProgram(0xA2, 0x01, 0xBD, 0xFF, 0x01);
        _cpu.Step();

        Assert.That(_cpu.Step(), Is.EqualTo(5));
        Assert.That(_cpu.A, Is.EqualTo(0x42));
    }

    [Test]
    public void AdcIndirectYUsesOpcodeAndAddsPageCrossCycle()
    {
        _bus.Write(0x0010, 0xFF);
        _bus.Write(0x0011, 0x01);
        _bus.Write(0x0200, 0x01);
        LoadProgram(0xA0, 0x01, 0xA9, 0x01, 0x18, 0x71, 0x10);
        _cpu.Step();
        _cpu.Step();
        _cpu.Step();

        Assert.That(_cpu.Step(), Is.EqualTo(6));
        Assert.That(_cpu.A, Is.EqualTo(0x02));
    }

    [Test]
    public void SbcZeroPageSubtractsMemoryOperand()
    {
        _bus.Write(0x0010, 0x03);
        LoadProgram(0xA9, 0x05, 0x38, 0xE5, 0x10);
        _cpu.Step();
        _cpu.Step();

        _cpu.Step();

        Assert.That(_cpu.A, Is.EqualTo(0x02));
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Carry), Is.True);
    }

    [Test]
    public void JsrAndRtsReturnToInstructionAfterCall()
    {
        LoadProgram(0x20, 0x06, 0xE0, 0xA9, 0x42, 0xEA, 0x60);

        Assert.That(_cpu.Step(), Is.EqualTo(6));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE006));
        Assert.That(_cpu.Step(), Is.EqualTo(6));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE003));
        Assert.That(_cpu.Sp, Is.EqualTo(0xFD));
        _cpu.Step();
        Assert.That(_cpu.A, Is.EqualTo(0x42));
    }

    [Test]
    public void NopUsesTwoCyclesAndDoesNotConsumeAnOperand()
    {
        LoadProgram(0xEA, 0xA9, 0x42);

        Assert.That(_cpu.Step(), Is.EqualTo(2));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE001));
        _cpu.Step();
        Assert.That(_cpu.A, Is.EqualTo(0x42));
    }

    [TestCase(0x0A, 0x80, 0x00, true, true)]
    [TestCase(0x4A, 0x01, 0x00, true, true)]
    [TestCase(0x2A, 0x80, 0x00, true, true)]
    [TestCase(0x6A, 0x01, 0x00, true, true)]
    public void AccumulatorShiftsAndRotatesSetResultAndCarry(
        byte opcode, byte input, byte expected, bool carrySet, bool zeroSet)
    {
        LoadProgram(0xA9, input, 0x18, opcode);
        _cpu.Step();
        _cpu.Step();

        _cpu.Step();

        Assert.That(_cpu.A, Is.EqualTo(expected));
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Carry), Is.EqualTo(carrySet));
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Zero), Is.EqualTo(zeroSet));
    }

    [Test]
    public void PlaUpdatesZeroAndNegativeFlags()
    {
        LoadProgram(0xA9, 0x80, 0x48, 0xA9, 0x00, 0x68);
        for (int i = 0; i < 4; i++)
        {
            _cpu.Step();
        }

        Assert.That(_cpu.A, Is.EqualTo(0x80));
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Negative), Is.True);
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Zero), Is.False);
        Assert.That(_cpu.Sp, Is.EqualTo(0xFD));
    }

    [Test]
    public void BranchCountsTakenCycleAndUsesSignedOffset()
    {
        LoadProgram(0x18, 0x90, 0xFD);
        _cpu.Step();

        Assert.That(_cpu.Step(), Is.EqualTo(3));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE000));
        Assert.That(_cpu.TotalCycles, Is.EqualTo(5));
    }

    [Test]
    public void BranchAcrossPageAddsCycle()
    {
        LoadProgramAt(0xE0FC, 0xD0, 0x02, 0xEA, 0xEA);

        Assert.That(_cpu.Step(), Is.EqualTo(4));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE100));
    }

    [Test]
    public void DecimalSbcProducesBcdResultAndCorrectZeroFlag()
    {
        LoadProgram(0xF8, 0xA9, 0x50, 0x38, 0xE9, 0x01);
        for (int i = 0; i < 4; i++)
        {
            _cpu.Step();
        }

        Assert.That(_cpu.A, Is.EqualTo(0x49));
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Carry), Is.True);
        Assert.That(_cpu.Flags.HasFlag(CpuFlags.Zero), Is.False);
    }

    [Test]
    public void NotTakenIrqDoesNotChangeCpuStateButNmiIsServiced()
    {
        LoadProgram(0xEA);
        SetRomVector(MemoryMap.IrqVector, 0xE010);
        SetRomVector(MemoryMap.NmiVector, 0xE020);

        CpuState beforeIrq = _cpu.GetState();
        Assert.That(_cpu.TriggerIrq(), Is.Zero);
        Assert.That(_cpu.GetState(), Is.EqualTo(beforeIrq));

        Assert.That(_cpu.TriggerNmi(), Is.EqualTo(7));
        Assert.That(_cpu.Pc, Is.EqualTo(0xE020));
        Assert.That(_cpu.Sp, Is.EqualTo(0xFA));
        Assert.That(_cpu.TotalCycles, Is.EqualTo(7));
        Assert.That(_bus.Peek(0x01FD), Is.EqualTo(0xE0));
        Assert.That(_bus.Peek(0x01FC), Is.EqualTo(0x00));
        Assert.That((_bus.Peek(0x01FB) & (byte)CpuFlags.Break), Is.Zero);
    }

    private void LoadProgram(params byte[] program) => LoadProgramAt(0xE000, program);

    private void LoadProgramAt(ushort address, params byte[] program)
    {
        byte[] rom = new byte[MemoryMap.RomSize];
        program.CopyTo(rom, address - MemoryMap.RomStart);
        WriteRomVector(rom, MemoryMap.ResetVector, address);
        _bus.LoadRom(rom);
        _cpu.Reset();
    }

    private void SetRomVector(ushort vector, ushort address)
    {
        byte[] rom = new byte[MemoryMap.RomSize];
        WriteRomVector(rom, MemoryMap.ResetVector, 0xE000);
        WriteRomVector(rom, vector, address);
        _bus.LoadRom(rom);
    }

    private static void WriteRomVector(byte[] rom, ushort vector, ushort address)
    {
        int offset = vector - MemoryMap.RomStart;
        rom[offset] = (byte)address;
        rom[offset + 1] = (byte)(address >> 8);
    }
}

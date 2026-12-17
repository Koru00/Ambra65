using Core.Bus;

namespace Core.Cpu;

public sealed partial class Cpu6502 {
    private readonly IBus _bus;
    private readonly ushort _resetVector;

    public byte A { get; private set; }
    public byte X { get; private set; }
    public byte Y { get; private set; }
    public byte Sp { get; private set; }
    public ushort Pc { get; private set; }
    public CpuFlags Flags { get; private set; }
    public ulong TotalCycles { get; private set; }

    public Cpu6502(IBus bus) {
        ArgumentNullException.ThrowIfNull(bus);
        _bus = bus;
        _resetVector = MemoryMap.ResetVector;
    }

    public Cpu6502(IBus bus, ushort resetVector) {
        ArgumentNullException.ThrowIfNull(bus);
        _bus = bus;
        _resetVector = resetVector;
    }
    
    public void Reset() {
        A = 0;
        X = 0;
        Y = 0;
        Sp = 0xFD;
        Pc = _bus.ReadWord(_resetVector);
        Flags = CpuFlags.InterruptDisable | CpuFlags.Unused;
        TotalCycles = 0;
    }

    public CpuState GetState() {
        return new CpuState(A, X, Y, Sp, Pc, Flags, TotalCycles);
    }

    public int TriggerNmi() {
        return ServiceInterrupt(MemoryMap.NmiVector);
    }
    
    public int TriggerIrq() {
        if (GetFlag(CpuFlags.InterruptDisable)) {
            return 0;
        }
        
        return ServiceInterrupt(MemoryMap.IrqVector);
    }
    
    private int ServiceInterrupt(ushort vectorAddress) {
        PushWord(Pc);
        PushByte((byte)((Flags & ~CpuFlags.Break) | CpuFlags.Unused));
        SetFlag(CpuFlags.InterruptDisable, true);
        Pc = _bus.ReadWord(vectorAddress);
        TotalCycles += 7;
        return 7;
    }

    private byte FetchByte() {
        return _bus.Read(Pc++);
    }

    private ushort FetchWord() {
        ushort low = FetchByte();
        ushort high = FetchByte();
        return (ushort)(high << 8 | low);
    }

    private void PushByte(byte value) {
        _bus.Write((ushort)(MemoryMap.StackBase + Sp), value);
        Sp--;
    }

    private byte PopByte() {
        Sp++;
        return _bus.Read((ushort)(MemoryMap.StackBase + Sp));
    }
    
    private void PushWord(ushort value) {
        PushByte((byte)(value >> 8));
        PushByte((byte)(value & 0xFF));
    }

    private ushort PopWord() {
        ushort low = PopByte();
        ushort high = PopByte();
        return (ushort)(high << 8 | low);
    }

    private bool GetFlag(CpuFlags flag) {
        return (Flags & flag) != 0;
    }
    
    private void SetFlag(CpuFlags flag, bool condition) {
        if (condition) {
            Flags |= flag;
        }
        else {
            Flags &= ~flag;
        }
    }

    private void UpdateZeroAndNegativeFlags(byte value) {
        SetFlag(CpuFlags.Zero, value == 0);
        SetFlag(CpuFlags.Negative, (value & 0x80) != 0);
    }

    public int Step() {
        byte opcode = FetchByte();
        OpcodeMetadata meta = MetadataTable[opcode];
        var (address, pageCrossed) = ResolveAddress(meta.Mode);
        int cycles = meta.BaseCycles;
        if (meta.CheckPageCross && pageCrossed) {
            cycles += 1;
        }
        
        cycles += ExecuteInstruction(opcode, address, pageCrossed);
        TotalCycles += (ulong)cycles;
        return cycles;
    }
}
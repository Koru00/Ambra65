namespace Core.Cpu;

public readonly record struct CpuState(byte A, byte X, byte Y, byte Sp, ushort Pc, CpuFlags Status, ulong TotalCycles);
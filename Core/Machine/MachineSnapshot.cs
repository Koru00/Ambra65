using Core.Cpu;

namespace Core.Machine;

public readonly record struct MachineSnapshot(CpuState Cpu, ulong FrameCount, byte AudioRegister, float AudioFrequencyHz, bool HasPendingKey, bool IsPaused);
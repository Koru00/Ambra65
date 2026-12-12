namespace Core.Cpu;

public enum AddressingMode : byte {
    Implied, Accumulator, Immediate,
    ZeroPage, ZeroPageX, ZeroPageY,
    Relative,
    Absolute, AbsoluteX, AbsoluteY,
    Indirect, IndexedIndirectX, IndexedIndirectY
}
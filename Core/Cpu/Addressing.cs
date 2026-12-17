using System.Numerics;

namespace Core.Cpu;

public partial class Cpu6502 {
    private static bool CrossesPage(ushort addrA, ushort addrB) {
        return (addrA & 0xFF00) != (addrB & 0xFF00);
    }

    private ushort ReadZeroPageWord(byte zpAddress) {
        byte low = _bus.Read(zpAddress);
        byte high = _bus.Read((byte)(zpAddress + 1));
        return (ushort)(high << 8 | low);
    }

    private (ushort Address, bool PageCrossed) ResolveAddress(AddressingMode mode) {
        switch (mode) {
            case AddressingMode.Implied:
            case AddressingMode.Accumulator:
                return (0, false);
            case AddressingMode.Immediate:
                return (Pc++, false);
            case AddressingMode.ZeroPage:
                return (FetchByte(), false);
            case AddressingMode.ZeroPageX:
                return ((byte)(FetchByte() + X), false);
            case AddressingMode.ZeroPageY:
                return ((byte)(FetchByte() + Y), false);
            case AddressingMode.Relative:
                sbyte offset = (sbyte)FetchByte();
                ushort target = (ushort)(Pc + offset);
                return (target, CrossesPage(Pc, target));
            case AddressingMode.Absolute:
                return (FetchWord(), false);
            case AddressingMode.AbsoluteX:
            {
                ushort baseAddr = FetchWord();
                ushort addr = (ushort)(baseAddr + X);
                return (addr, CrossesPage(baseAddr, addr));
            }
            case AddressingMode.AbsoluteY:
            {
                ushort baseAddr = FetchWord();
                ushort addr = (ushort)(baseAddr + Y);
                return (addr, CrossesPage(baseAddr, addr));
            }
            case AddressingMode.Indirect:
            {
                ushort ptr = FetchWord();
                return (_bus.ReadWord(ptr), false);
            }
            case AddressingMode.IndexedIndirectX:
            {
                byte zpPtr = (byte)(FetchByte() + X);
                return (ReadZeroPageWord(zpPtr), false);
            }
            case AddressingMode.IndexedIndirectY:
            {
                byte zpPtr = FetchByte();
                var baseAddr = ReadZeroPageWord(zpPtr);
                var addr = (ushort)(baseAddr + Y);
                return (addr, CrossesPage(baseAddr, addr));
            }
            default:
                throw new ArgumentOutOfRangeException(nameof(mode), mode, null);
        }
    }
}
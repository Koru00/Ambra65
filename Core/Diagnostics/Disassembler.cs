using Core.Bus;
using Core.Cpu;

namespace Core.Diagnostics;

public readonly record struct DisassembledInstruction(ushort Address, string HexBytes, string Text, ushort NextAddress);

public static class Disassembler {
    public static DisassembledInstruction DisassembleAt(IBus bus, ushort address) {
        byte opcode = bus.Peek(address);
        OpcodeMetadata meta = Cpu6502.MetadataTable[opcode];
        byte lo = 0;
        byte hi = 0;
        ushort word = 0;
        switch (meta.ByteLength) {
            case 2:
                lo = bus.Peek((ushort)(address + 1));
                break;
            case 3:
            {
                lo = bus.Peek((ushort)(address + 1));
                hi = bus.Peek((ushort)(address + 2));
                word = (ushort)(hi << 8 | lo);
                break;
            }
        }

        var nextAddress = (ushort)(address + meta.ByteLength);
        switch (meta.Mode) {
            case AddressingMode.Implied:
                return new DisassembledInstruction(address, $"{opcode:X2}", meta.Mnemonic, nextAddress);
            case AddressingMode.Accumulator:
                return new DisassembledInstruction(address, $"{opcode:X2}", $"{meta.Mnemonic} A", nextAddress);
            case AddressingMode.Immediate:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} #${lo:X2}", nextAddress);
            case AddressingMode.ZeroPage:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} ${lo:X2}", nextAddress);
            case AddressingMode.ZeroPageX:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} ${lo:X2},X", nextAddress);
            case AddressingMode.ZeroPageY:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} ${lo:X2},Y", nextAddress);
            case AddressingMode.Relative:
                var target = (ushort)(address + 2 + (sbyte)lo);
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} ${target:X4}", nextAddress);
            case AddressingMode.Absolute:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2} {hi:X2}", $"{meta.Mnemonic} ${word:X4}", nextAddress);
            case AddressingMode.AbsoluteX:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2} {hi:X2}", $"{meta.Mnemonic} ${word:X4},X", nextAddress);
            case AddressingMode.AbsoluteY:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2} {hi:X2}", $"{meta.Mnemonic} ${word:X4},Y", nextAddress);
            case AddressingMode.Indirect:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2} {hi:X2}", $"{meta.Mnemonic} (${word:X4})", nextAddress);
            case AddressingMode.IndexedIndirectX:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} (${lo:X2},X)", nextAddress);
            case AddressingMode.IndexedIndirectY:
                return new DisassembledInstruction(address, $"{opcode:X2} {lo:X2}", $"{meta.Mnemonic} (${lo:X2},Y)", nextAddress);
            default:
                throw new ArgumentOutOfRangeException();
        }
    }

    public static List<DisassembledInstruction> DisassembleRange(IBus bus, ushort startAddress, int count) {
        List<DisassembledInstruction> instructions = new List<DisassembledInstruction>(count);
        ushort address = startAddress;
        for (int i = 0; i < count; i++) {
            DisassembledInstruction instruction = DisassembleAt(bus, address);
            instructions.Insert(i, instruction);
            address = instruction.NextAddress;
        }
        
        return instructions;
    }
}
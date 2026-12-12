namespace Core.Cpu;

public sealed partial class Cpu6502 {
    internal static readonly OpcodeMetadata[] MetadataTable = BuildMetadataTable();

    private static OpcodeMetadata[] BuildMetadataTable()
    {
        var table = new OpcodeMetadata[256];
        for (int i = 0; i < 256; i++) {
            table[i] = new OpcodeMetadata("???", AddressingMode.Implied, 2, 1, false);
        }
        
        // LDA
        table[0xA9] = new OpcodeMetadata("LDA", AddressingMode.Immediate, 2, 2, false);
        table[0xA5] = new OpcodeMetadata("LDA", AddressingMode.ZeroPage, 2, 3, false);
        table[0xB5] = new OpcodeMetadata("LDA", AddressingMode.ZeroPageX, 2, 4, false);
        table[0xAD] = new OpcodeMetadata("LDA", AddressingMode.Absolute, 3, 4, false);
        table[0xBD] = new OpcodeMetadata("LDA", AddressingMode.AbsoluteX, 3, 4, true);
        table[0xB9] = new OpcodeMetadata("LDA", AddressingMode.AbsoluteY, 3, 4, true);
        table[0xA1] = new OpcodeMetadata("LDA", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0xB1] = new OpcodeMetadata("LDA", AddressingMode.IndexedIndirectY, 2, 5, true);
        
        // LDX
        table[0xA2] = new OpcodeMetadata("LDX", AddressingMode.Immediate, 2, 2, false);
        table[0xA6] = new OpcodeMetadata("LDX", AddressingMode.ZeroPage, 2, 3, false);
        table[0xB6] = new OpcodeMetadata("LDX", AddressingMode.ZeroPageY, 2, 4, false);
        table[0xAE] = new OpcodeMetadata("LDX", AddressingMode.Absolute, 3, 4, false);
        table[0xBE] = new OpcodeMetadata("LDX", AddressingMode.AbsoluteY, 3, 4, true);

        // LDY
        table[0xA0] = new OpcodeMetadata("LDY", AddressingMode.Immediate, 2, 2, false);
        table[0xA4] = new OpcodeMetadata("LDY", AddressingMode.ZeroPage, 2, 3, false);
        table[0xB4] = new OpcodeMetadata("LDY", AddressingMode.ZeroPageX, 2, 4, false);
        table[0xAC] = new OpcodeMetadata("LDY", AddressingMode.Absolute, 3, 4, false);
        table[0xBC] = new OpcodeMetadata("LDY", AddressingMode.AbsoluteX, 3, 4, true);
        
        // STA
        table[0x85] = new OpcodeMetadata("STA", AddressingMode.ZeroPage, 2, 3, false);
        table[0x95] = new OpcodeMetadata("STA", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x8D] = new OpcodeMetadata("STA", AddressingMode.Absolute, 3, 4, false);
        table[0x9D] = new OpcodeMetadata("STA", AddressingMode.AbsoluteX, 3, 5, false);
        table[0x99] = new OpcodeMetadata("STA", AddressingMode.AbsoluteY, 3, 5, false);
        table[0x81] = new OpcodeMetadata("STA", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0x91] = new OpcodeMetadata("STA", AddressingMode.IndexedIndirectY, 2, 6, false);
        
        // STX
        table[0x86] = new OpcodeMetadata("STX", AddressingMode.ZeroPage, 2, 3, false);
        table[0x96] = new OpcodeMetadata("STX", AddressingMode.ZeroPageY, 2, 4, false);
        table[0x8E] = new OpcodeMetadata("STX", AddressingMode.Absolute, 3, 4, false);
        
        // STY
        table[0x84] = new OpcodeMetadata("STY", AddressingMode.ZeroPage, 2, 3, false);
        table[0x94] = new OpcodeMetadata("STY", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x8C] = new OpcodeMetadata("STY", AddressingMode.Absolute, 3, 4, false);
        
        // INX/INY
        table[0xE8] = new OpcodeMetadata("INX", AddressingMode.Implied, 1, 2, false);
        table[0xC8] = new OpcodeMetadata("INY", AddressingMode.Implied, 1, 2, false);
        
        // DEX/DEY
        table[0xCA] = new OpcodeMetadata("DEX", AddressingMode.Implied, 1, 2, false);
        table[0x88] = new OpcodeMetadata("DEY", AddressingMode.Implied, 1, 2, false);
        
        // CMP
        table[0xC9] = new OpcodeMetadata("CMP", AddressingMode.Immediate, 2, 2, false);
        table[0xC5] = new OpcodeMetadata("CMP", AddressingMode.ZeroPage, 2, 3, false);
        table[0xD5] = new OpcodeMetadata("CMP", AddressingMode.ZeroPageX, 2, 4, false);
        table[0xCD] = new OpcodeMetadata("CMP", AddressingMode.Absolute, 3, 4, false);
        table[0xDD] = new OpcodeMetadata("CMP", AddressingMode.AbsoluteX, 3, 4, true);
        table[0xD9] = new OpcodeMetadata("CMP", AddressingMode.AbsoluteY, 3, 4, true);
        table[0xC1] = new OpcodeMetadata("CMP", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0xD1] = new OpcodeMetadata("CMP", AddressingMode.IndexedIndirectY, 2, 5, true);
        
        // CPX
        table[0xE0] = new OpcodeMetadata("CPX", AddressingMode.Immediate, 2, 2, false);
        table[0xE4] = new OpcodeMetadata("CPX", AddressingMode.ZeroPage, 2, 3, false);
        table[0xEC] = new OpcodeMetadata("CPX", AddressingMode.Absolute, 3, 4, false);
        
        // BNE/BEQ
        table[0xD0] = new OpcodeMetadata("BNE", AddressingMode.Relative, 2, 2, false);
        table[0xF0] = new OpcodeMetadata("BEQ", AddressingMode.Relative, 2, 2, false);
        
        // JMP
        table[0x4C] = new OpcodeMetadata("JMP", AddressingMode.Absolute, 3, 3, false);
        table[0x6C] = new OpcodeMetadata("JMP", AddressingMode.Indirect, 3, 5, false);
        
        // JSR/RTS
        table[0x20] = new OpcodeMetadata("JSR", AddressingMode.Absolute, 3, 6, false);
        table[0x60] = new OpcodeMetadata("RTS", AddressingMode.Indirect, 1, 6, false);
        
        // NOP
        table[0xEA] = new OpcodeMetadata("NOP", AddressingMode.Immediate, 1, 2, false);
        
        return table;
    }

    private int ExecuteInstruction(byte opcode, ushort address, bool pageCrossed)
    {
        int cycles = 0;
        switch (opcode) {
            case 0xA9 or 0xA5 or 0xB5 or 0xAD or 0xBD or 0xB9 or 0xA1 or 0xB1:
                ExecuteLda(address);
                break;
            case 0xA2 or 0xA6 or 0xB6 or 0xAE or 0xBE:
                ExecuteLdx(address);
                break;
            case 0xA0 or 0xA4 or 0xB4 or 0xAC or 0xBC:
                ExecuteLdy(address);
                break;
            case 0x85 or 0x95 or 0x8D or 0x9D or 0x99 or 0x81 or 0x91:
                ExecuteSta(address);
                break;
            case 0x86 or 0x96 or 0x8E:
                ExecuteStx(address);
                break;
            case 0x84 or 0x94 or 0x8C:
                ExecuteSty(address);
                break;
            case 0xE8:
                ExecuteInx();
                break;
            case 0xC8:
                ExecuteIny();
                break;
            case 0xCA:
                ExecuteDex();
                break;
            case 0x88:
                ExecuteDey();
                break;
            case 0xC9 or 0xC5 or 0xD5 or 0xCD or 0xDD or 0xD9 or 0xC1 or 0xD1:
                ExecuteCmp(address);
                break;
            case 0xE0 or 0xE4 or 0xEC:
                ExecuteCpx(address);
                break;
            case 0xD0:
                cycles = ExecuteBne(address, pageCrossed);
                break;
            case 0xF0:
                cycles = ExecuteBeq(address, pageCrossed);
                break;
            case 0x4C or 0x6C:
                ExecuteJmp(address);
                break;
            case 0x20:
                ExecuteJsr(address);
                break;
            case 0x60:
                ExecuteRts();
                break;
            case 0xEA: // NOP
                return 0;
            default:
                throw new NotImplementedException($"Opcode 0x{opcode:X2} not implemented yet.");
        }
        
        return cycles;
    }
}
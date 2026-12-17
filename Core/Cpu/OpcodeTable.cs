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
        table[0xBD] = new OpcodeMetadata("LDA", AddressingMode.AbsoluteX, 4, 4, true);
        table[0xB9] = new OpcodeMetadata("LDA", AddressingMode.AbsoluteY, 3, 4, true);
        table[0xA1] = new OpcodeMetadata("LDA", AddressingMode.IndexedIndirectX, 6, 2, false);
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
        table[0x20] = new OpcodeMetadata("JSR", AddressingMode.Absolute, 6, 3, false);
        table[0x60] = new OpcodeMetadata("RTS", AddressingMode.Implied, 6, 1, false);
        
        // NOP
        table[0xEA] = new OpcodeMetadata("NOP", AddressingMode.Implied, 2, 1, false);
        
        // Transfer
        table[0xAA] = new OpcodeMetadata("TAX", AddressingMode.Implied, 2, 1, false);
        table[0x8A] = new OpcodeMetadata("TXA", AddressingMode.Implied, 2, 1, false);
        table[0xA8] = new OpcodeMetadata("TAY", AddressingMode.Implied, 2, 1, false);
        table[0x98] = new OpcodeMetadata("TYA", AddressingMode.Implied, 2, 1, false);
        table[0xBA] = new OpcodeMetadata("TSX", AddressingMode.Implied, 2, 1, false);
        table[0x9A] = new OpcodeMetadata("TXS", AddressingMode.Implied, 2, 1, false);
        
        // Stack
        table[0x48] = new OpcodeMetadata("PHA", AddressingMode.Implied, 3, 1, false);
        table[0x68] = new OpcodeMetadata("PLA", AddressingMode.Implied, 4, 1, false);
        table[0x08] = new OpcodeMetadata("PHP", AddressingMode.Implied, 3, 1, false);
        table[0x28] = new OpcodeMetadata("PLP", AddressingMode.Implied, 4, 1, false);
        
        // Flag
        table[0x18] = new OpcodeMetadata("CLC", AddressingMode.Implied, 2, 1, false);
        table[0x38] = new OpcodeMetadata("SEC", AddressingMode.Implied, 2, 1, false);
        table[0x58] = new OpcodeMetadata("CLI", AddressingMode.Implied, 2, 1, false);
        table[0x78] = new OpcodeMetadata("SEI", AddressingMode.Implied, 2, 1, false);
        table[0xB8] = new OpcodeMetadata("CLV", AddressingMode.Implied, 2, 1, false);
        table[0xD8] = new OpcodeMetadata("CLD", AddressingMode.Implied, 2, 1, false);
        table[0xF8] = new OpcodeMetadata("SED", AddressingMode.Implied, 2, 1, false);
        
        // Branch
        table[0x90] = new OpcodeMetadata("BCC", AddressingMode.Relative, 2, 2, false);
        table[0xB0] = new OpcodeMetadata("BCS", AddressingMode.Relative, 2, 2, false);
        table[0x10] = new OpcodeMetadata("BPL", AddressingMode.Relative, 2, 2, false);
        table[0x30] = new OpcodeMetadata("BMI", AddressingMode.Relative, 2, 2, false);
        table[0x50] = new OpcodeMetadata("BVC", AddressingMode.Relative, 2, 2, false);
        table[0x70] = new OpcodeMetadata("BVS", AddressingMode.Relative, 2, 2, false);

        // Compare/Sys
        table[0xC0] = new OpcodeMetadata("CPY", AddressingMode.Immediate, 2, 2, false);
        table[0xC4] = new OpcodeMetadata("CPY", AddressingMode.ZeroPage, 2, 3, false);
        table[0xCC] = new OpcodeMetadata("CPY", AddressingMode.Absolute, 3, 4, false);
        table[0x00] = new OpcodeMetadata("BRK", AddressingMode.Immediate, 1, 7, false);
        table[0x40] = new OpcodeMetadata("RTI", AddressingMode.Implied, 1, 6, false);

        // AND
        table[0x29] = new OpcodeMetadata("AND", AddressingMode.Immediate, 2, 2, false);
        table[0x25] = new OpcodeMetadata("AND", AddressingMode.ZeroPage, 2, 3, false);
        table[0x35] = new OpcodeMetadata("AND", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x2D] = new OpcodeMetadata("AND", AddressingMode.Absolute, 3, 4, false);
        table[0x3D] = new OpcodeMetadata("AND", AddressingMode.AbsoluteX, 3, 4, true);
        table[0x39] = new OpcodeMetadata("AND", AddressingMode.AbsoluteY, 3, 4, true);
        table[0x21] = new OpcodeMetadata("AND", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0x31] = new OpcodeMetadata("AND", AddressingMode.IndexedIndirectY, 2, 5, true);
        
        // ORA
        table[0x09] = new OpcodeMetadata("ORA", AddressingMode.Immediate, 2, 2, false);
        table[0x05] = new OpcodeMetadata("ORA", AddressingMode.ZeroPage, 2, 3, false);
        table[0x15] = new OpcodeMetadata("ORA", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x0D] = new OpcodeMetadata("ORA", AddressingMode.Absolute, 3, 4, false);
        table[0x1D] = new OpcodeMetadata("ORA", AddressingMode.AbsoluteX, 3, 4, true);
        table[0x19] = new OpcodeMetadata("ORA", AddressingMode.AbsoluteY, 3, 4, true);
        table[0x01] = new OpcodeMetadata("ORA", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0x11] = new OpcodeMetadata("ORA", AddressingMode.IndexedIndirectY, 2, 5, true);
        
        // EOR
        table[0x49] = new OpcodeMetadata("EOR", AddressingMode.Immediate, 2, 2, false);
        table[0x45] = new OpcodeMetadata("EOR", AddressingMode.ZeroPage, 2, 3, false);
        table[0x55] = new OpcodeMetadata("EOR", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x4D] = new OpcodeMetadata("EOR", AddressingMode.Absolute, 3, 4, false);
        table[0x5D] = new OpcodeMetadata("EOR", AddressingMode.AbsoluteX, 3, 4, true);
        table[0x59] = new OpcodeMetadata("EOR", AddressingMode.AbsoluteY, 3, 4, true);
        table[0x41] = new OpcodeMetadata("EOR", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0x51] = new OpcodeMetadata("EOR", AddressingMode.IndexedIndirectY, 2, 5, true);
        
        // BIT
        table[0x24] = new OpcodeMetadata("BIT", AddressingMode.ZeroPage, 2, 3, false);
        table[0x2C] = new OpcodeMetadata("BIT", AddressingMode.Absolute, 3, 4, false);
        
        // INC
        table[0xE6] = new OpcodeMetadata("INC", AddressingMode.ZeroPage, 2, 5, false);
        table[0xF6] = new OpcodeMetadata("INC", AddressingMode.ZeroPageX, 2, 6, false);
        table[0xEE] = new OpcodeMetadata("INC", AddressingMode.Absolute, 3, 6, false);
        table[0xFE] = new OpcodeMetadata("INC", AddressingMode.AbsoluteX, 3, 7, false);
        
        // DEC
        table[0xC6] = new OpcodeMetadata("DEC", AddressingMode.ZeroPage, 2, 5, false);
        table[0xD6] = new OpcodeMetadata("DEC", AddressingMode.ZeroPageX, 2, 6, false);
        table[0xCE] = new OpcodeMetadata("DEC", AddressingMode.Absolute, 3, 6, false);
        table[0xDE] = new OpcodeMetadata("DEC", AddressingMode.AbsoluteX, 3, 7, false);
        
        // ASL
        table[0x0A] = new OpcodeMetadata("ASL", AddressingMode.Accumulator, 1, 2, false);
        table[0x06] = new OpcodeMetadata("ASL", AddressingMode.ZeroPage, 2, 5, false);
        table[0x16] = new OpcodeMetadata("ASL", AddressingMode.ZeroPageX, 2, 6, false);
        table[0x0E] = new OpcodeMetadata("ASL", AddressingMode.Absolute, 3, 6, false);
        table[0x1E] = new OpcodeMetadata("ASL", AddressingMode.AbsoluteX, 3, 7, false);
        
        // LSR
        table[0x4A] = new OpcodeMetadata("LSR", AddressingMode.Accumulator, 1, 2, false);
        table[0x46] = new OpcodeMetadata("LSR", AddressingMode.ZeroPage, 2, 5, false);
        table[0x56] = new OpcodeMetadata("LSR", AddressingMode.ZeroPageX, 2, 6, false);
        table[0x4E] = new OpcodeMetadata("LSR", AddressingMode.Absolute, 3, 6, false);
        table[0x5E] = new OpcodeMetadata("LSR", AddressingMode.AbsoluteX, 3, 7, false);
        
        // ROL
        table[0x2A] = new OpcodeMetadata("ROL", AddressingMode.Accumulator, 1, 2, false);
        table[0x26] = new OpcodeMetadata("ROL", AddressingMode.ZeroPage, 2, 5, false);
        table[0x36] = new OpcodeMetadata("ROL", AddressingMode.ZeroPageX, 2, 6, false);
        table[0x2E] = new OpcodeMetadata("ROL", AddressingMode.Absolute, 3, 6, false);
        table[0x3E] = new OpcodeMetadata("ROL", AddressingMode.AbsoluteX, 3, 7, false);
        
        // ROR
        table[0x6A] = new OpcodeMetadata("ROR", AddressingMode.Accumulator, 1, 2, false);
        table[0x66] = new OpcodeMetadata("ROR", AddressingMode.ZeroPage, 2, 5, false);
        table[0x76] = new OpcodeMetadata("ROR", AddressingMode.ZeroPageX, 2, 6, false);
        table[0x6E] = new OpcodeMetadata("ROR", AddressingMode.Absolute, 3, 6, false);
        table[0x7E] = new OpcodeMetadata("ROR", AddressingMode.AbsoluteX, 3, 7, false);
        
        // ADC
        table[0x69] = new OpcodeMetadata("ADC", AddressingMode.Immediate, 2, 2, false);
        table[0x65] = new OpcodeMetadata("ADC", AddressingMode.ZeroPage, 2, 3, false);
        table[0x75] = new OpcodeMetadata("ADC", AddressingMode.ZeroPageX, 2, 4, false);
        table[0x6D] = new OpcodeMetadata("ADC", AddressingMode.Absolute, 3, 4, false);
        table[0x7D] = new OpcodeMetadata("ADC", AddressingMode.AbsoluteX, 3, 4, true);
        table[0x79] = new OpcodeMetadata("ADC", AddressingMode.AbsoluteY, 3, 4, true);
        table[0x61] = new OpcodeMetadata("ADC", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0x71] = new OpcodeMetadata("ADC", AddressingMode.IndexedIndirectY, 5, 2, true);
        
        // SBC
        table[0xE9] = new OpcodeMetadata("SBC", AddressingMode.Immediate, 2, 2, false);
        table[0xE5] = new OpcodeMetadata("SBC", AddressingMode.ZeroPage, 3, 2, false);
        table[0xF5] = new OpcodeMetadata("SBC", AddressingMode.ZeroPageX, 2, 4, false);
        table[0xED] = new OpcodeMetadata("SBC", AddressingMode.Absolute, 3, 4, false);
        table[0xFD] = new OpcodeMetadata("SBC", AddressingMode.AbsoluteX, 3, 4, true);
        table[0xF9] = new OpcodeMetadata("SBC", AddressingMode.AbsoluteY, 3, 4, true);
        table[0xE1] = new OpcodeMetadata("SBC", AddressingMode.IndexedIndirectX, 2, 6, false);
        table[0xF1] = new OpcodeMetadata("SBC", AddressingMode.IndexedIndirectY, 2, 5, true);
        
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
            case 0xC0 or 0xC4 or 0xCC:
                ExecuteCpy(address);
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
            case 0xAA:
                ExecuteTax();
                break;
            case 0x8A:
                ExecuteTxa();
                break;
            case 0xA8:
                ExecuteTay();
                break;
            case 0x98:
                ExecuteTya();
                break;
            case 0xBA:
                ExecuteTsx();
                break;
            case 0x9A:
                ExecuteTxs();
                break;
            case 0xEA: // NOP
                return 0;
            case 0x48:
                ExecutePha();
                break;
            case 0x68:
                ExecutePla();
                break;
            case 0x08:
                ExecutePhp();
                break;
            case 0x28:
                ExecutePlp();
                break;
            case 0x18:
                ExecuteClc();
                break;
            case 0x38:
                ExecuteSec();
                break;
            case 0x58:
                ExecuteCli();
                break;
            case 0x78:
                ExecuteSei();
                break;
            case 0xB8:
                ExecuteClv();
                break;
            case 0xD8:
                ExecuteCld();
                break;
            case 0xF8:
                ExecuteSed();
                break;
            case 0x90:
                cycles = ExecuteBcc(address, pageCrossed);
                break;
            case 0xB0:
                cycles = ExecuteBcs(address, pageCrossed);
                break;
            case 0x10:
                cycles = ExecuteBpl(address, pageCrossed);
                break;
            case 0x30:
                cycles = ExecuteBmi(address, pageCrossed);
                break;
            case 0x50:
                cycles = ExecuteBvc(address, pageCrossed);
                break;
            case 0x70:
                cycles = ExecuteBvs(address, pageCrossed);
                break;
            case 0x00:
                ExecuteBrk();
                break;
            case 0x40:
                ExecuteRti();
                break;
            case 0x29 or 0x25 or 0x35 or 0x2D or 0x3D or 0x39 or 0x21 or 0x31:
                ExecuteAnd(address);
                break;
            case 0x09 or 0x05 or 0x15 or 0x0D or 0x1D or 0x19 or 0x01 or 0x11:
                ExecuteOra(address);
                break;
            case 0x49 or 0x45 or 0x55 or 0x4D or 0x5D or 0x59 or 0x59 or 0x41 or 0x51:
                ExecuteEor(address);
                break;
            case 0x24 or 0x2C:
                ExecuteBit(address);
                break;
            case 0xE6 or 0xF6 or 0xEE or 0xFE:
                ExecuteInc(address);
                break;
            case 0xC6 or 0xD6 or 0xCE or 0xDE:
                ExecuteDec(address);
                break;
            case 0x0A:
                ExecuteAsl(AddressingMode.Accumulator, address);
                break;
            case 0x06 or 0x16 or 0x0E or 0x1E:
                ExecuteAsl(0, address);
                break;
            case 0x4A:
                ExecuteLsr(AddressingMode.Accumulator, address);
                break;
            case 0x46 or 0x56 or 0x4E or 0x5E:
                ExecuteLsr(0, address);
                break;
            case 0x2A:
                ExecuteRol(AddressingMode.Accumulator, address);
                break;
            case 0x26 or 0x36 or 0x2E or 0x3E:
                ExecuteRol(0, address);
                break;
            case 0x6A:
                ExecuteRor(AddressingMode.Accumulator, address);
                break;
            case 0x66 or 0x76 or 0x6E or 0x7E:
                ExecuteRor(0, address);
                break;
            case 0x69 or 0x65 or 0x75 or 0x6D or 0x7D or 0x79 or 0x61 or 0x71:
                ExecuteAdc(address);
                break;
            case 0xE9 or 0xE5 or 0xF5 or 0xED or 0xFD or 0xF9 or 0xE1 or 0xF1:
                ExecuteSbc(address);
                break;
            default:
                throw new NotImplementedException($"Opcode 0x{opcode:X2} not implemented yet.");
        }
        
        return cycles;
    }
}
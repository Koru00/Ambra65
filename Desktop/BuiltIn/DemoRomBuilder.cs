using Core.Bus;

namespace Desktop.BuiltIn;

public static class DemoRomBuilder {
    public static byte[] BuildWelcomeRom() {
        // Pre assemble program
        ReadOnlySpan<byte> program = [
            0xA9, 0x00, // LDA #$00
            0x85, 0x00, // STA $00
            0x85, 0x02, // STA $02
            0xA9, 0xAA, // LDA #$AA
            0x85, 0x01, // STA $01
            0xA2, 0x00, // LDX #$00
            0x9D, 0x00, 0xA0, // STA $A000,X
            0xE8, // INX
            0xD0, 0xFA, // BNE $E00C
            0xAD, 0x02, 0xD0, // LDA $D002
            0xC5, 0x00, // CMP $00
            0xF0, 0xF9, // BEQ $E012
            0x85, 0x00, // STA $00
            0xAA, // TAX
            0xA9, 0xFF, // LDA #$FF
            0x9D, 0x00, 0xA2, // STA $A200,X
            0xCA, // DEX
            0xA9, 0x00, // LDA #$00
            0x9D, 0x00, 0xA2, // STA $A200
            0xA5, 0x02, // LDA $02
            0xF0, 0x09, // BEQ $E034
            0xC6, 0x02, // DEC $02
            0xD0, 0x05, // BNE $E034
            0xA9, 0x00, // LDA #$00
            0x8D, 0x04, 0xD0, // STA $D004
            0xAD, 0x00, 0xD0, // LDA $D000
            0xF0, 0x14, // BEQ $E04D
            0xAD, 0x01, 0xD0, // LDA $D001
            0x85, 0x01, // STA $01
            0x8D, 0x04, 0xD0, // STA $D004
            0xA2, 0x06, // LDX #$06
            0x86, 0x02, // STX $02
            0xA2, 0x00, // LDX #$00
            0x9D, 0x00, 0xA0, // STA $A000,X
            0xE8, // INX
            0xD0, 0xFA, // BNE $E047
            0x4C, 0x12, 0xE0, // JMP $E012
        ];
        
        byte[] rom = new byte[MemoryMap.RomSize];
        program.CopyTo(rom);
        int resetOffset = MemoryMap.ResetVector - MemoryMap.RomStart;
        rom[resetOffset] = (byte)(MemoryMap.RomStart & 0xFF);
        rom[resetOffset + 1] = (byte)(MemoryMap.RomStart >> 8);

        return rom;
    }
}
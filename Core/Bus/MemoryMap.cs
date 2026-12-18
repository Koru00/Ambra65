using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Bus
{
    public static class MemoryMap
    {
        // Sizes
        public const int RamSize = 0xD000;
        public const int VramSize = 6144;
        public const int RomSize = 0x2000;

        // Region addresses
        public const ushort ZeroPageStart = 0x0000;
        public const ushort StackBase = 0x0100;
        public const ushort UserRamStart = 0x0200;
        public const ushort VramStart = 0xA000;
        public const ushort MmioStart = 0xD000;
        public const ushort RomStart = 0xE000;

        // MMIO registers
        public const ushort KeyStatusRegister = 0xD000;
        public const ushort KeyDataRegister = 0xD001;
        public const ushort FrameTickRegister = 0xD002;
        public const ushort RngRegister = 0xD003;
        public const ushort BeepFreqRegister = 0xD004;
        public const ushort SerialData = 0xD005;
        public const ushort SerialStatus = 0xD006;
        
        // 6502 Vectors
        public const ushort NmiVector = 0xFFFA;
        public const ushort ResetVector = 0xFFFC;
        public const ushort IrqVector = 0xFFFE;
    }
}

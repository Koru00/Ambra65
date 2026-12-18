using System;
using System.Collections.Generic;
using System.Text;
using Core.Devices;
using Microsoft.VisualBasic;

namespace Core.Bus
{
    public sealed class SystemBus(KeyboardDevice keyword, AudioDevice audio, SerialPort serialPort, int? rngSeed = null)
        : IBus {
        private readonly byte[] _ram = new byte[MemoryMap.RamSize];
        private readonly byte[] _rom = new byte[MemoryMap.RomSize];
        private readonly KeyboardDevice _keyword = keyword;
        private readonly AudioDevice _audio = audio;
        private readonly SerialPort _serialPort = serialPort;
        private readonly Random _rng = rngSeed.HasValue ? new Random(rngSeed.Value) : new Random();
        
        public byte FrameTick { get; set; }
        public ReadOnlySpan<byte> VramSpan => _ram.AsSpan(MemoryMap.VramStart, MemoryMap.VramSize);

        public void ClearRam() {
            _ram.AsSpan().Clear();
        }

        public void LoadRom(ReadOnlySpan<byte> romData) {
            if (romData.Length > MemoryMap.RomSize) {
                throw new ArgumentException();
            }
            
            _rom.AsSpan().Clear();
            romData.CopyTo(_rom);
        }

        public byte Read(ushort address) => address switch
        {
            < MemoryMap.MmioStart => _ram[address],
            MemoryMap.KeyStatusRegister => _keyword.HasPendingKey() ? (byte)1 : (byte)0,
            MemoryMap.KeyDataRegister => _keyword.DequeueKey(),
            MemoryMap.FrameTickRegister => FrameTick,
            MemoryMap.RngRegister => (byte)_rng.Next(256),
            MemoryMap.BeepFreqRegister => _audio.FrequencyRegister,
            MemoryMap.SerialData => _serialPort.ReadRx(),
            MemoryMap.SerialStatus => (byte) _serialPort.Status,
            >= MemoryMap.RomStart => _rom[address - MemoryMap.RomStart],
            _ => 0x00
        };

        public ushort ReadWord(ushort address) {
            ushort lsb = Read(address);
            ushort msb = Read((ushort)(address + 1));
            return (ushort)(msb << 8 | lsb);
        }

        public byte Peek(ushort address) => address switch
        {
            < MemoryMap.MmioStart => _ram[address],
            MemoryMap.KeyStatusRegister => _keyword.HasPendingKey() ? (byte)1 : (byte)0,
            MemoryMap.KeyDataRegister => _keyword.PeekKey(),
            MemoryMap.FrameTickRegister => FrameTick,
            MemoryMap.RngRegister => 0,
            MemoryMap.BeepFreqRegister => _audio.FrequencyRegister,
            MemoryMap.SerialData => 0,
            MemoryMap.SerialStatus => (byte) _serialPort.Status,
            >= MemoryMap.RomStart => _rom[address - MemoryMap.RomStart],
            _ => 0x00
        };

        public void Write(ushort address, byte value) {
            switch (address) {
                case < MemoryMap.MmioStart:
                    _ram[address] = value;
                    break;
                case MemoryMap.BeepFreqRegister:
                    _audio.FrequencyRegister = value;
                    break;
                case MemoryMap.SerialData:
                    _serialPort.WriteTx(value);
                    break;
            }
        }
    }
}

namespace Core.Cpu;

public readonly record struct OpcodeMetadata(string Mnemonic, AddressingMode Mode, byte BaseCycles, byte ByteLength, bool CheckPageCross);
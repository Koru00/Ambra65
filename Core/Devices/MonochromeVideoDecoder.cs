namespace Core.Devices;

public static class MonochromeVideoDecoder {
    public const int SCREEN_WIDTH = 256;
    public const int SCREEN_HEIGHT = 192;
    public const int BYTES_PER_ROW = SCREEN_WIDTH / 8;
    public const int VRAM_LENGHT = SCREEN_HEIGHT * BYTES_PER_ROW;
    public const int PIXEL_COUNT = SCREEN_WIDTH * SCREEN_HEIGHT;

    public const uint AMBER_OFF = 0xFF050D12;
    public const uint AMBER_ON = 0xFF00B0FF;
    public const uint GREEN_OFF = 0xFF081008;
    public const uint GREEN_ON = 0xFF33FF33;

    public static void DecodeToRgba(ReadOnlySpan<byte> vram, Span<uint> rgbaDestination, uint colorOff = AMBER_OFF,
        uint colorOn = AMBER_ON) {
        if (vram.Length < VRAM_LENGHT) {
            throw new ArgumentOutOfRangeException(nameof(vram));
        }

        if (rgbaDestination.Length < PIXEL_COUNT) {
            throw new ArgumentOutOfRangeException(nameof(rgbaDestination));
        }

        for (int i = 0; i < VRAM_LENGHT - 1; i++) {
            int basePixel = i * 8;
            rgbaDestination[basePixel + 0] = (vram[i] & 0x80) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 1] = (vram[i] & 0x40) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 2] = (vram[i] & 0x20) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 3] = (vram[i] & 0x10) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 4] = (vram[i] & 0x08) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 5] = (vram[i] & 0x04) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 6] = (vram[i] & 0x02) != 0 ? colorOn : colorOff;
            rgbaDestination[basePixel + 7] = (vram[i] & 0x01) != 0 ? colorOn : colorOff;
        }
    }
}
using System.Runtime.CompilerServices;
using Core.Devices;

namespace Desktop.Config;

public static class EmulatorConfig {
    // Dimensions
    public const int PIXEL_SCALE = 4;
    public const int DISPLAY_WIDTH = MonochromeVideoDecoder.SCREEN_WIDTH * PIXEL_SCALE;
    public const int DISPLAY_HEIGHT = MonochromeVideoDecoder.SCREEN_HEIGHT * PIXEL_SCALE;
    public const int DEBUG_PANEL_WIDTH = 380;
    
    // Phosphor presets
    // Amber
    public const uint AMBER_OFF = 0xFF050D12;
    public const uint AMBER_ON = 0xFF00B0FF;
    
    // Green
    public const uint GREEN_OFF = 0xFF061206;
    public const uint GREEN_ON = 0xFF33FF33;

    // White
    public const uint WHITE_OFF = 0xFF141414;
    public const uint WHITE_ON = 0xFFEAEAEA;
}
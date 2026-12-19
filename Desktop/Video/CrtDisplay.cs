using System.Numerics;
using Core.Devices;
using Core.Machine;
using Desktop.Config;
using Raylib_cs;

namespace Desktop.Video;

public sealed class CrtDisplay : IDisposable {
    private readonly uint[] _pixelBuffer = new uint[MonochromeVideoDecoder.PIXEL_COUNT];
    private Texture2D _texture;
    private int _paletteIndex;
    public bool EnableScanLines { get; set; } = false;
    
    private readonly Rectangle _sourceRec = new(0, 0, MonochromeVideoDecoder.SCREEN_WIDTH, -MonochromeVideoDecoder.SCREEN_HEIGHT);

    public void Initialize() {
        Image image = Raylib.GenImageColor(256, 192, Color.Black);
        image.Format = PixelFormat.UncompressedR8G8B8A8;
        _texture = Raylib.LoadTextureFromImage(image);
        Raylib.UnloadImage(image);
        Raylib.SetTextureFilter(_texture, TextureFilter.Point);
    }

    public void CyclePalette() {
        _paletteIndex = (_paletteIndex + 1) % 3;
    }

    public void UpdateFromMachine(AmbraMachine machine) {
        // The defult is amber palette
        uint colorOff = MonochromeVideoDecoder.AMBER_OFF;
        uint colorOn = MonochromeVideoDecoder.AMBER_ON;
        switch (_paletteIndex) {
            case 1:
                colorOff = EmulatorConfig.GREEN_OFF;
                colorOn = EmulatorConfig.GREEN_ON;
                break;
            case 2:
                colorOff = EmulatorConfig.WHITE_OFF;
                colorOn = EmulatorConfig.WHITE_ON;
                break;
        }
        
        machine.RenderVideo(_pixelBuffer, colorOff, colorOn);
        Raylib.UpdateTexture(_texture, _pixelBuffer);
    }

    public void Draw(int offsetX, int offsetY) {
        float scaleX = (float)Raylib.GetScreenWidth() / MonochromeVideoDecoder.SCREEN_WIDTH;
        float scaleY = (float)Raylib.GetScreenHeight() / MonochromeVideoDecoder.SCREEN_HEIGHT;
        float scale = (scaleX < scaleY) ? scaleX : scaleY;

        float scaledWidth = MonochromeVideoDecoder.SCREEN_WIDTH * scale;
        float scaledHeight = MonochromeVideoDecoder.SCREEN_HEIGHT * scale;
        Rectangle destRec = new(Raylib.GetScreenWidth() / 2.0f, Raylib.GetScreenHeight() / 2.0f, scaledWidth, scaledHeight);
        
        
        Raylib.DrawTexturePro(_texture, _sourceRec, destRec, new Vector2(destRec.Width / 2.0f, destRec.Height / 2.0f), 0f, Color.White);

        if (EnableScanLines) {
            throw new NotImplementedException();
        }
    }
    
    public void Dispose() {
        Raylib.UnloadTexture(_texture);
    }
}
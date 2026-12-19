using System.Net.Mime;
using System.Numerics;
using System.Text;
using Core.Devices;
using Core.Machine;
using Desktop.Audio;
using Desktop.BuiltIn;
using Desktop.Config;
using Desktop.Input;
using Desktop.Ui;
using Desktop.Video;
using Raylib_cs;

public static class DesktopProgram {
    public static void Main(string[] Args) {
        AmbraMachine machine = new AmbraMachine();
        if (Args.Length == 1) {
            if (!File.Exists(Args[0])) {
                Console.WriteLine("Specified file not found: " + Args[0]);
            }
            
            machine.LoadRom(File.ReadAllBytes(Args[0]));
        }
        else {
            machine.LoadRom(DemoRomBuilder.BuildWelcomeRom());
        }

        // Need to be called after loading the rom otherwise the PC will be in the wrong place
        machine.Reset();

        Action<byte> onByte = static b => {
            if (b != 0) {
                Console.Write((char)b);
            }
        };

        machine.AddSerialPortListener(onByte);
        
        CrtDisplay display = new CrtDisplay();
        KeyboardMapper keyboard = new KeyboardMapper();
        using BeepSynthesizer beep = new();
        DebugOverlay debug = new DebugOverlay();
        
        // Enable config flags for resizable window and vertical synchro
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow | ConfigFlags.VSyncHint);
        Raylib.InitWindow(EmulatorConfig.DISPLAY_WIDTH, EmulatorConfig.DISPLAY_HEIGHT, "AMBRA 65");
        Raylib.SetTargetFPS(60);
        Raylib.SetConfigFlags(ConfigFlags.ResizableWindow);
        Raylib.SetExitKey(KeyboardKey.Null);
        display.Initialize();
        
        
        Shader crtShader = Raylib.LoadShader(null, AppDomain.CurrentDomain.BaseDirectory + "Shaders\\crt.fs");
        int timeLoc = Raylib.GetShaderLocation(crtShader, "uTime");
        int resLoc = Raylib.GetShaderLocation(crtShader, "uResolution");
        Vector2 resolution = new(EmulatorConfig.DISPLAY_WIDTH, EmulatorConfig.DISPLAY_HEIGHT);
        Raylib.SetShaderValue(crtShader, resLoc, resolution, ShaderUniformDataType.Vec2);
        
        beep.Initialize();
    
        bool showDebugPanel = false;

        while (!Raylib.WindowShouldClose()) {
            float time = (float)Raylib.GetTime();
            Raylib.SetShaderValue(crtShader, timeLoc, time, ShaderUniformDataType.Float);
            
            keyboard.ProcessInput(machine, display, ref showDebugPanel);
            machine.RunFrame();
            display.UpdateFromMachine(machine);
            beep.Update(machine.GetSnapshot().AudioFrequencyHz);
        
            Raylib.BeginDrawing();
            Raylib.ClearBackground(Color.Black);
            
            Raylib.BeginShaderMode(crtShader);
            display.Draw(0, 0);
            Raylib.EndShaderMode();
            
            if (showDebugPanel) {
                debug.Draw(machine, 0, 0, EmulatorConfig.DEBUG_PANEL_WIDTH, EmulatorConfig.DISPLAY_HEIGHT);
            }
            
            // Read the serial port and write to the console
            
            
            Raylib.EndDrawing();
        }
    
        Raylib.UnloadShader(crtShader);
        Raylib.CloseWindow();
    }
}


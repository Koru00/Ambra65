using System.Numerics;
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
            machine.LoadRom(File.ReadAllBytes(Args[0]));
        }
        else {
            machine.LoadRom(DemoRomBuilder.BuildWelcomeRom());
        }
        
        // Need to be called after loading the rom otherwise the PC will be in the wrong place
        machine.Reset();
        
        CrtDisplay display = new CrtDisplay();
        KeyboardMapper keyboard = new KeyboardMapper();
        BeepSynthesizer beep = new BeepSynthesizer();
        DebugOverlay debug = new DebugOverlay();
        
        Raylib.SetTargetFPS(60);
        Raylib.InitWindow(EmulatorConfig.DISPLAY_WIDTH, EmulatorConfig.DISPLAY_HEIGHT, "AMBRA 65");
        display.Initialize();
        
        Shader crtShader = Raylib.LoadShader(null, "C:\\Projects\\04-Emulators-and-Consoles\\Ambra65\\Desktop\\bin\\Debug\\net10.0\\Shaders\\crt.fs");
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
            
            Raylib.EndDrawing();
        }
    
        Raylib.UnloadShader(crtShader);
        Raylib.CloseWindow();
    }
}


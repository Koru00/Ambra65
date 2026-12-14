using Core.Machine;
using Desktop.Video;
using Raylib_cs;

namespace Desktop.Input;

public sealed class KeyboardMapper {
    public void ProcessInput(AmbraMachine machine, CrtDisplay display, ref bool showDebugPanel) {
        // Emulator keys
        if (Raylib.IsKeyPressed(KeyboardKey.F1)) {
            showDebugPanel = !showDebugPanel;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F2)) {
            display.CyclePalette();
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F3)) {
            display.EnableScanLines = !display.EnableScanLines;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F5)) {
            machine.IsPaused = !machine.IsPaused;
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F6)) {
            if (machine.IsPaused) {
                machine.StepInstruction();
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.F9)) {
            if (Raylib.IsKeyPressed(KeyboardKey.LeftShift) || Raylib.IsKeyPressed(KeyboardKey.RightShift)) {
                machine.Reset(clearRam: true);
            }
            else {
                machine.Reset(clearRam: false);
            }
        }
        
        // Keys sent to the machine
        int codepoint;
        while ((codepoint = Raylib.GetCharPressed()) > 0) {
            if (codepoint is >= 32 and <= 126) {
                machine.SendKey((byte)codepoint);
            }
        }

        if (Raylib.IsKeyPressed(KeyboardKey.Enter)) {
            machine.SendKey((byte)0x0D); // CR
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Backspace)) {
            machine.SendKey((byte)0x08); // BS
        }
        
        if (Raylib.IsKeyPressed(KeyboardKey.Escape)) {
            machine.SendKey((byte)0x1B); // ESC
        }
    }
}
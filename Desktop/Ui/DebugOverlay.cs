using System.Reflection.PortableExecutable;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using Core.Cpu;
using Core.Machine;
using Raylib_cs;

namespace Desktop.Ui;

public sealed class DebugOverlay {
    private const int PADDING = 16;
    private const int HEADER_FONT_SIZE = 16;
    private const int BODY_FONT_SIZE = 15;
    private const int LINE_HEIGHT = 18;
    private const int SECTION_GAP = 14;
    
    private static readonly Color BackgroundColor = new Color(18, 18, 22, 255);
    private static readonly Color BorderColor = new Color(60, 60, 70, 255);
    private static readonly Color HeaderColor = new Color(230, 150, 0, 255);
    private static readonly Color TextColor = new Color(230, 230, 230, 255);
    private static readonly Color ActiveAmber = new Color(255, 176, 0, 255);
    private static readonly Color DimGray = new Color(95, 95, 95, 255);
    private static readonly Color HighlighRowColor = new Color(255, 176, 0, 40);

    public void Draw(AmbraMachine machine, int x, int y, int width, int height) {
        Raylib.DrawRectangle(x, y, width, height, BackgroundColor);
        Raylib.DrawLine(x, y, x, y + height, BorderColor);
        
        MachineSnapshot snap = machine.GetSnapshot();
        int leftX = x + PADDING;
        int cursorY = y + PADDING;
        
        DrawSectionHeader("Debug Overlay", leftX, ref cursorY);
        DrawMachineStatus(snap, leftX, ref cursorY);
        DrawCpuRegisters(snap.Cpu, leftX, ref cursorY);
        DrawCpuFlags(snap.Cpu.Flags, leftX, ref cursorY);
        DrawDisassembly(machine, snap.Cpu.Pc, x, width, ref cursorY);
        DrawZeroPageDump(machine, leftX, ref cursorY);
    }

    private void DrawSectionHeader(string title, int x, ref int cursorY) {
        Raylib.DrawText(title, x, cursorY, HEADER_FONT_SIZE, HeaderColor);
        cursorY += HEADER_FONT_SIZE + 6;
    }

    private void DrawMachineStatus(MachineSnapshot snap, int leftX, ref int cursorY) {
        if (!snap.IsPaused) {
            Raylib.DrawText("STATUS: RUNNING", leftX, cursorY, BODY_FONT_SIZE, ActiveAmber);
        }
        else {
            Raylib.DrawText("STATUS: PAUSED", leftX, cursorY, BODY_FONT_SIZE, Color.Red);
        }
        
        cursorY += LINE_HEIGHT;
        Raylib.DrawText($"FRAME: {snap.FrameCount}\tAUDIO: {snap.AudioFrequencyHz:F0} Hz", leftX, cursorY, BODY_FONT_SIZE, TextColor);
        cursorY += LINE_HEIGHT;
        Raylib.DrawText($"CYCLES: {snap.Cpu.TotalCycles}", leftX, cursorY, BODY_FONT_SIZE, TextColor);
        cursorY += LINE_HEIGHT + SECTION_GAP;
    }

    private void DrawCpuRegisters(CpuState cpu, int leftX, ref int cursorY) {
        int col1 = leftX;
        int col2 = leftX + 170;
        
        Raylib.DrawText($"PC: ${cpu.Pc:X4}", col1, cursorY, BODY_FONT_SIZE, TextColor);
        Raylib.DrawText($"SP: ${cpu.Sp:X2}", col2, cursorY, BODY_FONT_SIZE, TextColor);
        cursorY += LINE_HEIGHT;
        Raylib.DrawText($"A: ${cpu.A:X2} ({cpu.A})", col1, cursorY, BODY_FONT_SIZE, TextColor);
        Raylib.DrawText($"X: ${cpu.X:X2}\tY: ${cpu.Y:X2}", col2, cursorY, BODY_FONT_SIZE, TextColor);
        cursorY += LINE_HEIGHT + SECTION_GAP;
    }

    private static readonly (string label, CpuFlags flags)[] FlagDisplayOrder =
    [
        ("N", CpuFlags.Negative), ("V", CpuFlags.Overflow), ("-", CpuFlags.Unused),
        ("B", CpuFlags.Break), ("D", CpuFlags.DecimalMode), ("I", CpuFlags.InterruptDisable), ("Z", CpuFlags.Zero),
        ("C", CpuFlags.Carry)
    ];
    
    private void DrawCpuFlags(CpuFlags cpuFlags, int leftX, ref int cursorY) {
        int flagX = leftX;
        foreach ((string label, CpuFlags flags) in FlagDisplayOrder) {
            bool isSet = (cpuFlags & flags) != 0;
            Color color = isSet ? ActiveAmber : DimGray;
            Raylib.DrawText(label, flagX, cursorY, BODY_FONT_SIZE, color);
            flagX += 26;
        }
        
        cursorY += LINE_HEIGHT + SECTION_GAP;
    }

    private void DrawDisassembly(AmbraMachine machine, ushort pc, int panelX, int width, ref int cursorY) {
        var instructions = machine.DisassembleRange(pc, 14);
        for (int i = 0; i < instructions.Count; i++) {
            var intstr = instructions[i];
            // If 'i' is equal to 0 it means that this will be the next instruction executed by the CPU
            if (i == 0) {
                Raylib.DrawRectangle(panelX + 8, cursorY - 2, width - 16, LINE_HEIGHT, HighlighRowColor);
            }
            
            Raylib.DrawText($"> {intstr.Address:X4}: {intstr.Text}", panelX + PADDING, cursorY, BODY_FONT_SIZE, ActiveAmber);
            cursorY += LINE_HEIGHT;
        }
        
        cursorY += SECTION_GAP;
    }

    private void DrawZeroPageDump(AmbraMachine machine, int leftX, ref int cursorY) {
        
    }
}
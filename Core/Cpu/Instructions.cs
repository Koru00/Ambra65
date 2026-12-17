using Core.Bus;

namespace Core.Cpu;

public sealed partial class Cpu6502 {
    private void ExecuteLda(ushort address) {
        A = _bus.Read(address);
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteLdx(ushort address) {
        X = _bus.Read(address);
        UpdateZeroAndNegativeFlags(X);
    }

    private void ExecuteLdy(ushort address) {
        Y = _bus.Read(address);
        UpdateZeroAndNegativeFlags(Y);
    }

    private void ExecuteSta(ushort address) {
        _bus.Write(address, A);
    }

    private void ExecuteStx(ushort address) {
        _bus.Write(address, X);
    }

    private void ExecuteSty(ushort address) {
        _bus.Write(address, Y);
    }

    private void ExecuteInx() {
        X++;
        UpdateZeroAndNegativeFlags(X);
    }

    private void ExecuteIny() {
        Y++;
        UpdateZeroAndNegativeFlags(Y);
    }

    private void ExecuteDex() {
        X--;
        UpdateZeroAndNegativeFlags(X);
    }

    private void ExecuteDey() {
        Y--;
        UpdateZeroAndNegativeFlags(Y);
    }

    private void ExecuteCmp(ushort address) {
        Compare(A, address);
    }

    private void ExecuteCpx(ushort address) {
        Compare(X, address);
    }

    private void ExecuteCpy(ushort address) {
        Compare(Y, address);
    }

    private void Compare(byte registerValue, ushort address) {
        byte operand = _bus.Read(address);
        SetFlag(CpuFlags.Carry, registerValue >= operand);
        UpdateZeroAndNegativeFlags((byte)(registerValue - operand));
    }

    private int ExecuteBne(ushort address, bool pageCrossed) {
        return BranchIf(!GetFlag(CpuFlags.Zero), address, pageCrossed);
    }

    private int ExecuteBeq(ushort address, bool pageCrossed) {
        return BranchIf(GetFlag(CpuFlags.Zero), address, pageCrossed);
    }

    private int ExecuteBcc(ushort address, bool pageCrossed) {
        return BranchIf(!GetFlag(CpuFlags.Carry), address, pageCrossed);
    }

    private int ExecuteBcs(ushort address, bool pageCrossed) {
        return BranchIf(GetFlag(CpuFlags.Carry), address, pageCrossed);
    }

    private int ExecuteBpl(ushort address, bool pageCrossed) {
        return BranchIf(!GetFlag(CpuFlags.Negative), address, pageCrossed);
    }

    private int ExecuteBmi(ushort address, bool pageCrossed) {
        return BranchIf(GetFlag(CpuFlags.Negative), address, pageCrossed);
    }

    private int ExecuteBvc(ushort address, bool pageCrossed) {
        return BranchIf(!GetFlag(CpuFlags.Overflow), address, pageCrossed);
    }

    private int ExecuteBvs(ushort address, bool pageCrossed) {
        return BranchIf(GetFlag(CpuFlags.Overflow), address, pageCrossed);
    }
    
    private int BranchIf(bool condition, ushort targetAddress, bool pageCrossed) {
        if (!condition) {
            return 0;
        }

        Pc = targetAddress;
        return pageCrossed ? 2 : 1;
    }

    private void ExecuteJmp(ushort address) {
        Pc = address;
    }

    private void ExecuteJsr(ushort targetAddress) {
        PushWord((ushort)(Pc - 1));
        Pc = targetAddress;
    }

    private void ExecuteRts() {
        Pc = (ushort)(PopWord() + 1);
    }

    private void ExecuteTax() {
        X = A;
        UpdateZeroAndNegativeFlags(X);
    }

    private void ExecuteTay() {
        Y = A;
        UpdateZeroAndNegativeFlags(Y);
    }

    private void ExecuteTxa() {
        A = X;
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteTya() {
        A = Y;
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteTsx() {
        X = Sp;
        UpdateZeroAndNegativeFlags(X);
    }

    private void ExecuteTxs() {
        Sp = X;
    }

    private void ExecutePha() {
        PushByte(A);
    }

    private void ExecutePla() {
        A = PopByte();
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecutePhp() {
        PushByte((byte)(Flags | CpuFlags.Break | CpuFlags.Unused));
    }

    private void ExecutePlp() {
        Flags = (CpuFlags)((PopByte() & ~(byte)(CpuFlags.Break) | (byte)CpuFlags.Unused));
    }

    private void ExecuteClc() {
        SetFlag(CpuFlags.Carry, false);
    }

    private void ExecuteSec() {
        SetFlag(CpuFlags.Carry, true);
    }

    private void ExecuteCld() {
        SetFlag(CpuFlags.DecimalMode, false);
    }

    private void ExecuteSed() {
        SetFlag(CpuFlags.DecimalMode, true);
    }
    
    private void ExecuteCli() {
        SetFlag(CpuFlags.InterruptDisable, false);
    }

    private void ExecuteSei() {
        SetFlag(CpuFlags.InterruptDisable, true);
    }
    
    private void ExecuteClv() {
        SetFlag(CpuFlags.Overflow, false);
    }

    private void ExecuteBrk() {
        Pc++;
        PushWord(Pc);
        PushByte((byte)(Flags | CpuFlags.Break | CpuFlags.Unused));
        SetFlag(CpuFlags.InterruptDisable, true);
        Pc = _bus.ReadWord(MemoryMap.IrqVector);
    }

    private void ExecuteRti() {
        Flags = (CpuFlags)((PopByte() & ~(byte)CpuFlags.Break) | (byte)CpuFlags.Unused);
        Pc = PopWord();
    }

    private void ExecuteAnd(ushort address) {
        A &= _bus.Read(address);
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteOra(ushort address) {
        A |= _bus.Read(address);
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteEor(ushort address) {
        A ^= _bus.Read(address);
        UpdateZeroAndNegativeFlags(A);
    }

    private void ExecuteBit(ushort address) {
        byte operand = _bus.Read(address);
        SetFlag(CpuFlags.Zero, (A & operand) == 0);
        SetFlag(CpuFlags.Overflow, (operand & 0x40) != 0);
        SetFlag(CpuFlags.Negative, (operand & 0x80) != 0);
    }

    private void ExecuteInc(ushort address) {
        byte result = (byte)(_bus.Read(address) + 1);
        _bus.Write(address, result);
        UpdateZeroAndNegativeFlags(result);
    }

    private void ExecuteDec(ushort address) {
        byte result = (byte)(_bus.Read(address) - 1);
        _bus.Write(address, result);
        UpdateZeroAndNegativeFlags(result);
    }

    private void ExecuteAsl(AddressingMode mode, ushort address) {
        if (mode == AddressingMode.Accumulator) {
            SetFlag(CpuFlags.Carry, (A & 0x80) != 0);
            A = (byte)(A << 1);
            UpdateZeroAndNegativeFlags(A);
        }
        else {
            byte value = _bus.Read(address);
            SetFlag(CpuFlags.Carry, (value & 0x80) != 0);
            byte result = (byte)(value << 1);
            _bus.Write(address, result);
            UpdateZeroAndNegativeFlags(result);
        }
    }
    
    private void ExecuteLsr(AddressingMode mode, ushort address) {
        if (mode == AddressingMode.Accumulator) {
            SetFlag(CpuFlags.Carry, (A & 0x01) !=0);
            A = (byte)(A >> 1);
            UpdateZeroAndNegativeFlags(A);
        } else {
            byte val = _bus.Read(address);
            SetFlag(CpuFlags.Carry, (val & 0x01) != 0);
            byte result = (byte)(val >> 1);
            _bus.Write(address, result);
            UpdateZeroAndNegativeFlags(result);
        }
    }
    
    private void ExecuteRol(AddressingMode mode, ushort address) {
        byte oldCarry = GetFlag(CpuFlags.Carry) ? (byte)1 : (byte)0;
        if (mode == AddressingMode.Accumulator) {
            SetFlag(CpuFlags.Carry, (A & 0x80) !=0);
            A = (byte)((A << 1) | oldCarry);
            UpdateZeroAndNegativeFlags(A);
        } else {
            byte val = _bus.Read(address);
            SetFlag(CpuFlags.Carry, (val & 0x80) != 0);
            byte result = (byte)((val << 1) | oldCarry);
            _bus.Write(address, result);
            UpdateZeroAndNegativeFlags(result);
        }
    }
    
    private void ExecuteRor(AddressingMode mode, ushort address) {
        byte oldCarry = GetFlag(CpuFlags.Carry) ? (byte)0x80 : (byte)0;
        if (mode == AddressingMode.Accumulator) {
            SetFlag(CpuFlags.Carry, (A & 0x01) !=0);
            A = (byte)((A >> 1) | oldCarry);
            UpdateZeroAndNegativeFlags(A);
        } else {
            byte val = _bus.Read(address);
            SetFlag(CpuFlags.Carry, (val & 0x01) != 0);
            byte result = (byte)((val >> 1) | oldCarry);
            UpdateZeroAndNegativeFlags(result);
            _bus.Write(address, result);
        }
    }

    private void ExecuteAdc(ushort address) {
        if (!GetFlag(CpuFlags.DecimalMode)) {
            BinaryAdc(_bus.Read(address));
        }
        else {
            DecimalAdc(_bus.Read(address));
        }
    }

    private void ExecuteSbc(ushort address) {
        if (!GetFlag(CpuFlags.DecimalMode)) {
            BinaryAdc((byte)~_bus.Read(address));
        }
        else {
            DecimalSbc(_bus.Read(address));
        }
    }

    private void DecimalSbc(byte operand) {
        int carryIn = GetFlag(CpuFlags.Carry) ? 1 : 0;
        
        int binaryDiff = A - operand - (1 - carryIn);
        SetFlag(CpuFlags.Overflow, ((A ^ binaryDiff) & (A ^ operand) & 0x80) != 0);
        SetFlag(CpuFlags.Zero, (binaryDiff & 0xFF) == 0);
        SetFlag(CpuFlags.Negative, (binaryDiff & 0x80) != 0);
        
        int low = (A & 0x0F) - (operand & 0x0F) - (1 - carryIn);
        int borrow = 0;
        if (low < 0) {
            low -= 6;
            borrow = 1;
        }
        
        int high = (A >> 4) - (operand >> 4) - borrow;
        if (high < 0) {
            high -= 6;
            SetFlag(CpuFlags.Carry, false);
        }
        else {
            SetFlag(CpuFlags.Carry, true);
        }
        
        A = (byte)(((high & 0x0F) << 4) | (low & 0x0F));
    }
    
    private void BinaryAdc(byte operand) {
        int carryIn = GetFlag(CpuFlags.Carry) ? 1 : 0;
        int sum = A + operand + carryIn;
        byte result = (byte)sum;
        SetFlag(CpuFlags.Overflow, (~(A ^ operand) & (A ^ result) & 0x80) != 0);
        SetFlag(CpuFlags.Carry, sum > 0xFF);
        A = result;
        UpdateZeroAndNegativeFlags(A);
    }

    private void DecimalAdc(byte operand) {
        int carryIn = GetFlag(CpuFlags.Carry) ? 1 : 0;
        int binarySum = A + operand + carryIn;
        SetFlag(CpuFlags.Overflow, (~(A ^ operand) & (A ^ binarySum) & 0x80) != 0);
        
        int low = (A & 0x0F) + (operand & 0x0F) + carryIn;
        int nibbleCarry = 0;
        if (low > 9) {
            low += 6;
            nibbleCarry = 1;
        }
        
        int high = (A >> 4) + (operand >> 4) + nibbleCarry;
        if (high > 9) {
            high += 6;
            SetFlag(CpuFlags.Carry, true);
        }
        else {
            SetFlag(CpuFlags.Carry, false);
        }
        
        byte result = (byte)(((high & 0x0F) << 4) | (low & 0x0F));
        A = result;
        SetFlag(CpuFlags.Zero, result == 0);
        SetFlag(CpuFlags.Negative, (result & 0x80) != 0);
    }
}
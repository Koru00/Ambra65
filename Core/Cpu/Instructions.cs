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
}
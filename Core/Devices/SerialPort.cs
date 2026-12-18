using System.Collections.Concurrent;

namespace Core.Devices;

[Flags]
public enum SerialPortStatus : byte {
    None = 0,
    RxDataReady = 1 << 0,
    TxDataEmpty = 1 << 1,
    RxOverrun = 1 << 2,
    FramingError = 1 << 3,
    ParityError = 1 << 4,
    InterruptPending = 1 << 5,
}

public interface ISerialPort {
    void WriteTx(byte value);
    
    bool TryReadRx(out byte value);
    
    bool HasRxData { get; }
    bool IsTxReady { get; }
    
    event Action<byte> ByteTransmitted;

    void EnqueueRx(byte value);
    void EnqueueRx(ReadOnlySpan<byte> bytes);
    
    SerialPortStatus Status { get; }
}

public sealed class SerialPort : ISerialPort {
    private readonly ConcurrentQueue<byte> _rxFromHost = new();
    private readonly int _rxBufferCapacity;
    private SerialPortStatus _latchedErrors;
    
    public SerialPort(int rxBufferCapacity = 4096) {
        _rxBufferCapacity = rxBufferCapacity;
    }

    public SerialPortStatus Status {
        get {
            var status = SerialPortStatus.None;
            if (HasRxData) status |= SerialPortStatus.RxDataReady;
            if (IsTxReady) status |= SerialPortStatus.TxDataEmpty;
            status |= _latchedErrors;
            return status;
        }
    }
    
    public bool HasRxData => !_rxFromHost.IsEmpty;
    
    // For now, it will be always ready
    public bool IsTxReady => true;
    
    public event Action<byte>? ByteTransmitted;
    
    public void WriteTx(byte value) {
        ByteTransmitted?.Invoke(value);
    }

    public bool TryReadRx(out byte value) {
        bool ok = _rxFromHost.TryDequeue(out value);
        if (ok) {
            _latchedErrors &= ~SerialPortStatus.RxOverrun;
        }
        
        return ok;
    }

    public byte ReadRx() {
        if (!TryReadRx(out byte value)) {
            value = 0x00;
        }
            
        return value;
    }
    
    public void EnqueueRx(byte value) {
        if (_rxFromHost.Count > _rxBufferCapacity) {
            _latchedErrors |= SerialPortStatus.RxOverrun;
            return;
        }
        
        _rxFromHost.Enqueue(value);
    }

    public void EnqueueRx(ReadOnlySpan<byte> bytes) {
        foreach (byte b in bytes) {
            EnqueueRx(b);
        }
    }
}
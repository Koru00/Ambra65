using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Bus
{
    public interface IBus
    {
        byte Read(ushort address);
        ushort ReadWord(ushort address);
        byte Peek(ushort address);

        void Write(ushort address, byte value);

    }
}

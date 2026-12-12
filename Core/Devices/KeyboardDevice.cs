using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Devices
{
    public sealed class KeyboardDevice
    {
        private Queue<byte> m_queue = new Queue<byte>(16);

        public bool HasPendingKey()
        {
            return m_queue.Count > 0;
        }

        public void EnqueueKey(byte asciiCode)
        {
            if (m_queue.Count <= m_queue.Capacity)
            {
                m_queue.Enqueue(asciiCode);
            }
        }

        public byte DequeueKey()
        {
            if (!HasPendingKey())
            {
                return 0;
            }

            return m_queue.Dequeue();
        }

        public byte PeekKey()
        {
            if (!HasPendingKey())
            {
                return 0;
            }

            return m_queue.Peek();
        }

        public void Clear()
        {
            m_queue.Clear();
        }
    }
}

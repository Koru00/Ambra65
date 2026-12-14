using System;
using System.Collections.Generic;
using System.Text;

namespace Core.Devices
{
    public sealed class AudioDevice
    {
        public const float MinFrequencyHz = 110f;
        public const float MaxFrequencyHz = 2000f;
        public byte FrequencyRegister { get; set; }

        public bool IsMuted => FrequencyRegister == 0;

        public float GetFrequencyHz()
        {
            Console.WriteLine($"Reg: {FrequencyRegister}, Freq: {FrequencyRegister} Hz");
            if (IsMuted)
            {
                return 0f;
            }

            return MinFrequencyHz + (FrequencyRegister / 255f) * (MaxFrequencyHz - MinFrequencyHz);
        }

        public void Reset()
        {
            FrequencyRegister = 0;
        }
    }
}

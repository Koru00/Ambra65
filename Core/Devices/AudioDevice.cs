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
            if (IsMuted)
            {
                return 0f;
            }

            return (FrequencyRegister - 1) / (255 - 1) * (MaxFrequencyHz - MinFrequencyHz) + MinFrequencyHz;
        }

        public void Reset()
        {
            FrequencyRegister = 0;
        }
    }
}

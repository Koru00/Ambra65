using Core.Machine;
using Desktop.BuiltIn;

namespace Tests;

public class DesktopAudioTests
{
    [Test]
    public void DemoRomSetsAudioFrequencyWhenAKeyIsReceived()
    {
        AmbraMachine machine = new(rngSeed: 0);
        machine.LoadRom(DemoRomBuilder.BuildWelcomeRom());
        machine.Reset();
        machine.SendKey((byte)'A');

        for (int frame = 0; frame < 3 && machine.GetSnapshot().AudioRegister == 0; frame++)
        {
            machine.RunFrame();
        }

        MachineSnapshot snapshot = machine.GetSnapshot();
        Assert.That(snapshot.AudioRegister, Is.EqualTo((byte)'A'));
        Assert.That(snapshot.AudioFrequencyHz, Is.InRange(
            Core.Devices.AudioDevice.MinFrequencyHz,
            Core.Devices.AudioDevice.MaxFrequencyHz));
    }
}

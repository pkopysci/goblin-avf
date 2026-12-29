using goblin_tools.IrComs;

namespace GoblinHardware.Communication;

/// <summary>
/// Required features for any device that uses IR communications for control.
/// </summary>

public interface IIrDevice
{
    /// <summary>
    /// Sets the internal IR port used to send and receive data.
    /// </summary>
    /// <param name="port">The standard IR port control implementation.</param>
    void SetIrPort(IIrPort port);
}
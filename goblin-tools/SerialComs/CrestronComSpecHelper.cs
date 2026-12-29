using Crestron.SimplSharpPro;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace goblin_tools.SerialComs;

/// <summary>
/// Helper class for converting generic com spec values into the enums supported by the Crestron <see cref="ComPort"/> class."/>
/// </summary>
public static class CrestronComSpecHelper
{
    /// <summary>
    /// Convert a configuration baud rate argument to a CCD baud rate value.
    /// Writes a warning to the logging system if an unrecognized value is encountered.
    /// </summary>
    /// <param name="baudRate">The config-defined baud rate to convert.</param>
    /// <returns>the CCD baud rate value. Defaults to 9600 if unable to parse baudRate.</returns>
    public static ComPort.eComBaudRates GetBaudRate(int baudRate)
    {
        switch (baudRate)
        {
            case 300:
                return ComPort.eComBaudRates.ComspecBaudRate300;

            case 600:
                return ComPort.eComBaudRates.ComspecBaudRate600;

            case 1200:
                return ComPort.eComBaudRates.ComspecBaudRate1200;

            case 1800:
                return ComPort.eComBaudRates.ComspecBaudRate1800;

            case 2400:
                return ComPort.eComBaudRates.ComspecBaudRate2400;

            case 3600:
                return ComPort.eComBaudRates.ComspecBaudRate3600;

            case 4800:
                return ComPort.eComBaudRates.ComspecBaudRate4800;

            case 7200:
                return ComPort.eComBaudRates.ComspecBaudRate7200;

            case 14400:
                return ComPort.eComBaudRates.ComspecBaudRate14400;

            case 19200:
                return ComPort.eComBaudRates.ComspecBaudRate19200;

            case 28800:
                return ComPort.eComBaudRates.ComspecBaudRate28800;

            case 38400:
                return ComPort.eComBaudRates.ComspecBaudRate38400;

            case 57600:
                return ComPort.eComBaudRates.ComspecBaudRate57600;

            case 115200:
                return ComPort.eComBaudRates.ComspecBaudRate115200;

            case 9600:
                return ComPort.eComBaudRates.ComspecBaudRate9600;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetBaudRate()",
                    $"{baudRate} is an unsupported baud rate. Setting to 9600.");
                return ComPort.eComBaudRates.ComspecBaudRate9600;
        }
    }

    /// <summary>
    /// Convert a configuration data bits number to a CCD data bits definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The data bits number set in the configuration.</param>
    /// <returns>The CCD data bits equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComDataBits GetDataBits(int data)
    {
        switch (data)
        {
            case 7:
                return ComPort.eComDataBits.ComspecDataBits7;

            case 8:
                return ComPort.eComDataBits.ComspecDataBits8;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetDataBits()",
                    $"Undefined data bits encountered: {data}. setting to 8.");
                return ComPort.eComDataBits.ComspecDataBits8;
        }
    }

    /// <summary>
    /// Convert a configuration data bits number to a CCD stop bits definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The stop bits number set in the configuration.</param>
    /// <returns>The CCD stop bits equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComStopBits GetStopBits(int data)
    {
        switch (data)
        {
            case 1:
                return ComPort.eComStopBits.ComspecStopBits1;

            case 2:
                return ComPort.eComStopBits.ComspecStopBits2;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetStopBits()",
                    $"Unknown stop bit value: {data}, setting to 1.");
                return ComPort.eComStopBits.ComspecStopBits1;
        }
    }

    /// <summary>
    /// Convert a configuration Hardware Handshake argument to a CCD hardware handshake definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The Hardware Handshake argument set in the configuration.</param>
    /// <returns>The CCD Hardware Handshake equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComHardwareHandshakeType GetHwHandshake(string data)
    {
        switch (data.ToUpper())
        {
            case "NONE":
                return ComPort.eComHardwareHandshakeType.ComspecHardwareHandshakeNone;

            case "RTS":
                return ComPort.eComHardwareHandshakeType.ComspecHardwareHandshakeRTS;

            case "CTS":
                return ComPort.eComHardwareHandshakeType.ComspecHardwareHandshakeCTS;

            case "CTS/RTS":
                return ComPort.eComHardwareHandshakeType.ComspecHardwareHandshakeRTSCTS;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetHwHandshake()",
                    $"Unknown argument given: {data}, setting to None.");
                return ComPort.eComHardwareHandshakeType.ComspecHardwareHandshakeNone;
        }
    }

    /// <summary>
    /// Convert a configuration Software Handshake argument to a CCD software handshake definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The Software Handshake argument set in the configuration.</param>
    /// <returns>The CCD Software Handshake equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComSoftwareHandshakeType GetSwHandshake(string data)
    {
        switch (data.ToUpper())
        {
            case "NONE":
                return ComPort.eComSoftwareHandshakeType.ComspecSoftwareHandshakeNone;

            case "XON":
                return ComPort.eComSoftwareHandshakeType.ComspecSoftwareHandshakeXON;

            case "XONT":
                return ComPort.eComSoftwareHandshakeType.ComspecSoftwareHandshakeXONT;

            case "XONR":
                return ComPort.eComSoftwareHandshakeType.ComspecSoftwareHandshakeXONR;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetSwHandshake()",
                    $"Unknown argument given: {data}, setting to none.");
                return ComPort.eComSoftwareHandshakeType.ComspecSoftwareHandshakeNone;
        }
    }

    /// <summary>
    /// Convert a configuration parity argument to a CCD parity definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The parity argument set in the configuration.</param>
    /// <returns>The CCD parity equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComParityType GetParity(string data)
    {
        switch (data.ToUpper())
        {
            case "NONE":
                return ComPort.eComParityType.ComspecParityNone;

            case "EVEN":
                return ComPort.eComParityType.ComspecParityEven;

            case "ODD":
                return ComPort.eComParityType.ComspecParityOdd;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetParity()",
                    $"Unknown argument given: {data}, setting to None.");
                return ComPort.eComParityType.ComspecParityNone;
        }
    }

    /// <summary>
    /// Convert a configuration serial protocol argument to a CCD protocol definition.
    /// Writes an error to the logging system if an unrecognized argument is given.
    /// </summary>
    /// <param name="data">The serial protocol argument set in the configuration.</param>
    /// <returns>The CCD serial protocol equivalent to 'data', or NotSpecified if unable to parse.</returns>
    public static ComPort.eComProtocolType GetProtocol(string data)
    {
        switch (data.ToUpper())
        {
            case "RS232":
                return ComPort.eComProtocolType.ComspecProtocolRS232;

            case "RS422":
                return ComPort.eComProtocolType.ComspecProtocolRS422;

            case "RS485":
                return ComPort.eComProtocolType.ComspecProtocolRS485;

            default:
                Logger.Warn(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "CrestronComSpecHelper.GetProtocol()",
                    $"Unknown argument given: {data}, setting to RS-232.");
                return ComPort.eComProtocolType.ComspecProtocolRS232;
        }
    }
}
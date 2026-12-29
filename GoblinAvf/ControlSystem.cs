using Crestron.SimplSharp;
using Crestron.SimplSharpPro;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace GoblinAvf;

public class ControlSystem : CrestronControlSystem
{
    private readonly CrestronTextWriter _consoleWriter = new();
    
    public ControlSystem() {
        try
        {
            // todo
        }
        catch (Exception e)
        {
            ErrorLog.Error($"Error in the constructor: {e}");
        }
    }

    public override void InitializeSystem()
    {
        try
        {
            // todo
        }
        catch (Exception e)
        {
            ErrorLog.Error($"Error in InitializeSystem(): {e}");
        }
    }
}

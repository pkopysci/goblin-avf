using System.Collections.Concurrent;
using System.Reflection;
using Crestron.RAD.Common.Interfaces;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;

namespace goblin_tools.FileOps;

/// <summary>
/// Helper class used to load a Crestron Certified Driver from a DLL using reflection.
/// </summary>
public static class DriverLoader
{
    private static readonly ConcurrentDictionary<string, Type?> _typeCache = new();

    // lookup dictionary for GetTransportType()
    private static readonly Dictionary<string, string> TransportMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["TCP"] = nameof(ITcp),
        ["HTTP"] = nameof(IHttp),
        ["TELNET"] = nameof(ITelnet),
        ["REST"] = nameof(IRestable),
        ["SERIAL"] = nameof(ISerial),
        ["IR"] = nameof(IIr),
    };

    /// <summary>
    /// Return an instance of a Crestron Certified Driver.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="assemblyName">The full directory and file name with extension of the target assembly.</param>
    /// <param name="interfaceName">The CCD interface to search for in the driver dll.</param>
    /// <param name="transportName">The CCD transport type to search for in the driver dll.</param>
    /// <returns>The target T object, if found in the assembly, or T default if no matching driver is found.</returns>
    /// <exception cref="Exception">Will propagate exceptions from System.Reflection.</exception>
    public static T? LoadDriverInstance<T>(string assemblyName, string interfaceName, string transportName)
    {
        ArgumentException.ThrowIfNullOrEmpty(assemblyName, nameof(assemblyName));
        ArgumentException.ThrowIfNullOrEmpty(interfaceName, nameof(interfaceName));
        ArgumentException.ThrowIfNullOrEmpty(transportName, nameof(transportName));

        try
        {
            var dllPath = $"{DirectoryHelper.GetUserFolder()}/net8-plugins/{assemblyName}";
            
            Logger.Debug(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadDriverInstance()",
                $"Attempting to load driver from {dllPath}...");

            var cacheKey = $"{dllPath}|{interfaceName}|{transportName}";
            if (_typeCache.TryGetValue(cacheKey, out var cached))
            {
                return cached is not null ? (T?)cached.Assembly.CreateInstance(cached.FullName!) : default;
            }

            var dll = Assembly.LoadFrom(dllPath);
            foreach (var type in dll.GetTypes())
            {
                var interfaces = type.GetInterfaces();
                if (interfaces.Any(x => x.Name.Equals(interfaceName))
                    && interfaces.Any(x => x.Name.Equals(transportName)))
                {
                    _typeCache.TryAdd(cacheKey, type);
                    return type.FullName != null ? (T?)dll.CreateInstance(type.FullName) : default;
                }
            }
            _typeCache.TryAdd(cacheKey, null);
        }
        catch (Exception exception)
        {
            Logger.Error(LogServiceTypes.Common, LogDeviceTypes.NotApplicable, "DriverLoader.LoadDriverInstance()",
                exception);
        }

        return default;
    }

    /// <summary>
    /// Return an instance of a class based on the defined interface name.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="assemblyName">The full directory and file name with extension of the target assembly.</param>
    /// <param name="className">The class to search for in the assembly dll.</param>
    /// <param name="interfaceName">The interface to search for in the assembly dll.</param>
    /// <returns>The target T object, if found in the assembly, or T default if no matching driver is found.</returns>
    public static T? LoadClassByInterface<T>(string assemblyName, string className, string interfaceName)
    {
        ArgumentException.ThrowIfNullOrEmpty(assemblyName, nameof(assemblyName));
        ArgumentException.ThrowIfNullOrEmpty(interfaceName, nameof(interfaceName));

        T? device = default;
        try
        {
            var dllPath = $"{DirectoryHelper.GetUserFolder()}/net8-plugins/{assemblyName}";

            Logger.Debug(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName)",
                $"Attempting to load driver from {dllPath}...");

            var cacheKey = $"{dllPath}|{className}|{interfaceName}";
            if (_typeCache.TryGetValue(cacheKey, out var cached))
            {
                if (cached is not null)
                    device = cached.FullName != null ? (T?)cached.Assembly.CreateInstance(cached.FullName) : default;
                Logger.Debug(LogServiceTypes.Common, LogDeviceTypes.NotApplicable,
                    "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName)", "Done!");
                return device;
            }

            // Add event handler to resolve dependencies
            // This is only reached if the type has not already been cached. The delegate removal in finally is
            // OK even if this delegate is never assigned.
            AppDomain.CurrentDomain.AssemblyResolve += AssemblyResolver;

            var dll = Assembly.LoadFrom(dllPath);

            foreach (var type in dll.GetTypes())
            {
                if (!type.Name.Equals(className, StringComparison.InvariantCulture)) continue;
                if (!type.GetInterfaces()
                        .Any(x => x.Name.Equals(interfaceName, StringComparison.InvariantCulture))) continue;

                _typeCache.TryAdd(cacheKey, type);
                device = type.FullName != null ? (T?)dll.CreateInstance(type.FullName) : default;
                break;
            }
            _typeCache.TryAdd(cacheKey, null);

            Logger.Debug(LogServiceTypes.Common, LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName)", "Done!");
        }
        catch (Exception exception)
        {
            Logger.Error(LogServiceTypes.Common, LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName)", exception);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= AssemblyResolver;
        }

        return device;
    }

    /// <summary>
    /// Return an instance of a class based on the defined interface name. This version of the method allows for
    /// constructor arguments.
    /// </summary>
    /// <typeparam name="T">The expected return type.</typeparam>
    /// <param name="assemblyName">The full directory and file name with extension of the target assembly.</param>
    /// <param name="className">The class to search for in the assembly dll.</param>
    /// <param name="interfaceName">The interface to search for in the assembly dll.</param>
    /// <param name="constructorArgs">The constructor arguments to pass when creating the object.</param>
    /// <returns>The target T object, if found in the assembly, or T default if no matching driver is found.</returns>
    public static T? LoadClassByInterface<T>(string assemblyName, string className, string interfaceName,
        object[] constructorArgs)
    {
        ArgumentException.ThrowIfNullOrEmpty(assemblyName, nameof(assemblyName));
        ArgumentException.ThrowIfNullOrEmpty(interfaceName, nameof(interfaceName));

        T? device = default;
        try
        {
            var dllPath = $"{DirectoryHelper.GetUserFolder()}/net8-plugins/{assemblyName}";

            Logger.Debug(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName, constructorArgs)",
                $"Attempting to load driver from {dllPath}...");

            var cacheKey = $"{dllPath}|{className}|{interfaceName}";
            if (_typeCache.TryGetValue(cacheKey, out var cached))
            {
                if (cached is not null)
                {
                    var argTypes = new Type[constructorArgs.Length];
                    for (var i = 0; i < constructorArgs.Length; i++)
                        argTypes[i] = constructorArgs[i].GetType();
                    device = cached.FullName != null
                        ? (T?)cached.GetConstructor(argTypes)?.Invoke(constructorArgs)
                        : default;
                }
                Logger.Debug(
                    LogServiceTypes.Common,
                    LogDeviceTypes.NotApplicable,
                    "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName, constructorArgs)",
                    "Done!");
                return device;
            }

            // Add event handler to resolve dependencies
            AppDomain.CurrentDomain.AssemblyResolve += AssemblyResolver;

            var dll = Assembly.LoadFrom(dllPath);

            foreach (var type in dll.GetTypes())
            {
                if (!type.Name.Equals(className, StringComparison.InvariantCulture)) continue;
                if (!type.GetInterfaces()
                        .Any(x => x.Name.Equals(interfaceName, StringComparison.InvariantCulture))) continue;

                var argTypes = new Type[constructorArgs.Length];
                for (var i = 0; i < constructorArgs.Length; i++)
                    argTypes[i] = constructorArgs[i].GetType();

                _typeCache.TryAdd(cacheKey, type);
                device = type.FullName != null
                    ? (T?)type.GetConstructor(argTypes)?.Invoke(constructorArgs)
                    : default;
                break;
            }
            _typeCache.TryAdd(cacheKey, null);

            Logger.Debug(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName, constructorArgs)",
                "Done!");
        }
        catch (Exception exception)
        {
            Logger.Error(LogServiceTypes.Common, LogDeviceTypes.NotApplicable,
                "DriverLoader.LoadClassByInterface(assemblyName, className, interfaceName, constructorArgs)",
                exception);
        }
        finally
        {
            AppDomain.CurrentDomain.AssemblyResolve -= AssemblyResolver;
        }

        return device;
    }

    /// <summary>
    /// Resolved a configuration service tag to a Crestron Certified Driver transport interface type.
    /// Writes an error to the logging system if the lookup fails.
    /// </summary>
    /// <param name="connectionTag">The tag to evaluate. Cannot be null or empty.</param>
    /// <returns>The name of the CCD transport type, or the empty string if the give tag is not supported.</returns>
    public static string GetTransportType(string connectionTag)
    {
        if (string.IsNullOrWhiteSpace(connectionTag))
        {
            Logger.Error(
                LogServiceTypes.Common,
                LogDeviceTypes.NotApplicable,
                $"DriverLoader.GetTransportType()",
                $"GetTransportType() - {nameof(connectionTag)} cannot be null or empty/whitespace.");

            return string.Empty;
        }

        if (TransportMap.TryGetValue(connectionTag, out var type)) return type;

        Logger.Error(
            LogServiceTypes.Common,
            LogDeviceTypes.NotApplicable,
            $"DriverLoader.GetTransportType()",
            $"GetTransportType() - Unsupported transport in config: {connectionTag}");

        return string.Empty;
    }

    private static Assembly? AssemblyResolver(object? sender, ResolveEventArgs args)
    {
        var dependencyName = new AssemblyName(args.Name).Name;
        var dependencyPath = $"{DirectoryHelper.GetUserFolder()}/net8-plugins/{dependencyName}.dll";
        return File.Exists(dependencyPath) ? Assembly.LoadFrom(dependencyPath) : null;
    }
}
using System.Text;
using Crestron.SimplSharp;
using goblin_tools.FileOps;
using goblin_tools.Logging;
using goblin_tools.Logging.LoggingTypes;
using goblin_tools.NetComs;
using GoblinDomain;
using Renci.SshNet;

namespace GoblinConfig;

/// <summary>
/// Class for loading configuration data from a JSON file.
/// </summary>
/// <remarks>
/// Initializes a new instance of the <see cref="ConfigurationService"/> class.
/// </remarks>
/// <param name="programSlot">The program slot number to search for when loading configuration.</param>
public sealed class ConfigurationService(uint programSlot) : IDisposable
{
	private const string Root = "/user/net8-plugins/";
	private readonly Queue<DependencyData> _missingDependencies = [];
	private bool _disposed;
	private BasicFtpClient? _client;

	/// <inheritdoc />
	~ConfigurationService()
	{
		Dispose(false);
	}

	/// <summary>
	/// Gets the Domain hardware management service that was created from the configuration file.
	/// </summary>
	public IDomainService? Domain { get; private set; }

	/// <summary>
	/// Loads all dependency information and creates the Domain service, downloading any missing
	/// dependencies from the server defined in the configuration file.
	/// Returns <c>true</c> if the configuration was loaded and all local dependencies are present.
	/// Returns <c>false</c> on any failure, or when missing dependencies were downloaded and a
	/// program restart has been issued (services must not be initialized in that case).
	/// </summary>
	public async Task<bool> LoadConfigAsync(CancellationToken ct = default)
	{
		Logger.Notice(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(LoadConfigAsync),
			"Reading config file...");

		var configFormat = $"*slot{programSlot:D2}_config*";

		try
		{
			var configPath = Directory
				.GetFiles(DirectoryHelper.GetUserFolder(), configFormat)
				.FirstOrDefault(file => file.EndsWith(".json")) ?? string.Empty;

			if (configPath.Equals(string.Empty))
			{
				Logger.Error(
					LogServiceTypes.Configuration,
					LogDeviceTypes.NotApplicable,
					nameof(LoadConfigAsync),
					"No config file found.");
				return false;
			}

			Logger.Notice(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(LoadConfigAsync),
				$"Looking for configuration file {configPath}...");

			if (!TryLoadConfig(configPath)) return false;
			if (!TryFindMissingDependencies()) return false;

			Logger.Notice(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(LoadConfigAsync),
				$"{_missingDependencies.Count} dependencies missing.");

			if (_missingDependencies.Count == 0) return true;

			return await TryDownloadDependenciesAsync(ct);
		}
		catch (Exception ex)
		{
			Logger.Error(LogServiceTypes.Configuration, LogDeviceTypes.NotApplicable, nameof(LoadConfigAsync), ex);
			return false;
		}
	}

	/// <inheritdoc />
	public void Dispose()
	{
		Dispose(true);
		GC.SuppressFinalize(this);
	}

	private void CleanupClient()
	{
		if (_client == null) return;
		_client.Disconnect();
		_client.Dispose();
		_client = null;
	}

	private bool CreateClient()
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CreateClient),
				"Domain object not populated.");

			return false;
		}

		try
		{
			var keyPath = DirectoryHelper.NormalizePath(DirectoryHelper.GetUserFolder() + "/" + Domain.ServerInfo.Key);
			var key = new PrivateKeyFile(keyPath);

			_client = new BasicFtpClient(
				Domain.ServerInfo.Host,
				Domain.ServerInfo.User,
				key);

			_client.Connect();
			return true;
		}
		catch (Exception e)
		{
			Logger.Error(LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CreateClient),
				$"Failed to connect to server: {e.Message}");

			return false;
		}
	}

	private void CheckDependency(
		string fileName, 
		string remoteSubDir,
		string[] allFiles)
	{
		var data = new DependencyData()
		{
			Local = DirectoryHelper.NormalizePath(Root + fileName),
			Remote = Root + remoteSubDir + "/" + fileName
		};

		if (allFiles.Contains(data.Local))
		{
			return;
		}

		// Prevent duplicates
		foreach (var file in _missingDependencies)
		{
			if (file.Equals(data))
			{
				return;
			}
		}

		Logger.Notice(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(CheckDependency),
			$"Missing dependency {data.Local}");
		_missingDependencies.Enqueue(data);
	}

	private void CheckLogicLibrary(string[] allFiles)
	{
		var appService = Domain?.RoomInfo.Logic.AppServiceLibrary ?? string.Empty;
		if (string.IsNullOrEmpty(appService))
		{
			return;
		}

		Logger.Debug(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(CheckLogicLibrary),
			"Application plugin set in config. Getting dependency...");

		CheckDependency(appService, "services", allFiles);
	}

	private void CheckUiLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckLogicLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var ui in Domain.UserInterfaces)
		{
			if (!string.IsNullOrEmpty(ui.Sgd))
			{
				CheckDependency(ui.Sgd, "ui", allFiles);
			}

			if (!string.IsNullOrEmpty(ui.Library))
			{
				CheckDependency(ui.Library, "ui", allFiles);
			}
		}
	}

	private void CheckProjectorLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckProjectorLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var display in Domain.Displays)
		{
			if (string.IsNullOrEmpty(display.Connection.Driver))
			{
				continue;
			}

			CheckDependency(display.Connection.Driver, "displays", allFiles);
		}
	}

	private void CheckAvRouterLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckAvRouterLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var router in Domain.RoutingInfo.MatrixData)
		{
			if (string.IsNullOrEmpty(router.Connection.Driver))
			{
				continue;
			}

			CheckDependency(router.Connection.Driver, "avr", allFiles);
		}
	}

	private void CheckDspLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckDspLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var dsp in Domain.Dsps)
		{
			if (string.IsNullOrEmpty(dsp.Connection.Driver))
			{
				continue;
			}

			foreach (var dependency in dsp.Dependencies)
			{
				CheckDependency(dependency, "dsps", allFiles);
			}

			CheckDependency(dsp.Connection.Driver, "dsps", allFiles);
		}
	}

	private void CheckCableBoxLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckCableBoxLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var cableBox in Domain.CableBoxes)
		{
			if (string.IsNullOrEmpty(cableBox.Connection.Driver))
			{
				continue;
			}

			CheckDependency(cableBox.Connection.Driver, "cableboxes", allFiles);
		}
	}

	private void CheckLightingLibrary(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckLightingLibrary),
				"Domain data not populated.");
			return;
		}

		foreach (var controller in Domain.Lighting)
		{
			if (string.IsNullOrEmpty(controller.Connection.Driver))
			{
				continue;
			}

			CheckDependency(controller.Connection.Driver, "lighting", allFiles);
		}
	}

	private void CheckVideoWalls(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckVideoWalls),
				"Domain data not populated.");
			return;
		}

		foreach (var vidwall in Domain.VideoWalls)
		{
			if (string.IsNullOrEmpty(vidwall.Connection.Driver))
			{
				continue;
			}

			CheckDependency(vidwall.Connection.Driver, "videowalls", allFiles);
		}
	}

	private void CheckCameras(string[] allFiles)
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(CheckCameras),
				"Domain data not populated.");
			return;
		}

		foreach (var camera in Domain.Cameras)
		{
			if (string.IsNullOrEmpty(camera.Connection.Driver))
			{
				continue;
			}

			CheckDependency(camera.Connection.Driver, "cameras", allFiles);
		}
	}

	private bool TryFindMissingDependencies()
	{
		if (Domain == null)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(TryFindMissingDependencies),
				"Domain data not populated.");
			return false;
		}

		Logger.Notice(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(TryFindMissingDependencies),
			"Checking for missing dependencies...");

		try
		{
			// if root directory does not exist, create that directory.
			var normalizedRoot = DirectoryHelper.NormalizePath(Root);
			if (!Directory.Exists(normalizedRoot))
			{
				Directory.CreateDirectory(normalizedRoot);
			}

			// Format: /user/4s-plugins/[filename].[extension]
			var allFiles = Directory.GetFiles(normalizedRoot)
				.Where(file => !file.EndsWith("_config.json") && !file.Equals(Domain.ServerInfo.Key))
				.ToArray();

			CheckLogicLibrary(allFiles);
			CheckUiLibrary(allFiles);
			CheckProjectorLibrary(allFiles);
			CheckAvRouterLibrary(allFiles);
			CheckDspLibrary(allFiles);
			CheckCableBoxLibrary(allFiles);
			CheckLightingLibrary(allFiles);
			CheckVideoWalls(allFiles);
			CheckCameras(allFiles);
			return true;
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(TryFindMissingDependencies),
				ex.Message);
			return false;
		}
	}

	private bool TryLoadConfig(string configPath)
	{
		if (!string.IsNullOrEmpty(configPath))
		{
			try
			{
				var builder = new StringBuilder();
				using (StreamReader reader = new(configPath))
				{
					while (reader.ReadLine() is { } line)
					{
						builder.Append(line);
					}
				}

				Domain = DomainFactory.CreateDomainFromJson(builder.ToString());
				return true;
			}
			catch (Exception ex)
			{
				Logger.Error(
					LogServiceTypes.Configuration,
					LogDeviceTypes.NotApplicable,
					nameof(TryLoadConfig),
					ex.Message);
				return false;
			}
		}

		Logger.Error(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(TryLoadConfig),
			"Unable to locate configuration file.");

		return false;
	}

	private async Task<bool> TryDownloadDependenciesAsync(CancellationToken ct = default)
	{
		if (Domain?.ServerInfo == null
			|| string.IsNullOrEmpty(Domain.ServerInfo.Host)
			|| string.IsNullOrEmpty(Domain.ServerInfo.Key))
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(TryDownloadDependenciesAsync),
				"No manifest server information in config file. Cannot download dependencies.");

			return false;
		}

		Logger.Notice(
			LogServiceTypes.Configuration,
			LogDeviceTypes.NotApplicable,
			nameof(TryDownloadDependenciesAsync),
			"Downloading missing dependencies...");

		if (!CreateClient()) return false;

		try
		{
			while (_missingDependencies.Count > 0)
			{
				var dep = _missingDependencies.Dequeue();
				await _client!.DownloadFileAsync(dep.Remote, dep.Local, ct);
			}

			Logger.Notice(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(TryDownloadDependenciesAsync),
				"All dependencies downloaded. Restarting program...");

			CrestronConsole.SendControlSystemCommand("progreset -p:" + programSlot, out _);
			return false;
		}
		catch (Exception ex)
		{
			Logger.Error(
				LogServiceTypes.Configuration,
				LogDeviceTypes.NotApplicable,
				nameof(TryDownloadDependenciesAsync),
				$"Failed to download dependency: {ex.Message}");

			return false;
		}
		finally
		{
			CleanupClient();
		}
	}

	private void Dispose(bool disposing)
	{
		if (_disposed)
		{
			return;
		}

		if (disposing)
		{
			_client?.Dispose();
		}

		_disposed = true;
	}
}

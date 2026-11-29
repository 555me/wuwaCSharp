using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.RegularExpressions;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using UnrealEngine;

namespace CSharpScript.Launcher.Util;

public static class LauncherPackageStateLib
{
	private sealed class LauncherPackageState
	{
		public int SchemaVersion { get; set; } = 1;

		public Dictionary<string, LauncherTierPackageState> Tiers { get; set; } = new Dictionary<string, LauncherTierPackageState>();
	}

	private sealed class LauncherTierPackageState
	{
		public string PackageType { get; set; } = "";

		public string UpdatedAtUtc { get; set; } = "";
	}

	private const int SCHEMA_VERSION = 1;

	private const string STATE_DIRECTORY = "LauncherBridge";

	private const string STATE_FILE_NAME = "PackageState.json";

	public static EResUpdateType GetCommandLinePackageType()
	{
		Match match = Regex.Match(UKismetSystemLibrary.GetCommandLine(), "(?:^|\\s)-krpkg=(\\S+)", RegexOptions.IgnoreCase);
		if (!match.Success)
		{
			return EResUpdateType.NotSet;
		}
		string text = match.Groups[1].Value.Trim(new char[2] { '"', '\'' });
		string text2 = text.ToLowerInvariant();
		if (!(text2 == "max"))
		{
			if (text2 == "min")
			{
				return EResUpdateType.Min;
			}
			LauncherLog.Instance.Warn("GetCommandLinePackageType-无法识别的包体类型参数", ("krpkg", (object)text));
			return EResUpdateType.NotSet;
		}
		return EResUpdateType.Max;
	}

	public static EResUpdateType GetPcPackageType(ETier tier)
	{
		EResUpdateType eResUpdateType = ReadPackageType(tier);
		if (eResUpdateType != EResUpdateType.NotSet)
		{
			LauncherLog.Instance.Info($"Optional package 使用启动器状态文件中的包体类型: {eResUpdateType}", default(ReadOnlySpan<(string, object)>));
			return eResUpdateType;
		}
		eResUpdateType = GetCommandLinePackageType();
		if (eResUpdateType != EResUpdateType.NotSet)
		{
			LauncherLog.Instance.Info($"Optional package 使用启动器命令行兜底的包体类型: {eResUpdateType}", default(ReadOnlySpan<(string, object)>));
			return eResUpdateType;
		}
		LauncherLog.Instance.Info("Optional package 状态文件和命令行均无有效包体类型，使用精简包兜底", default(ReadOnlySpan<(string, object)>));
		return EResUpdateType.Min;
	}

	private static EResUpdateType ReadPackageType(ETier tier)
	{
		if (!IsValidTier(tier))
		{
			LauncherLog.Instance.Warn("Optional package 无有效资源档位，无法读取启动器包体状态", ("tier", (object)tier));
			return EResUpdateType.NotSet;
		}
		string statePath = GetStatePath();
		try
		{
			LauncherPackageState launcherPackageState = JsonSerializer.Deserialize<LauncherPackageState>(File.ReadAllText(statePath), new JsonSerializerOptions
			{
				PropertyNameCaseInsensitive = true
			});
			if (launcherPackageState == null || launcherPackageState.SchemaVersion != 1 || launcherPackageState.Tiers == null)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("path", statePath);
				buffer[1] = ("schemaVersion", launcherPackageState?.SchemaVersion);
				instance.Warn("Optional package 启动器包体状态格式或版本无效", buffer);
				return EResUpdateType.NotSet;
			}
			string text = LauncherDeviceTierLib.TierToLabel(tier);
			if (!launcherPackageState.Tiers.TryGetValue(text, out LauncherTierPackageState value) || value == null)
			{
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("path", statePath);
				buffer2[1] = ("tier", text);
				instance2.Warn("Optional package 启动器包体状态缺少当前档位记录", buffer2);
				return EResUpdateType.NotSet;
			}
			if (string.Equals(value.PackageType, "max", StringComparison.OrdinalIgnoreCase))
			{
				return EResUpdateType.Max;
			}
			if (string.Equals(value.PackageType, "min", StringComparison.OrdinalIgnoreCase))
			{
				return EResUpdateType.Min;
			}
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("path", statePath);
			buffer3[1] = ("tier", text);
			buffer3[2] = ("packageType", value.PackageType);
			instance3.Warn("Optional package 启动器包体状态中的包体类型无效", buffer3);
			return EResUpdateType.NotSet;
		}
		catch (Exception ex)
		{
			LauncherLog instance4 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer4 = default;
			buffer4[0] = ("path", statePath);
			buffer4[1] = ("tier", tier);
			buffer4[2] = ("error", ex.Message);
			instance4.Warn("Optional package 读取启动器包体状态失败，使用命令行兜底", buffer4);
			return EResUpdateType.NotSet;
		}
	}

	public static EResUpdateType GetSavedPackageType(ETier tier)
	{
		if (tier == ETier.None)
		{
			return LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.SelectedMaxOrMinPackType, EResUpdateType.NotSet);
		}
		if (!IsValidTier(tier))
		{
			return EResUpdateType.NotSet;
		}
		if (int.TryParse(LauncherStorageLib.Instance.GetDeviceSavedString(GetStorageKey(tier)), out var result) && (result == 1 || result == 2))
		{
			return (EResUpdateType)result;
		}
		ETier deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.ResourceQualityTier, ETier.None);
		EResUpdateType deviceSaved2 = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.SelectedMaxOrMinPackType, EResUpdateType.NotSet);
		if (deviceSaved == tier && (deviceSaved2 == EResUpdateType.Max || deviceSaved2 == EResUpdateType.Min))
		{
			SetSavedPackageType(tier, deviceSaved2);
			return deviceSaved2;
		}
		return EResUpdateType.NotSet;
	}

	public static bool SetSavedPackageType(ETier tier, EResUpdateType packageType)
	{
		if (!IsValidPackageType(packageType))
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tier", tier);
			buffer[1] = ("packageType", packageType);
			instance.Error("Optional package 拒绝记录非法档位包体类型", buffer);
			return false;
		}
		if (tier == ETier.None)
		{
			LauncherStorageLib.Instance.SetDeviceSaved(ELauncherStorageDeviceKey.SelectedMaxOrMinPackType, packageType);
			return true;
		}
		if (!IsValidTier(tier))
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("tier", tier);
			buffer2[1] = ("packageType", packageType);
			instance2.Error("Optional package 拒绝记录非法档位包体类型", buffer2);
			return false;
		}
		LauncherStorageLib instance3 = LauncherStorageLib.Instance;
		string storageKey = GetStorageKey(tier);
		int num = (int)packageType;
		return instance3.SetDeviceSavedString(storageKey, num.ToString());
	}

	public static void ClearSavedPackageTypes()
	{
		ETier[] array = new ETier[3]
		{
			ETier.SD,
			ETier.HD,
			ETier.UHD
		};
		foreach (ETier tier in array)
		{
			LauncherStorageLib.Instance.DeleteDeviceSavedString(GetStorageKey(tier));
		}
		LauncherStorageLib.Instance.DeleteDeviceSaved(ELauncherStorageDeviceKey.SelectedMaxOrMinPackType);
	}

	public static bool SetPackageType(ETier tier, EResUpdateType packageType)
	{
		if (!IsValidTier(tier))
		{
			LauncherLog.Instance.Error("Optional package 拒绝同步非法资源档位", ("tier", (object)tier));
			return false;
		}
		if (packageType != EResUpdateType.Max && packageType != EResUpdateType.Min)
		{
			LauncherLog.Instance.Error("Optional package 拒绝记录非法包体类型", ("packageType", (object)packageType));
			return false;
		}
		return WriteLauncherState(tier, packageType);
	}

	private static bool IsValidTier(ETier tier)
	{
		if (tier != ETier.SD && tier != ETier.HD)
		{
			return tier == ETier.UHD;
		}
		return true;
	}

	private static bool IsValidPackageType(EResUpdateType packageType)
	{
		if (packageType != EResUpdateType.Max)
		{
			return packageType == EResUpdateType.Min;
		}
		return true;
	}

	private static string GetStorageKey(ETier tier)
	{
		return "SelectedMaxOrMinPackType_" + LauncherDeviceTierLib.TierToLabel(tier);
	}

	private static string GetStatePath()
	{
		return Path.Combine(UKuroLauncherLibrary.GameSavedDir(), "LauncherBridge", "PackageState.json");
	}

	private static bool WriteLauncherState(ETier tier, EResUpdateType packageType)
	{
		string text = Path.Combine(UKuroLauncherLibrary.GameSavedDir(), "LauncherBridge");
		string statePath = GetStatePath();
		string text2 = Path.Combine(text, $"{"PackageState.json"}.{Environment.ProcessId}.{Guid.NewGuid():N}.tmp");
		try
		{
			Directory.CreateDirectory(text);
			LauncherPackageState launcherPackageState = new LauncherPackageState();
			if (File.Exists(statePath))
			{
				LauncherPackageState launcherPackageState2 = JsonSerializer.Deserialize<LauncherPackageState>(File.ReadAllText(statePath), new JsonSerializerOptions
				{
					PropertyNameCaseInsensitive = true
				});
				if (launcherPackageState2 != null && launcherPackageState2.SchemaVersion == 1 && launcherPackageState2.Tiers != null)
				{
					launcherPackageState = launcherPackageState2;
				}
			}
			string text3 = LauncherDeviceTierLib.TierToLabel(tier);
			launcherPackageState.Tiers[text3] = new LauncherTierPackageState
			{
				PackageType = ((packageType == EResUpdateType.Max) ? "max" : "min"),
				UpdatedAtUtc = DateTime.UtcNow.ToString("O")
			};
			string contents = JsonSerializer.Serialize(launcherPackageState, new JsonSerializerOptions
			{
				PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
				WriteIndented = true
			});
			File.WriteAllText(text2, contents, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false));
			File.Move(text2, statePath, overwrite: true);
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("tier", text3);
			buffer[1] = ("packageType", packageType);
			buffer[2] = ("path", statePath);
			instance.Info("Optional package 已同步启动器包体状态", buffer);
			return true;
		}
		catch (Exception error)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("packageType", packageType);
			buffer2[1] = ("path", statePath);
			instance2.ErrorWithStack("Optional package 同步启动器包体状态失败", error, buffer2);
			return false;
		}
		finally
		{
			if (File.Exists(text2))
			{
				try
				{
					File.Delete(text2);
				}
				catch (Exception ex)
				{
					LauncherLog instance3 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
					buffer3[0] = ("path", text2);
					buffer3[1] = ("error", ex.Message);
					instance3.Warn("Optional package 清理启动器状态临时文件失败", buffer3);
				}
			}
		}
	}
}

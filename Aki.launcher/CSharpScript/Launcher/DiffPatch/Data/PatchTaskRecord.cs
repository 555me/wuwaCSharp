using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using CSharpScript.Launcher.Util;
using UnrealEngine;

namespace CSharpScript.Launcher.DiffPatch.Data;

[Obfuscation(Exclude = true, ApplyToMembers = true)]
public sealed class PatchTaskRecord
{
	public bool IsPatching { get; set; }

	public int ResultCode { get; set; }

	public HashSet<string> SuccessFiles { get; set; } = new HashSet<string>();

	public string PackageVersion { get; set; } = "";

	public string ResourceType { get; set; } = "";

	public string TargetVersion { get; set; } = "";

	public string HpName { get; set; } = "";

	public string DiffFilePath { get; set; } = "";

	public long DiffSize { get; set; }

	public string DiffHash { get; set; } = "";

	public string DiffRemoteRoute { get; set; } = "";

	public string OldDir { get; set; } = "";

	public string NewDir { get; set; } = "";

	public long NewRefSize { get; set; }

	public long CopySize { get; set; } = -1L;

	public List<string> OldModify { get; set; } = new List<string>();

	public Dictionary<string, string> OldDelete { get; set; } = new Dictionary<string, string>();

	public List<PatchTaskTarget> Targets { get; set; } = new List<PatchTaskTarget>();

	public static string RootDirectory => UKuroLauncherLibrary.GameSavedDir() + "PatchTemp";

	public string StageDirectory => RootDirectory + "/" + SafeName(PackageVersion) + "/" + SafeName(HpName);

	public static string SafeName(string name)
	{
		if (string.IsNullOrWhiteSpace(name) || name.IndexOfAny(new char[5] { '/', '\\', '\'', ':', '\0' }) >= 0 || name == "." || name == "..")
		{
			throw new ArgumentException("非法 Patch 任务名称: " + name);
		}
		return name;
	}

	public static PatchTaskRecord? Load(string hpName)
	{
		if (TryLoad(hpName, out PatchTaskRecord record) != PatchTaskLoadStatus.Loaded)
		{
			return null;
		}
		return record;
	}

	public static PatchTaskLoadStatus TryLoad(string hpName, out PatchTaskRecord? record)
	{
		record = null;
		try
		{
			string key = SafeName(hpName);
			string deviceSavedString = LauncherStorageLib.Instance.GetDeviceSavedString(key, "");
			if (deviceSavedString == null)
			{
				LauncherLog.Instance.Error("[PatchTask] 读取任务记录失败", ("hp", (object)hpName));
				return PatchTaskLoadStatus.Invalid;
			}
			if (deviceSavedString.Length == 0)
			{
				return PatchTaskLoadStatus.NotFound;
			}
			PatchTaskRecord patchTaskRecord = JsonSerializer.Deserialize<PatchTaskRecord>(deviceSavedString);
			if (!IsValid(patchTaskRecord, hpName))
			{
				LauncherLog.Instance.Warn("[PatchTask] 任务记录无效，按损坏记录清理", ("hp", (object)hpName));
				return PatchTaskLoadStatus.Invalid;
			}
			record = patchTaskRecord;
			return PatchTaskLoadStatus.Loaded;
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("hp", hpName);
			buffer[1] = ("exception", item);
			instance.Warn("[PatchTask] 解析任务记录失败，按损坏记录清理", buffer);
			return PatchTaskLoadStatus.Invalid;
		}
	}

	private static bool IsValid(PatchTaskRecord? record, string hpName)
	{
		if (record == null || record.HpName != hpName || string.IsNullOrWhiteSpace(record.PackageVersion) || string.IsNullOrWhiteSpace(record.ResourceType) || string.IsNullOrWhiteSpace(record.TargetVersion) || string.IsNullOrWhiteSpace(record.DiffFilePath) || record.DiffSize <= 0 || string.IsNullOrWhiteSpace(record.DiffHash) || string.IsNullOrWhiteSpace(record.DiffRemoteRoute) || string.IsNullOrWhiteSpace(record.OldDir) || string.IsNullOrWhiteSpace(record.NewDir) || record.CopySize < 0 || record.OldModify == null || record.OldDelete == null || record.Targets == null || record.SuccessFiles == null)
		{
			return false;
		}
		HashSet<string> hashSet = new HashSet<string>(StringComparer.Ordinal);
		HashSet<string> hashSet2 = new HashSet<string>(StringComparer.Ordinal);
		foreach (PatchTaskTarget target in record.Targets)
		{
			if (target == null || string.IsNullOrWhiteSpace(target.Name) || string.IsNullOrWhiteSpace(target.FilePath) || string.IsNullOrWhiteSpace(target.RemoteRoute) || string.IsNullOrWhiteSpace(target.Hash) || target.Size <= 0 || !hashSet.Add(target.Name) || !hashSet2.Add(target.FilePath))
			{
				return false;
			}
		}
		foreach (string item in record.OldModify)
		{
			if (string.IsNullOrWhiteSpace(item))
			{
				return false;
			}
		}
		foreach (KeyValuePair<string, string> item2 in record.OldDelete)
		{
			if (string.IsNullOrWhiteSpace(item2.Key) || string.IsNullOrWhiteSpace(item2.Value))
			{
				return false;
			}
		}
		return true;
	}

	public void Save()
	{
		if (!LauncherStorageLib.Instance.SetDeviceSavedString(SafeName(HpName), JsonSerializer.Serialize(this)))
		{
			throw new InvalidOperationException("保存 Patch 任务记录失败: " + HpName);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer = default;
		buffer[0] = ("hp", HpName);
		buffer[1] = ("isPatching", IsPatching);
		buffer[2] = ("result", ResultCode);
		buffer[3] = ("successCount", SuccessFiles.Count);
		instance.Info("[PatchTask] 已保存任务", buffer);
	}

	public string GetStageFile(string name)
	{
		SafeName(name);
		return StageDirectory + "/" + name;
	}

	public static void ClearAll()
	{
		List<string> list = new List<string>();
		try
		{
			list = LauncherStorageLib.Instance.GetDeviceSavedKeysEndingWith(".hp");
		}
		catch (Exception item)
		{
			LauncherLog.Instance.Error("[PatchTask] 读取全部任务索引失败，仍继续清理目录", ("exception", (object)item));
		}
		foreach (string item2 in list)
		{
			DeleteSavedRecord(item2);
		}
		TryDeleteDirectory(RootDirectory, "全部临时目录");
		LauncherLog.Instance.Info("[PatchTask] 已清理全部临时目录及记录", ("recordCount", (object)list.Count));
	}

	public static void ClearUnrecordedDirectories()
	{
		if (!UBlueprintPathsLibrary.DirectoryExists(RootDirectory))
		{
			return;
		}
		TArray<string> directories;
		try
		{
			directories = UKuroStaticLibrary.GetDirectories(RootDirectory);
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("path", RootDirectory);
			buffer[1] = ("exception", item);
			instance.Error("[PatchTask] 枚举临时包目录失败，跳过本次清理", buffer);
			return;
		}
		for (int i = 0; i < directories.Num(); i++)
		{
			string text = directories.Get(i);
			string text2 = RootDirectory + "/" + text;
			TArray<string> directories2;
			try
			{
				directories2 = UKuroStaticLibrary.GetDirectories(text2);
			}
			catch (Exception item2)
			{
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("path", text2);
				buffer2[1] = ("exception", item2);
				instance2.Warn("[PatchTask] 枚举任务临时目录失败，跳过", buffer2);
				continue;
			}
			for (int j = 0; j < directories2.Num(); j++)
			{
				string text3 = directories2.Get(j);
				string text4 = text2 + "/" + text3;
				try
				{
					if (!text3.EndsWith(".hp", StringComparison.Ordinal))
					{
						TryDeleteDirectory(text4, "非法任务目录");
						continue;
					}
					PatchTaskLoadStatus patchTaskLoadStatus = TryLoad(text3, out PatchTaskRecord _);
					switch (patchTaskLoadStatus)
					{
					case PatchTaskLoadStatus.Loaded:
						break;
					case PatchTaskLoadStatus.ReadFailed:
					{
						LauncherLog instance4 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
						buffer4[0] = ("hp", text3);
						buffer4[1] = ("path", text4);
						instance4.Warn("[PatchTask] 任务记录读取失败，保留任务记录和目录", buffer4);
						break;
					}
					default:
					{
						DeleteSavedRecord(text3);
						TryDeleteDirectory(text4, (patchTaskLoadStatus == PatchTaskLoadStatus.Invalid) ? "损坏任务目录" : "无记录任务目录");
						LauncherLog instance3 = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
						buffer3[0] = ("hp", text3);
						buffer3[1] = ("path", text4);
						instance3.Info("[PatchTask] 已清理无记录临时目录", buffer3);
						break;
					}
					}
				}
				catch (Exception item3)
				{
					LauncherLog instance5 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
					buffer5[0] = ("path", text4);
					buffer5[1] = ("exception", item3);
					instance5.Warn("[PatchTask] 清理临时目录失败，留待下次启动", buffer5);
				}
			}
		}
	}

	public void Clear()
	{
		try
		{
			TryDeleteDirectory(StageDirectory, "任务目录");
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("hp", HpName);
			buffer[1] = ("exception", item);
			instance.Warn("[PatchTask] 获取任务目录失败，保留目录等待下次清理", buffer);
		}
		DeleteSavedRecord(HpName);
		LauncherLog.Instance.Info("[PatchTask] 已清理任务", ("hp", (object)HpName));
	}

	public void CleanStage(string reason)
	{
		try
		{
			string stageDirectory = StageDirectory;
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("hp", HpName);
			buffer[1] = ("reason", reason);
			buffer[2] = ("path", stageDirectory);
			instance.Info("[PatchTask] 开始清理任务暂存目录", buffer);
			TryDeleteDirectory(stageDirectory, reason);
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("hp", HpName);
			buffer2[1] = ("reason", reason);
			buffer2[2] = ("exists", UBlueprintPathsLibrary.DirectoryExists(stageDirectory));
			instance2.Info("[PatchTask] 任务暂存目录清理结束", buffer2);
		}
		catch (Exception item)
		{
			LauncherLog instance3 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("hp", HpName);
			buffer3[1] = ("reason", reason);
			buffer3[2] = ("exception", item);
			instance3.Warn("[PatchTask] 清理任务暂存目录异常，保留任务记录", buffer3);
		}
	}

	public static bool DeleteSavedRecord(string hpName)
	{
		try
		{
			if (LauncherStorageLib.Instance.DeleteDeviceSavedString(SafeName(hpName)))
			{
				return true;
			}
			LauncherLog.Instance.Warn("[PatchTask] 删除任务记录失败，留待下次启动重试", ("hp", (object)hpName));
		}
		catch (Exception item)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("hp", hpName);
			buffer[1] = ("exception", item);
			instance.Warn("[PatchTask] 删除任务记录异常，留待下次启动重试", buffer);
		}
		return false;
	}

	private static void TryDeleteDirectory(string path, string reason)
	{
		try
		{
			if (UBlueprintPathsLibrary.DirectoryExists(path) && !UKuroLauncherLibrary.DeleteDirectory(path))
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("reason", reason);
				buffer[1] = ("path", path);
				instance.Warn("[PatchTask] 删除临时目录失败，留待下次启动重试", buffer);
			}
		}
		catch (Exception item)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("reason", reason);
			buffer2[1] = ("path", path);
			buffer2[2] = ("exception", item);
			instance2.Warn("[PatchTask] 删除临时目录失败，留待下次启动重试", buffer2);
		}
	}
}

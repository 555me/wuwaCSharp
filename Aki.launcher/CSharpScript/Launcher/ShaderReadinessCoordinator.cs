using System;
using System.Collections.Generic;
using CSharpScript.Launcher.DiffPatch.Update;
using UnrealEngine;

namespace CSharpScript.Launcher;

public class ShaderReadinessCoordinator
{
	private readonly Dictionary<string, ChangedShaderPak> Targets = new Dictionary<string, ChangedShaderPak>(StringComparer.OrdinalIgnoreCase);

	private readonly List<ChangedShaderPak> RegisteredTargets = new List<ChangedShaderPak>();

	private bool Registered;

	public bool IsRegistered => Registered;

	public void RegisterOnce(string packageVersion)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Expected Obj, but got Unknown
		if (Registered)
		{
			return;
		}
		List<ChangedShaderPak> list = SelectUnloadedChunkTargets();
		TArray<FKuroShaderPakTarget> val = new TArray<FKuroShaderPakTarget>();
		foreach (ChangedShaderPak item2 in list)
		{
			FKuroShaderPakTarget val2 = new FKuroShaderPakTarget
			{
				ChunkId = item2.ChunkId,
				PakPath = item2.PakPath,
				MountOrder = item2.MountOrder,
				RequiredFinalPaths = new TArray<string>()
			};
			foreach (ShaderTargetFile requiredFile in item2.RequiredFiles)
			{
				val2.RequiredFinalPaths.Add(requiredFile.Path);
			}
			val.Add(val2);
		}
		bool flag;
		try
		{
			flag = UKuroShaderReadinessLibrary.RegisterTargets(packageVersion, ref val);
		}
		catch (Exception item)
		{
			flag = false;
			LauncherLog.Instance.Error("Shader 目标注册异常，本次跳过提前编译", ("exception", (object)item));
		}
		if (!flag)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("version", packageVersion);
			buffer[1] = ("pakCount", list.Count);
			buffer[2] = ("collectedPakCount", Targets.Count);
			instance.Error("Shader 目标注册失败，本次跳过提前编译，继续常规热更", buffer);
		}
		else
		{
			Registered = true;
			RegisteredTargets.AddRange(list);
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("version", packageVersion);
			buffer2[1] = ("pakCount", list.Count);
			buffer2[2] = ("collectedPakCount", Targets.Count);
			instance2.Info("Shader 目标注册成功", buffer2);
			ReportExistingFinalFiles();
		}
	}

	private List<ChangedShaderPak> SelectUnloadedChunkTargets()
	{
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		TArray<string> val = new TArray<string>();
		UKuroLauncherLibrary.GetMountedPaks(ref val);
		if (val != null)
		{
			Enumerator<string> enumerator = val.GetEnumerator();
			try
			{
				while (enumerator.MoveNext())
				{
					string current = enumerator.Current;
					hashSet.Add(NormalizePath(current));
				}
			}
			finally
			{
				((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
			}
		}
		SortedDictionary<int, List<ChangedShaderPak>> sortedDictionary = new SortedDictionary<int, List<ChangedShaderPak>>();
		foreach (ChangedShaderPak value2 in Targets.Values)
		{
			if (!sortedDictionary.TryGetValue(value2.ChunkId, out var value))
			{
				value = new List<ChangedShaderPak>();
				sortedDictionary.Add(value2.ChunkId, value);
			}
			value.Add(value2);
		}
		List<ChangedShaderPak> list = new List<ChangedShaderPak>();
		foreach (KeyValuePair<int, List<ChangedShaderPak>> item in sortedDictionary)
		{
			List<string> list2 = new List<string>();
			foreach (ChangedShaderPak item2 in item.Value)
			{
				if (!IsLoaded(item2, hashSet))
				{
					list2.Add(item2.PakPath);
				}
			}
			if (list2.Count == 0)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("chunk", item.Key);
				buffer[1] = ("pakCount", item.Value.Count);
				instance.Info("Shader chunk 已挂载，沿用已加载库", buffer);
			}
			else
			{
				list.AddRange(item.Value);
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("chunk", item.Key);
				buffer2[1] = ("pakCount", item.Value.Count);
				buffer2[2] = ("unloadedPaks", string.Join(";", list2));
				instance2.Info("Shader chunk 含未挂载内容，整组登记", buffer2);
			}
		}
		LauncherLog instance3 = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
		buffer3[0] = ("mountedPakCount", hashSet.Count);
		buffer3[1] = ("collectedPakCount", Targets.Count);
		buffer3[2] = ("selectedPakCount", list.Count);
		instance3.Info("Shader 目标按 chunk 筛选", buffer3);
		return list;
	}

	private static bool IsLoaded(ChangedShaderPak target, HashSet<string> mounted)
	{
		if (mounted.Contains(NormalizePath(target.PakPath)))
		{
			return true;
		}
		if (target.SourcePakPath != null)
		{
			return mounted.Contains(NormalizePath(target.SourcePakPath));
		}
		return false;
	}

	private static string NormalizePath(string path)
	{
		return path.Replace('\\', '/');
	}

	private void ReportExistingFinalFiles()
	{
		TArray<string> val = new TArray<string>();
		HashSet<string> hashSet = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
		foreach (ChangedShaderPak registeredTarget in RegisteredTargets)
		{
			foreach (ShaderTargetFile requiredFile in registeredTarget.RequiredFiles)
			{
				if (!string.IsNullOrEmpty(requiredFile.Path) && hashSet.Add(requiredFile.Path) && UBlueprintPathsLibrary.FileExists(requiredFile.Path) && UKuroLauncherLibrary.GetFileSize(requiredFile.Path) == requiredFile.Size)
				{
					val.Add(requiredFile.Path);
				}
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("existingFileCount", val.Num());
		buffer[1] = ("requiredFileCount", hashSet.Count);
		buffer[2] = ("check", "FileExists");
		instance.Info("Shader 已有最终文件补报", buffer);
		if (val.Num() > 0)
		{
			UKuroShaderReadinessLibrary.ReportRestoredFiles(ref val);
		}
	}

	public void AddAnalyzedTargets(DiffUpdate update)
	{
		update.ForEachShaderPak((ChangedShaderPak target) =>
		{
			string key = target.PakPath.Replace('\\', '/');
			if (Targets.TryGetValue(key, out ChangedShaderPak value))
			{
				if (GetSignature(value) != GetSignature(target))
				{
					LauncherLog instance = LauncherLog.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("pak", target.PakPath);
					buffer[1] = ("existing", GetSignature(value));
					buffer[2] = ("current", GetSignature(target));
					instance.Error("Shader pak 目标清单冲突，保留先登记的目标", buffer);
				}
				else if (value.SourcePakPath == null && target.SourcePakPath != null)
				{
					Targets[key] = target;
				}
			}
			else
			{
				Targets.Add(key, target);
				LauncherLog instance2 = LauncherLog.Instance;
				_003C_003Ey__InlineArray5<(string, object)> buffer2 = default;
				buffer2[0] = ("chunk", target.ChunkId);
				buffer2[1] = ("pak", target.PakPath);
				buffer2[2] = ("order", target.MountOrder);
				buffer2[3] = ("requiredFiles", target.RequiredFiles.Count);
				buffer2[4] = ("sameFileSource", target.SourcePakPath ?? "");
				instance2.Info("Shader 收集依赖目标", buffer2);
			}
		});
	}

	public IReadOnlyList<ChangedShaderPak> GetTargets()
	{
		return new List<ChangedShaderPak>(Targets.Values).AsReadOnly();
	}

	private static string GetSignature(ChangedShaderPak target)
	{
		List<string> list = new List<string>();
		foreach (ShaderTargetFile requiredFile in target.RequiredFiles)
		{
			string value = requiredFile.Sha1?.ToLowerInvariant() ?? string.Empty;
			list.Add($"{requiredFile.Path.Replace('\\', '/').ToLowerInvariant()}|{requiredFile.Size}|{value}");
		}
		list.Sort(StringComparer.Ordinal);
		return $"{target.ChunkId}|{target.MountOrder}|{string.Join(";", list)}";
	}
}

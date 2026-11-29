using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using CSharpScript.Launcher;
using CSharpScript.Launcher.BaseConfig;
using CSharpScript.Launcher.Define;
using CSharpScript.Launcher.DiffPatch.Data;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Util;
using CSharpScript.Typing;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

public class ResPackageInfo : IStaticVariableResetter
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CExecutePatch_003Ed__94 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)> _003C_003Et__builder;

		public ResPackageInfo _003C_003E4__this;

		public Action<long> cb;

		private TsPatchApi _003CpatchObj_003E5__2;

		private Dictionary<string, LocalFileInfo> _003CtmpMap_003E5__3;

		private List<LocalFileInfo> _003CmissFiles_003E5__4;

		private List<PatchParams>.Enumerator _003C_003E7__wrap4;

		private PatchParams _003Citem_003E5__6;

		private Awaiter<(int, HashSet<string>)> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0176: Unknown result type (might be due to invalid IL or missing references)
			//IL_017b: Unknown result type (might be due to invalid IL or missing references)
			//IL_0183: Unknown result type (might be due to invalid IL or missing references)
			//IL_0138: Unknown result type (might be due to invalid IL or missing references)
			//IL_013d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0141: Unknown result type (might be due to invalid IL or missing references)
			//IL_0146: Unknown result type (might be due to invalid IL or missing references)
			//IL_015b: Unknown result type (might be due to invalid IL or missing references)
			//IL_015d: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			ResPackageInfo resPackageInfo = _003C_003E4__this;
			(bool, EKuroPatchResult, List<LocalFileInfo>) result;
			try
			{
				if (num == 0)
				{
					goto IL_00ca;
				}
				LauncherLog.Instance.Info("try to execute patch.", ("preDownload", (object)resPackageInfo.IsPreDownload));
				if (resPackageInfo.PatchOpParams.Count > 0)
				{
					_003CpatchObj_003E5__2 = new TsPatchApi();
					_003CtmpMap_003E5__3 = new Dictionary<string, LocalFileInfo>();
					_003CmissFiles_003E5__4 = new List<LocalFileInfo>();
					int num2 = 0;
					HashSet<string> hashSet = new HashSet<string>();
					_003C_003E7__wrap4 = resPackageInfo.PatchOpParams.GetEnumerator();
					goto IL_00ca;
				}
				LauncherLog.Instance.Info("need not execute patch.", ("preDownload", (object)resPackageInfo.IsPreDownload));
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, new List<LocalFileInfo>());
				goto end_IL_000e;
				IL_00ca:
				try
				{
					if (num != 0)
					{
						goto IL_02f8;
					}
					Awaiter<(int, HashSet<string>)> val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0192;
					IL_02f1:
					_003Citem_003E5__6 = null;
					goto IL_02f8;
					IL_02f8:
					if (_003C_003E7__wrap4.MoveNext())
					{
						_003Citem_003E5__6 = _003C_003E7__wrap4.Current;
						if (!_003Citem_003E5__6.PatchSuccess && _003Citem_003E5__6.DiffFile != null)
						{
							val = _003CpatchObj_003E5__2.Patch(_003Citem_003E5__6.DiffFile.FilePath, _003Citem_003E5__6.OldDir, _003Citem_003E5__6.NewDir, cb).GetAwaiter();
							if (!val.IsCompleted)
							{
								num = (_003C_003E1__state = 0);
								_003C_003Eu__1 = val;
								_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<(int, HashSet<string>)>, _003CExecutePatch_003Ed__94>(ref val, ref this);
								return;
							}
							goto IL_0192;
						}
						goto IL_02f1;
					}
					goto end_IL_00ca;
					IL_0192:
					var (num2, hashSet) = val.GetResult();
					if (num2 != 0)
					{
						LauncherLog.Instance.Error("patch res 出错", ("ret", (object)num2));
					}
					List<LocalFileInfo>.Enumerator enumerator = _003Citem_003E5__6.OldModify.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							LocalFileInfo current = enumerator.Current;
							if (!current.IsRestartRequiredAfterHotPatchChunk && UBlueprintPathsLibrary.FileExists(current.FilePath))
							{
								UKuroLauncherLibrary.DeleteFile(current.FilePath);
							}
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					UKuroLauncherLibrary.DeleteFile(_003Citem_003E5__6.DiffFile.FilePath);
					_003Citem_003E5__6.PatchSuccess = true;
					HashSet<string>.Enumerator enumerator2 = hashSet.GetEnumerator();
					try
					{
						while (enumerator2.MoveNext())
						{
							string current2 = enumerator2.Current;
							_003Citem_003E5__6.AllDestFiles.Remove(current2);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator2/*cast due to constrained. prefix*/).Dispose();
						}
					}
					Dictionary<string, LocalFileInfo>.Enumerator enumerator3 = _003Citem_003E5__6.AllDestFiles.GetEnumerator();
					try
					{
						while (enumerator3.MoveNext())
						{
							KeyValuePair<string, LocalFileInfo> current3 = enumerator3.Current;
							string key = current3.Key;
							LocalFileInfo value = current3.Value;
							_003CtmpMap_003E5__3[key] = value;
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator3/*cast due to constrained. prefix*/).Dispose();
						}
					}
					goto IL_02f1;
					end_IL_00ca:;
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)_003C_003E7__wrap4/*cast due to constrained. prefix*/).Dispose();
					}
				}
				_003C_003E7__wrap4 = default;
				Dictionary<string, LocalFileInfo>.ValueCollection.Enumerator enumerator4 = _003CtmpMap_003E5__3.Values.GetEnumerator();
				try
				{
					while (enumerator4.MoveNext())
					{
						LocalFileInfo current4 = enumerator4.Current;
						_003CmissFiles_003E5__4.Add(current4);
						if (UBlueprintPathsLibrary.FileExists(current4.FilePath))
						{
							UKuroLauncherLibrary.DeleteFile(current4.FilePath);
						}
					}
				}
				finally
				{
					if (num < 0)
					{
						((IDisposable)enumerator4/*cast due to constrained. prefix*/).Dispose();
					}
				}
				result = (true, EKuroPatchResult.HPATCH_SUCCESS, _003CmissFiles_003E5__4);
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003CpatchObj_003E5__2 = null;
				_003CtmpMap_003E5__3 = null;
				_003CmissFiles_003E5__4 = null;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003CpatchObj_003E5__2 = null;
			_003CtmpMap_003E5__3 = null;
			_003CmissFiles_003E5__4 = null;
			_003C_003Et__builder.SetResult(result);
		}

		void IAsyncStateMachine.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			this.MoveNext();
		}

		[DebuggerHidden]
		private void SetStateMachine(IAsyncStateMachine stateMachine)
		{
			_003C_003Et__builder.SetStateMachine(stateMachine);
		}

		void IAsyncStateMachine.SetStateMachine(IAsyncStateMachine stateMachine)
		{
			//ILSpy generated this explicit interface implementation from .override directive in SetStateMachine
			this.SetStateMachine(stateMachine);
		}
	}

	private static AppPathMisc PathMisc;

	private static ResPackageInfo Launcher;

	private static ResPackageInfo Resource;

	private static ResPackageInfo? Shader;

	private static Dictionary<string, ResPackageInfo> Languages;

	private static Dictionary<string, ResPackageInfo> OptionalDownLoad;

	private static ResPackageInfo? AggregatedManifest;

	private static Dictionary<string, ResPackageInfo> RoleVoices;

	private static List<ResPackageInfo> TierPacks;

	private string LatestVersion = "";

	private string ManifestRoute = "";

	private string ManifestSavePath = "";

	private PatchManifestJson Manifest;

	private PatchManifestJson RevertManifest;

	private bool NeedReboot;

	public bool HadDeletion;

	private readonly bool HotFixOrRepair;

	private readonly List<LocalFileInfo> DownloadList = new List<LocalFileInfo>();

	private readonly Dictionary<string, PakFilePair> LatestPakPairs = new Dictionary<string, PakFilePair>();

	private readonly Dictionary<string, PakFilePair> OldPakPairs = new Dictionary<string, PakFilePair>();

	private readonly List<PatchParams> PatchOpParams = new List<PatchParams>();

	private readonly List<MoveParams> MoveOpParams = new List<MoveParams>();

	private bool HasPreAnalyzeClear;

	public readonly PackageSpaceModel SpaceModel = new PackageSpaceModel();

	private readonly Dictionary<ETier, ResPackageInfo> TierPackageInfos = new Dictionary<ETier, ResPackageInfo>();

	private readonly Dictionary<string, string> SameFileSources = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

	private static Regex? ShaderPakName;

	private readonly string ResUri;

	private readonly ResVersionInfo VersionInfo;

	private readonly bool IsPreDownload;

	public static ResPackageInfo LauncherInfo => Launcher;

	public static ResPackageInfo ResourceInfo => Resource;

	public static ResPackageInfo? ShaderInfo => Shader;

	public static Dictionary<string, ResPackageInfo> OptionalDownLoadInfo => OptionalDownLoad;

	public static ResPackageInfo? AggregatedManifestInfo => AggregatedManifest;

	public static Dictionary<string, ResPackageInfo> RoleVoiceInfos => RoleVoices;

	public ResVersionInfo ResourceVersionInfo => VersionInfo;

	static ResPackageInfo()
	{
		StaticVariableRegister.RegisterAndExecute(CreateStaticDefaultValue, ResetStaticDefaultValue);
	}

	public static void CreateStaticDefaultValue()
	{
		PathMisc = null;
		Launcher = null;
		Resource = null;
		Shader = null;
		Languages = new Dictionary<string, ResPackageInfo>();
		OptionalDownLoad = new Dictionary<string, ResPackageInfo>();
		AggregatedManifest = null;
		RoleVoices = new Dictionary<string, ResPackageInfo>();
		TierPacks = new List<ResPackageInfo>();
		ShaderPakName = new Regex("^pakchunk(0|1|19)(?=[-_.]).*\\.pak$", RegexOptions.IgnoreCase);
	}

	public static void ResetStaticDefaultValue()
	{
		Languages = null;
		PathMisc = null;
		Launcher = null;
		Resource = null;
		Shader = null;
		OptionalDownLoad = null;
		AggregatedManifest = null;
		RoleVoices = null;
		TierPacks = null;
		ShaderPakName = null;
	}

	public static void Init(AppPathMisc pathMisc)
	{
		LauncherLog.Instance.Info("init all res versions.", default(ReadOnlySpan<(string, object)>));
		PathMisc = pathMisc;
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("launcher", out VersionItem value))
		{
			throw new Exception("远程版本配置中，没有launcher的信息");
		}
		string resUri = BaseConfigController.Instance.GetResUri();
		Launcher = new ResPackageInfo(resUri, new LauncherVersionInfo(appVersion, value.Version, value.IndexSha1));
		if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("resource", out VersionItem value2))
		{
			throw new Exception("远程版本配置中，没有resource的信息");
		}
		Resource = new ResPackageInfo(resUri, new ResourceVersionInfo(appVersion, value2.Version, value2.IndexSha1));
		Shader = null;
		if (RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("shader", out VersionItem value3))
		{
			if (value3 == null || !CSharpScript.Launcher.BaseConfig.VersionInfo.TryParse(value3.Version).Item1 || value3.IndexSha1 == null || !value3.IndexSha1.TryGetValue(value3.Version, out string value4) || string.IsNullOrWhiteSpace(value4))
			{
				throw new Exception("远程版本配置中，shader 缺少有效 Version 或对应的 IndexSha1 哈希");
			}
			Shader = new ResPackageInfo(resUri, new ShaderVersionInfo(appVersion, value3.Version, value3.IndexSha1));
		}
		foreach (LaunchLangDefine allLanguageDefine in LauncherLanguageLib.Instance.GetAllLanguageDefines())
		{
			if (!Languages.ContainsKey(allLanguageDefine.AudioCode))
			{
				if (!RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue(allLanguageDefine.AudioCode, out VersionItem value5))
				{
					throw new Exception("远程版本配置中，没有多语言" + allLanguageDefine.AudioCode + "的信息");
				}
				ResPackageInfo value6 = new ResPackageInfo(resUri, new LanguageVersionInfo(appVersion, value5.Version, value5.IndexSha1, allLanguageDefine.AudioCode));
				Languages[allLanguageDefine.AudioCode] = value6;
			}
		}
		foreach (KeyValuePair<string, VersionItem> resVersion in RemoteInfo.Instance.NewConfig.ResVersions)
		{
			if (resVersion.Key.StartsWith("Option_"))
			{
				string text = resVersion.Key.Replace("Option_", "");
				ResPackageInfo value7 = new ResPackageInfo(resUri, new OptionalDownloadVersionInfo(appVersion, resVersion.Value.Version, resVersion.Value.IndexSha1, text));
				OptionalDownLoad[text] = value7;
			}
		}
		AggregatedManifest = null;
		if (RemoteInfo.Instance.NewConfig.ResVersions.TryGetValue("ManifestAggregated", out VersionItem value8))
		{
			AggregatedManifest = new ResPackageInfo(resUri, new AggregatedManifestVersionInfo(appVersion, value8.Version, value8.IndexSha1));
		}
		TierPacks.Clear();
		foreach (KeyValuePair<ETier, RemoteVersionConfig> item in RemoteInfo.Instance.NewTierConfig)
		{
			ETier key = item.Key;
			List<ResPackageInfo> list = BuildTierPacks(item.Value, LauncherDeviceTierLib.TierToLabel(key));
			if (key != RemoteInfo.Instance.ActiveTier)
			{
				continue;
			}
			foreach (ResPackageInfo item2 in list)
			{
				TierPacks.Add(item2);
			}
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("tier", LauncherDeviceTierLib.TierToLabel(key));
			buffer[1] = ("count", list.Count);
			instance.Info("已构建分级档位包", buffer);
		}
	}

	public static List<ResPackageInfo> BuildTierPacks(RemoteVersionConfig tierConfig, string tierLabel)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string resUri = BaseConfigController.Instance.GetResUri();
		ETier tier = LauncherDeviceTierLib.LabelToTier(tierLabel);
		if (tierConfig.ResVersions.TryGetValue("resource", out VersionItem value))
		{
			ResPackageInfo resPackageInfo = new ResPackageInfo(resUri, new TierResourceVersionInfo(appVersion, value.Version, value.IndexSha1, tierLabel));
			list.Add(resPackageInfo);
			Resource?.SetTierPackageInfo(tier, resPackageInfo);
		}
		HashSet<string> hashSet = new HashSet<string>();
		foreach (LaunchLangDefine allLanguageDefine in LauncherLanguageLib.Instance.GetAllLanguageDefines())
		{
			if (!hashSet.Contains(allLanguageDefine.AudioCode) && tierConfig.ResVersions.TryGetValue(allLanguageDefine.AudioCode, out VersionItem value2))
			{
				hashSet.Add(allLanguageDefine.AudioCode);
				ResPackageInfo resPackageInfo2 = new ResPackageInfo(resUri, new TierLanguageVersionInfo(appVersion, value2.Version, value2.IndexSha1, allLanguageDefine.AudioCode, tierLabel));
				list.Add(resPackageInfo2);
				if (Languages.TryGetValue(allLanguageDefine.AudioCode, out ResPackageInfo value3))
				{
					value3?.SetTierPackageInfo(tier, resPackageInfo2);
				}
			}
		}
		foreach (KeyValuePair<string, VersionItem> resVersion in tierConfig.ResVersions)
		{
			string key = resVersion.Key;
			VersionItem value4 = resVersion.Value;
			if (key.StartsWith("Option_"))
			{
				string text = key.Replace("Option_", "");
				ResPackageInfo resPackageInfo3 = new ResPackageInfo(resUri, new TierOptionalDownloadVersionInfo(appVersion, value4.Version, value4.IndexSha1, text, tierLabel));
				list.Add(resPackageInfo3);
				if (OptionalDownLoad.TryGetValue(text, out ResPackageInfo value5))
				{
					value5?.SetTierPackageInfo(tier, resPackageInfo3);
				}
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllTierInfos()
	{
		return TierPacks;
	}

	public static List<ResPackageInfo> GetAllTierableBaseInfos()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		list.Add(Resource);
		foreach (ResPackageInfo value in Languages.Values)
		{
			list.Add(value);
		}
		foreach (ResPackageInfo value2 in OptionalDownLoad.Values)
		{
			list.Add(value2);
		}
		return list;
	}

	public static List<ResPackageInfo> EnumerateWithTierChild(IReadOnlyList<ResPackageInfo> packs, ETier tier)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		HashSet<ResPackageInfo> hashSet = new HashSet<ResPackageInfo>();
		foreach (ResPackageInfo pack in packs)
		{
			if (!hashSet.Contains(pack))
			{
				hashSet.Add(pack);
				list.Add(pack);
			}
			ResPackageInfo tierPackageInfo = pack.GetTierPackageInfo(tier);
			if (tierPackageInfo != null && !hashSet.Contains(tierPackageInfo))
			{
				hashSet.Add(tierPackageInfo);
				list.Add(tierPackageInfo);
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllRoleVoiceInfos()
	{
		return new List<ResPackageInfo>(RoleVoices.Values);
	}

	public static ResPackageInfo? GetRoleVoiceInfo(string packKey)
	{
		RoleVoices.TryGetValue(packKey, out ResPackageInfo value);
		return value;
	}

	public static void BuildAggregatedItems(string combinedText, string? revertCombinedText = null)
	{
		if (AggregatedManifest != null)
		{
			Dictionary<string, PatchManifestJson>? entries = LauncherJson.Parse<Dictionary<string, PatchManifestJson>>(combinedText);
			Dictionary<string, PatchManifestJson> revertEntries = ((revertCombinedText != null) ? LauncherJson.Parse<Dictionary<string, PatchManifestJson>>(revertCombinedText) : null);
			BuildRoleVoiceItems(entries, revertEntries);
		}
	}

	private static void BuildRoleVoiceItems(Dictionary<string, PatchManifestJson> entries, Dictionary<string, PatchManifestJson>? revertEntries = null)
	{
		RoleVoices.Clear();
		string appVersion = UKuroLauncherLibrary.GetAppVersion();
		string resUri = BaseConfigController.Instance.GetResUri();
		string latestVersion = AggregatedManifest.ResourceVersionInfo.LatestVersion;
		string manifestHash = AggregatedManifest.ResourceVersionInfo.ManifestHash;
		Dictionary<string, string> dictionary = new Dictionary<string, string>();
		if (!string.IsNullOrEmpty(manifestHash))
		{
			dictionary[latestVersion] = manifestHash;
		}
		foreach (string key in entries.Keys)
		{
			if (key.StartsWith("role_lang_"))
			{
				ResPackageInfo resPackageInfo = new ResPackageInfo(resUri, new RoleVoiceItemVersionInfo(appVersion, latestVersion, dictionary, key));
				PatchManifestJson value = null;
				if (revertEntries != null && !revertEntries.TryGetValue(key, out value))
				{
					value = new PatchManifestJson();
					value.DiffPatch = new PatchManifest();
				}
				resPackageInfo.SetManifest(entries[key], value);
				resPackageInfo.CollectAllFiles();
				RoleVoices[key] = resPackageInfo;
			}
		}
		LauncherLog.Instance.Info("BuildRoleVoiceItems done.", ("count", (object)RoleVoices.Count));
	}

	public void SetPathMisc(AppPathMisc pathMisc)
	{
		if (PathMisc == null)
		{
			PathMisc = pathMisc;
		}
	}

	public static ResPackageInfo GetLanguageInfo(string lang)
	{
		Languages.TryGetValue(lang, out ResPackageInfo value);
		return value;
	}

	public static List<ResPackageInfo> GetLanguageInfos(string[] langArr)
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (string key in langArr)
		{
			if (Languages.TryGetValue(key, out ResPackageInfo value))
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllLanguageInfos()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (ResPackageInfo value in Languages.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public static List<ResPackageInfo> GetAllOptionalDownLoadInfo()
	{
		List<ResPackageInfo> list = new List<ResPackageInfo>();
		foreach (ResPackageInfo value in OptionalDownLoad.Values)
		{
			list.Add(value);
		}
		return list;
	}

	public static string GetResSaveDir()
	{
		return PathMisc.GetPatchSaveDir();
	}

	public static (long, long) GetTotalAndFreeSpace(string dirPath)
	{
		return PathMisc.GetTotalAndFreeSpace(dirPath);
	}

	public ResPackageInfo(string ResUri, ResVersionInfo VersionInfo, bool IsPreDownload = false)
	{
		this.VersionInfo = VersionInfo;
		this.ResUri = ResUri;
		this.IsPreDownload = IsPreDownload;
		this.VersionInfo.Init();
		LatestVersion = this.VersionInfo.LatestVersion;
		HotFixOrRepair = LatestVersion != this.VersionInfo.RecordVersion;
	}

	public bool NeedProcessUpdate(bool bForceUpdate)
	{
		if (bForceUpdate)
		{
			return VersionInfo.HasContentOnRemote();
		}
		if (VersionInfo.HasContentOnRemote())
		{
			return !VersionInfo.SkipUpdate();
		}
		return false;
	}

	public bool MustRevertVersion()
	{
		return VersionInfo.NeedRevertVersion;
	}

	public bool NeedRebootModuleOrApp()
	{
		return NeedReboot;
	}

	public void SetBasePatchOperate(PatchParams patchOp)
	{
		PatchOpParams.Add(patchOp);
	}

	public bool IsHotFixOrNot()
	{
		return HotFixOrRepair;
	}

	public string GetRemoteManifestRoute()
	{
		if (LatestVersion != VersionInfo.LatestVersion)
		{
			ResetCache();
		}
		if (!string.IsNullOrWhiteSpace(ManifestRoute))
		{
			return ManifestRoute;
		}
		ManifestRoute = PathMisc.GetManifestRoute(ResUri, VersionInfo.LatestVersion, VersionInfo.GetManifestFileName());
		return ManifestRoute;
	}

	public void SetRemoteManifestRoute(string route)
	{
		ManifestRoute = route;
	}

	public string GetRemoteRevertManifestRoute()
	{
		return PathMisc.GetManifestRoute(ResUri, VersionInfo.RecordVersion, VersionInfo.GetManifestFileName());
	}

	public string GetManifestSavePath()
	{
		if (LatestVersion != VersionInfo.LatestVersion)
		{
			ResetCache();
		}
		if (!string.IsNullOrWhiteSpace(ManifestSavePath))
		{
			return ManifestSavePath;
		}
		ManifestSavePath = PathMisc.GetManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.LatestVersion, VersionInfo.GetManifestFileName());
		return ManifestSavePath;
	}

	public void SetManifestSavePath(string manifestPath)
	{
		ManifestSavePath = manifestPath;
	}

	public string GetRevertManifestPath()
	{
		return PathMisc.GetManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.RecordVersion, VersionInfo.GetManifestFileName());
	}

	public string GetManifestHash()
	{
		return VersionInfo.ManifestHash;
	}

	public string GetRevertManifestHash()
	{
		return VersionInfo.RevertManifestHash;
	}

	public bool IsAggregatedManifest()
	{
		return VersionInfo is AggregatedManifestVersionInfo;
	}

	public void SetManifest(PatchManifestJson patchManifest, PatchManifestJson revertManifest)
	{
		Manifest = patchManifest;
		RevertManifest = revertManifest;
	}

	public void SetTierPackageInfo(ETier tier, ResPackageInfo info)
	{
		TierPackageInfos[tier] = info;
	}

	public ResPackageInfo? GetTierPackageInfo(ETier tier)
	{
		if (tier == ETier.None)
		{
			return null;
		}
		TierPackageInfos.TryGetValue(tier, out ResPackageInfo value);
		return value;
	}

	public bool HasTierPackageInfo(ETier tier)
	{
		if (tier != ETier.None)
		{
			return TierPackageInfos.ContainsKey(tier);
		}
		return false;
	}

	public List<ResPackageInfo> GetAllTierPackageInfos()
	{
		return new List<ResPackageInfo>(TierPackageInfos.Values);
	}

	public IReadOnlyList<ChangedShaderPak> GetShaderPaks()
	{
		List<ChangedShaderPak> list = new List<ChangedShaderPak>();
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			if (value2.Pak != null)
			{
				string fileName = Path.GetFileName(value2.Pak.FilePath.Replace('\\', '/'));
				Match match = ShaderPakName.Match(fileName);
				if (match.Success && int.TryParse(match.Groups[1].Value, out var result))
				{
					SameFileSources.TryGetValue(NormalizeShaderPath(value2.Pak.FilePath), out string value);
					list.Add(new ChangedShaderPak(result, value2, value));
				}
			}
		}
		return list.AsReadOnly();
	}

	private static string NormalizeShaderPath(string path)
	{
		return path.Replace('\\', '/');
	}

	private void RecordSameFileSource(string finalPath, string sourcePath)
	{
		SameFileSources[NormalizeShaderPath(finalPath)] = NormalizeShaderPath(sourcePath);
	}

	public void EnumerateExpectedTargetFiles(Action<string, string, long, string> visitor)
	{
		if (Manifest == null || Manifest.DiffPatch == null)
		{
			return;
		}
		string packageVersion = VersionInfo.GetPackageVersion();
		string resType = VersionInfo.GetResType();
		string latestVersion = VersionInfo.LatestVersion;
		List<ResFileInfo> baseFiles = Manifest.DiffPatch.BaseFiles;
		if (baseFiles != null)
		{
			foreach (ResFileInfo item in baseFiles)
			{
				if (!string.IsNullOrWhiteSpace(item.Hash))
				{
					visitor(item.Name, item.Hash, item.Size, PathMisc.GetResFilePath(packageVersion, "Base", resType, item.Name));
				}
			}
		}
		List<ResFileInfo> patchFiles = Manifest.DiffPatch.PatchFiles;
		if (patchFiles == null)
		{
			return;
		}
		foreach (ResFileInfo item2 in patchFiles)
		{
			if (!string.IsNullOrWhiteSpace(item2.Hash))
			{
				visitor(item2.Name, item2.Hash, item2.Size, PathMisc.GetResFilePath(packageVersion, latestVersion, resType, item2.Name));
			}
		}
	}

	public virtual void UpdateRecord()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("update manifest and record.", buffer);
		if (VersionInfo.NeedRecordMount())
		{
			Dictionary<string, string> dictionary = new Dictionary<string, string>();
			string text = "::Mount::\n";
			List<(string, string)> list = new List<(string, string)>();
			foreach (string key2 in LatestPakPairs.Keys)
			{
				int num = key2.LastIndexOf('/');
				string item = ((num >= 0) ? key2.Substring(num) : key2);
				if (num < 0)
				{
					LauncherLog.Instance.Warn("SaveManifest: key has no '/', fallback to full key.", ("key", (object)key2));
				}
				else
				{
					list.Add((item, key2));
				}
			}
			list.Sort(((string, string) a, (string, string) b) =>
			{
				if (a.Item1.CompareTo(b.Item1) < 0)
				{
					return -1;
				}
				return (a.Item1.CompareTo(b.Item1) > 0) ? 1 : 0;
			});
			foreach (var item3 in list)
			{
				string item2 = item3.Item2;
				if (LatestPakPairs.TryGetValue(item2, out PakFilePair value))
				{
					text += $"{item2},{value.MountOrder},{value.Pak.GetHash()},{((value.Sig != null) ? value.Sig.GetHash() : "")},,\n";
					if (value.Pak.IsRestartRequiredAfterHotPatchChunk)
					{
						dictionary[item2] = value.Pak.GetHash() + "," + ((value.Sig != null) ? value.Sig.GetHash() : "") + ",,";
					}
				}
			}
			text += "::Del::\n";
			foreach (PakFilePair value4 in OldPakPairs.Values)
			{
				if (value4.Pak != null)
				{
					text = text + value4.Pak.FilePath + "\n";
				}
				if (value4.Sig != null)
				{
					text = text + value4.Sig.FilePath + "\n";
				}
			}
			string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
			if (dictionary.Count > 0)
			{
				if (!UBlueprintPathsLibrary.FileExists(mountManifestPath))
				{
					NeedReboot = true;
					LauncherLog instance2 = LauncherLog.Instance;
					_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
					buffer2[0] = ("res", VersionInfo.GetResType());
					buffer2[1] = ("preDownload", IsPreDownload);
					instance2.Info("need reboot because mount manifest is not exist.", buffer2);
				}
				else
				{
					Dictionary<string, string> dictionary2 = new Dictionary<string, string>();
					TArray<string> val = UKuroStaticLibrary.LoadFileToStringArray(mountManifestPath);
					int num2 = val.Num();
					for (int num3 = 0; num3 < num2; num3++)
					{
						string text2 = val.Get(num3);
						string[] array = text2.Split(',');
						dictionary2[array[0].Trim()] = text2;
					}
					foreach (KeyValuePair<string, string> item4 in dictionary)
					{
						string key = item4.Key;
						string value2 = item4.Value;
						if (!dictionary2.TryGetValue(key, out var value3) || value3 == null || !value3.Contains(value2))
						{
							NeedReboot = true;
							LauncherLog instance3 = LauncherLog.Instance;
							_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
							buffer3[0] = ("res", VersionInfo.GetResType());
							buffer3[1] = ("preDownload", IsPreDownload);
							instance3.Info("need reboot because mount manifest need update.", buffer3);
							break;
						}
					}
				}
			}
			UKuroStaticLibrary.SaveStringToFile(text, mountManifestPath, false);
		}
		VersionInfo.UpdateVersionRecord();
		string text3 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/{VersionInfo.GetResType()}/";
		TArray<string> directories = UKuroStaticLibrary.GetDirectories(text3);
		int num4 = directories.Num();
		for (int num5 = 0; num5 < num4; num5++)
		{
			string text4 = directories.Get(num5);
			if (!string.Equals(text4, "Base", StringComparison.OrdinalIgnoreCase) && !(text4 == VersionInfo.LatestVersion))
			{
				UKuroLauncherLibrary.DeleteDirectory(text3 + text4);
				HadDeletion = true;
			}
		}
		string text5 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/Diff/{VersionInfo.GetResType()}";
		if (UBlueprintPathsLibrary.DirectoryExists(text5))
		{
			UKuroLauncherLibrary.DeleteDirectory(text5);
			HadDeletion = true;
		}
	}

	public bool SkipLangUpdateButMountFileModify()
	{
		if (VersionInfo.SkipUpdate())
		{
			string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
			if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
			{
				UKuroLauncherLibrary.DeleteFile(mountManifestPath);
				return true;
			}
		}
		return false;
	}

	public void ClearRecord()
	{
		VersionInfo.ClearVersionRecord();
	}

	public virtual void CollectAllFiles()
	{
		LatestPakPairs.Clear();
		CollectAllFilesByVersion(PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), "Base", VersionInfo.GetResType()), "Base", VersionInfo.GetPackageVersion(), Manifest.DiffPatch.BaseFiles);
		CollectAllFilesByVersion(PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), VersionInfo.LatestVersion, VersionInfo.GetResType()), VersionInfo.LatestVersion, VersionInfo.LatestVersion, Manifest.DiffPatch.PatchFiles);
		int num = 0;
		string text = KuroApplication.IniPlatformNameIncludeEditor();
		foreach (KeyValuePair<string, PakFilePair> latestPakPair in LatestPakPairs)
		{
			string key = latestPakPair.Key;
			PakFilePair value = latestPakPair.Value;
			if (value.Pak == null)
			{
				LauncherLog.Instance.Error("manifest miss pak file info.", ("file", (object)key));
				num++;
			}
			switch (text)
			{
			case "PS4":
			case "PS5":
			case "XSX":
				continue;
			}
			if (value.Sig == null)
			{
				LauncherLog.Instance.Error("manifest miss sig file info.", ("file", (object)key));
				num++;
			}
		}
		if (num > 0)
		{
			throw new Exception("manifest miss file info. count:" + num);
		}
	}

	public virtual (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeRequireFiles(bool bForceDownload = false, ETier tier = ETier.None)
	{
		(List<RequireFileInfo>, long, long, long, long, long, long, long, int) tuple = AnalyzeSelfRequireFiles(bForceDownload);
		ResPackageInfo tierPackageInfo = GetTierPackageInfo(tier);
		if (tierPackageInfo == null)
		{
			if (tier != ETier.None)
			{
				LauncherLog instance = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("res", VersionInfo.GetResType());
				buffer[1] = ("tier", LauncherDeviceTierLib.TierToLabel(tier));
				instance.Info("AnalyzeRequireFiles 无对应档位子包, 按 base 分析.", buffer);
			}
			return tuple;
		}
		(List<RequireFileInfo>, long, long, long, long, long, long, long, int) b = tierPackageInfo.AnalyzeSelfRequireFiles(bForceDownload);
		(List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) result = MergeAnalyzeResult(tuple, b);
		SpaceModel.DownloadSize += tierPackageInfo.SpaceModel.DownloadSize;
		SpaceModel.SavedSize += tierPackageInfo.SpaceModel.SavedSize;
		SpaceModel.PatchPeak += tierPackageInfo.SpaceModel.PatchPeak;
		SpaceModel.PatchNetDelta += tierPackageInfo.SpaceModel.PatchNetDelta;
		SpaceModel.CopySize += tierPackageInfo.SpaceModel.CopySize;
		return result;
	}

	private static (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) MergeAnalyzeResult((List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) a, (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) b)
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		list.AddRange(a.requireFiles);
		list.AddRange(b.requireFiles);
		return (requireFiles: list, localSavedSize: a.localSavedSize + b.localSavedSize, totalDownloadSize: a.totalDownloadSize + b.totalDownloadSize, totalNeedSpace: a.totalNeedSpace + b.totalNeedSpace, totalDownloadAndPatch: a.totalDownloadAndPatch + b.totalDownloadAndPatch, allResSize: a.allResSize + b.allResSize, allFileExpectSize: a.allFileExpectSize + b.allFileExpectSize, allFileSavedSize: a.allFileSavedSize + b.allFileSavedSize, allFileCount: a.allFileCount + b.allFileCount);
	}

	protected (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeSelfRequireFiles(bool bForceDownload = false)
	{
		SameFileSources.Clear();
		if (IsAggregatedManifest())
		{
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		if (Manifest == null || Manifest.DiffPatch == null)
		{
			LauncherLog.Instance.Warn("AnalyzeRequireFiles skipped: Manifest not loaded yet.", ("res", (object)VersionInfo.GetResType()));
			SpaceModel.Reset();
			return (requireFiles: new List<RequireFileInfo>(), localSavedSize: 0L, totalDownloadSize: 0L, totalNeedSpace: 0L, totalDownloadAndPatch: 0L, allResSize: 0L, allFileExpectSize: 0L, allFileSavedSize: 0L, allFileCount: 0);
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("forceDownload", bForceDownload);
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("analyze res files.", buffer);
		DownloadList.Clear();
		PatchOpParams.Clear();
		PreAnalyzeClear();
		AnalyzePatch(Manifest.DiffPatch.BaseDiffMap, VersionInfo.RecordPackageVersion, VersionInfo.GetPackageVersion(), bIsBase: true, bForceDownload);
		AnalyzePatch(MustRevertVersion() ? RevertManifest.DiffPatch.RevertMap : Manifest.DiffPatch.CurDiffMap, VersionInfo.RecordVersion, VersionInfo.LatestVersion, bIsBase: false, bForceDownload, MustRevertVersion());
		PostAnalyzeClear();
		var (item, item2, item3, item4, item5, item6, item7, item8, item9) = AnalyzeSpaceInfo();
		return (requireFiles: item, localSavedSize: item2, totalDownloadSize: item3, totalNeedSpace: item4, totalDownloadAndPatch: item5, allResSize: item6, allFileExpectSize: item7, allFileSavedSize: item8, allFileCount: item9);
	}

	public virtual bool NeedPatch()
	{
		return PatchOpParams.Count > 0;
	}

	public long PatchTotalSize()
	{
		long num = 0L;
		foreach (PatchParams patchOpParam in PatchOpParams)
		{
			num += patchOpParam.NewRefSize;
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CExecutePatch_003Ed__94))]
	public UniTask<(bool, EKuroPatchResult, List<LocalFileInfo>)> ExecutePatch(Action<long> cb)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		_003CExecutePatch_003Ed__94 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder<(bool, EKuroPatchResult, List<LocalFileInfo>)>.Create();
		obj._003C_003E4__this = this;
		obj.cb = cb;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CExecutePatch_003Ed__94>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public bool MoveFiles()
	{
		LauncherLog.Instance.Info("move file after patch.", ("preDownload", (object)IsPreDownload));
		foreach (MoveParams moveOpParam in MoveOpParams)
		{
			if (!UBlueprintPathsLibrary.FileExists(moveOpParam.OldFile.FilePath))
			{
				continue;
			}
			if (!moveOpParam.OldFile.IsRestartRequiredAfterHotPatchChunk)
			{
				if (moveOpParam.OldFile.FilePath.EndsWith(EResFile.PAK.ToEnumString()))
				{
					UKuroPakMountStatic.UnmountPak(moveOpParam.OldFile.FilePath);
				}
				if (!UKuroLauncherLibrary.MoveFile(moveOpParam.NewFile.FilePath, moveOpParam.OldFile.FilePath))
				{
					return false;
				}
			}
			else if (!UKuroLauncherLibrary.CopyFile(moveOpParam.NewFile.FilePath, moveOpParam.OldFile.FilePath))
			{
				return false;
			}
			if (UKuroShaderReadinessLibrary.IsEnabled() && UKuroLauncherLibrary.GetFileSize(moveOpParam.NewFile.FilePath) == moveOpParam.NewFile.ExpectSize)
			{
				TArray<string> val = new TArray<string>();
				val.Add(moveOpParam.NewFile.FilePath);
				UKuroShaderReadinessLibrary.ReportRestoredFiles(ref val);
			}
		}
		return true;
	}

	public virtual (List<string>, List<(string, string, int)>) GetMountInfos()
	{
		List<string> list = new List<string>();
		List<(string, string, int)> list2 = new List<(string, string, int)>();
		foreach (PakFilePair value in OldPakPairs.Values)
		{
			if (value.Pak != null)
			{
				list.Add(value.Pak.FilePath);
			}
		}
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			if (value2.Pak != null)
			{
				(string, string, int) item = (value2.Pak.FilePath, value2.Pak.GetHash(), value2.MountOrder);
				list2.Add(item);
			}
		}
		return (list, list2);
	}

	public void DeleteLocalFiles()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("delete lang res.", buffer);
		string mountManifestPath = PathMisc.GetMountManifestPath(VersionInfo.GetPackageVersion(), VersionInfo.GetMountFileName());
		if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
		{
			UKuroLauncherLibrary.DeleteFile(mountManifestPath);
		}
		foreach (PakFilePair value in LatestPakPairs.Values)
		{
			if (value.Pak != null)
			{
				UKuroPakMountStatic.UnmountPak(value.Pak.FilePath);
				value.Pak.DeleteAll();
			}
			if (value.Sig != null)
			{
				value.Sig.DeleteAll();
			}
		}
		ClearRecord();
	}

	public static string GetPlatformName()
	{
		return PathMisc.GetPlatform();
	}

	public List<string> DeleteTierLocalFiles()
	{
		string resType = VersionInfo.GetResType();
		string mountFileName = VersionInfo.GetMountFileName();
		HashSet<string> hashSet = new HashSet<string> { VersionInfo.GetPackageVersion() };
		string deviceSaved = LauncherStorageLib.Instance.GetDeviceSaved(ELauncherStorageDeviceKey.PreDownloadConfig, "");
		if (!string.IsNullOrEmpty(deviceSaved))
		{
			hashSet.Add(deviceSaved);
		}
		List<string> list = new List<string>();
		foreach (string item in hashSet)
		{
			string text = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{item}/{resType}/";
			string text2 = $"{UKuroLauncherLibrary.GameSavedDir()}Resources/{item}/Diff/{resType}/";
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("res", resType);
			buffer[1] = ("dir", text);
			instance.Info("删除档位包本地资源", buffer);
			TArray<string> filesRecursive = UKuroStaticLibrary.GetFilesRecursive(text, "*.pak", true, false);
			int num = filesRecursive.Num();
			for (int i = 0; i < num; i++)
			{
				string text3 = filesRecursive.Get(i);
				LauncherLog.Instance.Info("开始删旧档位文件", ("file", (object)text3));
				UKuroPakMountStatic.UnmountPak(text3);
				UKuroLauncherLibrary.DeleteFile(text3);
			}
			UKuroLauncherLibrary.DeleteDirectory(text);
			UKuroLauncherLibrary.DeleteDirectory(text2);
			if (mountFileName.Length > 0)
			{
				string mountManifestPath = PathMisc.GetMountManifestPath(item, mountFileName);
				if (UBlueprintPathsLibrary.FileExists(mountManifestPath))
				{
					UKuroLauncherLibrary.DeleteFile(mountManifestPath);
				}
			}
			list.Add(text);
			list.Add(text2);
		}
		return list;
	}

	public virtual (long, long) CalculateSavedSizeAndTotalSize()
	{
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("res", VersionInfo.GetResType());
		buffer[1] = ("preDownload", IsPreDownload);
		instance.Info("calculate all size of lang res.", buffer);
		if (LatestPakPairs.Count <= 0)
		{
			LauncherLog.Instance.Info("first time to calculate all size of lang res.", ("preDownload", (object)IsPreDownload));
			if (Manifest == null)
			{
				string manifestSavePath = GetManifestSavePath();
				string text = null;
				if (!UKuroStaticLibrary.LoadFileToString(ref text, manifestSavePath))
				{
					LauncherLog.Instance.Warn("清单文件不存在", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				string text2 = null;
				if (!UKuroLauncherLibrary.Decrypt(text, ref text2))
				{
					LauncherLog.Instance.Warn("清单文件内容无法解析", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				string text3 = text2.Trim();
				if (string.IsNullOrWhiteSpace(text3))
				{
					LauncherLog.Instance.Warn("清单文件内容为空", ("file", (object)manifestSavePath));
					return (0L, 1L);
				}
				Manifest = LauncherJson.Parse<PatchManifestJson>(text3);
			}
			CollectAllFiles();
		}
		long num = 0L;
		long num2 = 0L;
		foreach (PakFilePair value in LatestPakPairs.Values)
		{
			if (value.Pak != null)
			{
				num2 += value.Pak.ExpectSize;
				num += value.Pak.GetLocalSize();
			}
			if (value.Sig != null)
			{
				num2 += value.Sig.ExpectSize;
				num += value.Sig.GetLocalSize();
			}
		}
		return (num, num2);
	}

	public virtual bool IsCompleteUpdate()
	{
		return VersionInfo.LatestVersion == VersionInfo.RecordVersion;
	}

	public virtual bool IsCompleteDownload()
	{
		if (!IsCompleteUpdate())
		{
			return false;
		}
		var (num, num2) = CalculateSavedSizeAndTotalSize();
		return num >= num2;
	}

	private void PreAnalyzeClear()
	{
		if (!IsPreDownload && !HasPreAnalyzeClear && !(VersionInfo.GetResType() == EResType.Launcher.ToEnumString()) && !string.IsNullOrWhiteSpace(VersionInfo.RecordVersion))
		{
			LauncherFileLib.ClearOldPackageResDir(VersionInfo.RecordPackageVersion);
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			HashSet<string> hashSet = new HashSet<string>();
			hashSet.Add("Base");
			hashSet.Add(VersionInfo.RecordVersion);
			hashSet.Add(VersionInfo.LatestVersion);
			LauncherFileLib.ClearResDirs($"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/{VersionInfo.GetResType()}/", hashSet);
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			LauncherFileLib.ClearResDirs($"{UKuroLauncherLibrary.GameSavedDir()}Resources/{VersionInfo.GetPackageVersion()}/Diff/{VersionInfo.GetResType()}/", hashSet);
			if (LauncherFileLib.HadDeletion)
			{
				HadDeletion = true;
			}
			HasPreAnalyzeClear = true;
		}
	}

	private void PostAnalyzeClear()
	{
		if (IsPreDownload)
		{
			return;
		}
		foreach (PakFilePair value in OldPakPairs.Values)
		{
			string text;
			if (value.Pak != null)
			{
				text = value.Pak.FilePath;
			}
			else
			{
				text = ((value.Sig != null) ? value.Sig.FilePath : "");
			}
			if (text == null || text == "")
			{
				continue;
			}
			if (!text.EndsWith(EResFile.PAK.ToEnumString()))
			{
				int num = text.LastIndexOf('.');
				if (num <= 0)
				{
					LauncherLog.Instance.Warn("UnmountPak: tmpPath has no extension, fallback to append.", ("tmpPath", (object)text));
					continue;
				}
				text = text.Substring(0, num) + EResFile.PAK.ToEnumString();
			}
			UKuroPakMountStatic.UnmountPak(text);
			if (value.Pak != null)
			{
				value.Pak.DeleteAll();
			}
			if (value.Sig != null)
			{
				value.Sig.DeleteAll();
			}
		}
		OldPakPairs.Clear();
	}

	private (List<RequireFileInfo> requireFiles, long localSavedSize, long totalDownloadSize, long totalNeedSpace, long totalDownloadAndPatch, long allResSize, long allFileExpectSize, long allFileSavedSize, int allFileCount) AnalyzeSpaceInfo()
	{
		List<RequireFileInfo> list = new List<RequireFileInfo>();
		long num = 0L;
		long num2 = 0L;
		long num3 = 0L;
		long num4 = 0L;
		long num5 = 0L;
		long num6 = 0L;
		long num7 = 0L;
		int num8 = 0;
		foreach (PatchParams patchOpParam in PatchOpParams)
		{
			num += patchOpParam.DiffFile.ExpectSize;
			num2 += patchOpParam.DiffFile.GetLocalSize();
			num6 += patchOpParam.DiffFile.ExpectSize;
			num7 += patchOpParam.DiffFile.GetLocalSize();
			if (!patchOpParam.DiffFile.IsCompleteFile())
			{
				list.Add(patchOpParam.DiffFile.GetRequireInfo());
			}
			num8++;
			num4 += patchOpParam.CopySize;
			long num9 = 0L;
			foreach (LocalFileInfo value in patchOpParam.AllDestFiles.Values)
			{
				num9 += value.GetSelfSize();
			}
			long num10 = patchOpParam.NewRefSize - num9;
			num5 += num10;
			if (num3 < num5)
			{
				num3 = num5;
			}
			num5 -= patchOpParam.DiffFile.ExpectSize;
			foreach (LocalFileInfo item3 in patchOpParam.OldModify)
			{
				num5 -= item3.GetSelfSize();
			}
		}
		foreach (LocalFileInfo download in DownloadList)
		{
			num += download.ExpectSize;
			num2 += download.GetLocalSize();
			list.Add(download.GetRequireInfo());
		}
		long num11 = 0L;
		if (num5 >= 0)
		{
			num11 = num4;
		}
		else
		{
			long num12 = num4 + num5;
			num11 = ((num12 >= 0) ? num12 : 0);
		}
		long item = num + num3 + num11;
		long item2 = num - num2 + num3 + num11;
		SpaceModel.DownloadSize = num;
		SpaceModel.SavedSize = num2;
		SpaceModel.PatchPeak = num3;
		SpaceModel.PatchNetDelta = num5;
		SpaceModel.CopySize = num4;
		long num13 = 0L;
		foreach (PakFilePair value2 in LatestPakPairs.Values)
		{
			num13 += value2.Pak.ExpectSize;
			num6 += value2.Pak.ExpectSize;
			num7 += value2.Pak.GetLocalSize();
			num8++;
			if (value2.Sig != null)
			{
				num13 += value2.Sig.ExpectSize;
				num6 += value2.Sig.ExpectSize;
				num7 += value2.Sig.GetLocalSize();
				num8++;
			}
		}
		return (requireFiles: list, localSavedSize: num2, totalDownloadSize: num, totalNeedSpace: item2, totalDownloadAndPatch: item, allResSize: num13, allFileExpectSize: num6, allFileSavedSize: num7, allFileCount: num8);
	}

	private void AddToPakPairs(string key, LocalFileInfo info, Dictionary<string, PakFilePair> pakMap, int order = 0)
	{
		if (!pakMap.TryGetValue(key, out PakFilePair value))
		{
			value = new PakFilePair();
			value.MountOrder = order;
			pakMap[key] = value;
		}
		if (info.FilePath.EndsWith(EResFile.PAK.ToEnumString()))
		{
			value.Pak = info;
		}
		if (info.FilePath.EndsWith(EResFile.SIG.ToEnumString()))
		{
			value.Sig = info;
		}
		if (info.FilePath.EndsWith(EResFile.UTOC.ToEnumString()))
		{
			value.Utoc = info;
		}
		if (info.FilePath.EndsWith(EResFile.UCAS.ToEnumString()))
		{
			value.Ucas = info;
		}
	}

	private string GetNewPakPairKey(string dirName, string fileName)
	{
		int num = fileName.LastIndexOf('.');
		if (num <= 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("dirName", dirName);
			buffer[1] = ("fileName", fileName);
			instance.Warn("GetNewPakPairKey: fileName has no extension, fallback to full name.", buffer);
			return "";
		}
		return $"{VersionInfo.GetResType()}/{dirName}/{fileName.Substring(0, num)}";
	}

	private void CollectAllFilesByVersion(string dir, string localVerDirName, string ver, List<ResFileInfo> files)
	{
		int order = ((localVerDirName == "Base") ? 4 : VersionInfo.GetMountOrder());
		foreach (ResFileInfo file in files)
		{
			DestFileInfo info = new DestFileInfo(file.Name, dir + file.Name, file.Size, PathMisc.GetResFileRoute(ResUri, ver, file.Name), file.Hash);
			string newPakPairKey = GetNewPakPairKey(localVerDirName, file.Name);
			AddToPakPairs(newPakPairKey, info, LatestPakPairs, order);
		}
	}

	private LocalFileInfo? GetFileInfoFromNewPakPairs(string dirName, string fileName)
	{
		string newPakPairKey = GetNewPakPairKey(dirName, fileName);
		if (LatestPakPairs.TryGetValue(newPakPairKey, out PakFilePair value))
		{
			if (fileName.EndsWith(EResFile.PAK.ToEnumString()))
			{
				return value.Pak;
			}
			if (fileName.EndsWith(EResFile.SIG.ToEnumString()))
			{
				return value.Sig;
			}
			if (fileName.EndsWith(EResFile.UTOC.ToEnumString()))
			{
				return value.Utoc;
			}
			if (fileName.EndsWith(EResFile.UCAS.ToEnumString()))
			{
				return value.Ucas;
			}
		}
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("file", fileName);
		buffer[1] = ("dirName", dirName);
		instance.Warn("manifest miss patch file!", buffer);
		return null;
	}

	private LocalFileInfo? ToDelOldFile(string fileName, string filePath)
	{
		LocalFileInfo localFileInfo = new LocalFileInfo(fileName, filePath, 0L);
		if (ChunkTool.IsRestartRequiredAfterHotPatchChunk(filePath))
		{
			return localFileInfo;
		}
		if (IsPreDownload)
		{
			return localFileInfo;
		}
		int num = fileName.LastIndexOf('.');
		if (num <= 0)
		{
			LauncherLog instance = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("fileName", fileName);
			buffer[1] = ("filePath", filePath);
			instance.Warn("ToDelOldFile: fileName has no extension, fallback to full name.", buffer);
			return null;
		}
		string key = fileName.Substring(0, num);
		AddToPakPairs(key, localFileInfo, OldPakPairs);
		return localFileInfo;
	}

	private void DeleteOldDir(string oldDir, bool isBase)
	{
		if (isBase)
		{
			if (!IsPreDownload && UBlueprintPathsLibrary.DirectoryExists(oldDir))
			{
				UKuroLauncherLibrary.DeleteDirectory(oldDir);
			}
			return;
		}
		TArray<string> files = UKuroStaticLibrary.GetFiles(oldDir, "");
		int num = files.Num();
		for (int i = 0; i < num; i++)
		{
			string text = files.Get(i);
			string filePath = oldDir + text;
			ToDelOldFile(text, filePath);
		}
	}

	private void CollectPakDownloadFiles(PakFilePair pakPair)
	{
		if (pakPair.Pak.GetSelfSize() != pakPair.Pak.ExpectSize)
		{
			pakPair.Pak.DeleteSelf();
			DownloadList.Add(pakPair.Pak);
		}
		if (pakPair.Sig != null && pakPair.Sig.GetSelfSize() != pakPair.Sig.ExpectSize)
		{
			pakPair.Sig.DeleteSelf();
			DownloadList.Add(pakPair.Sig);
		}
	}

	private void CollectDownloadFiles(bool isBase)
	{
		if (isBase)
		{
			foreach (KeyValuePair<string, PakFilePair> latestPakPair in LatestPakPairs)
			{
				string key = latestPakPair.Key;
				PakFilePair value = latestPakPair.Value;
				if (key.Contains("/Base/"))
				{
					CollectPakDownloadFiles(value);
				}
			}
			return;
		}
		foreach (KeyValuePair<string, PakFilePair> latestPakPair2 in LatestPakPairs)
		{
			string key2 = latestPakPair2.Key;
			PakFilePair value2 = latestPakPair2.Value;
			if (!key2.Contains("/Base/"))
			{
				CollectPakDownloadFiles(value2);
			}
		}
	}

	private void ClearDiffAndCollectDownload(PatchInfo patch, string oldDir, string newDir, bool isBase)
	{
		string text = (isBase ? VersionInfo.GetPackageVersion() : VersionInfo.LatestVersion);
		string dirName = (isBase ? "Base" : text);
		if (patch.DiffFile != null && patch.DiffFile.Size > 0)
		{
			LauncherFileLib.RemoveDownloadFile(PathMisc.GetDiffFilePath(VersionInfo.GetPackageVersion(), isBase ? "Base" : text, VersionInfo.GetResType(), patch.DiffFile.Name));
		}
		foreach (string newFile in patch.NewFiles)
		{
			LocalFileInfo fileInfoFromNewPakPairs = GetFileInfoFromNewPakPairs(dirName, newFile);
			if (fileInfoFromNewPakPairs != null && !fileInfoFromNewPakPairs.IsCompleteFile())
			{
				fileInfoFromNewPakPairs.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs);
			}
		}
		foreach (string modFile in patch.ModFiles)
		{
			if (!IsPreDownload)
			{
				if (isBase)
				{
					LauncherFileLib.RemoveDownloadFile(oldDir + modFile);
				}
				else
				{
					ToDelOldFile(modFile, oldDir + modFile);
				}
			}
			LocalFileInfo fileInfoFromNewPakPairs2 = GetFileInfoFromNewPakPairs(dirName, modFile);
			if (fileInfoFromNewPakPairs2 != null && !fileInfoFromNewPakPairs2.IsCompleteFile())
			{
				fileInfoFromNewPakPairs2.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs2);
			}
		}
		if (IsPreDownload)
		{
			return;
		}
		foreach (string delFile in patch.DelFiles)
		{
			if (isBase)
			{
				LauncherFileLib.RemoveDownloadFile(oldDir + delFile);
			}
			else
			{
				ToDelOldFile(delFile, oldDir + delFile);
			}
		}
		foreach (IdenticalPair sameFile in patch.SameFiles)
		{
			LocalFileInfo fileInfoFromNewPakPairs3 = GetFileInfoFromNewPakPairs(dirName, sameFile.DestFile);
			if (fileInfoFromNewPakPairs3 == null)
			{
				continue;
			}
			string text2 = oldDir + sameFile.SrcFile;
			RecordSameFileSource(fileInfoFromNewPakPairs3.FilePath, text2);
			LocalFileInfo localFileInfo = new LocalFileInfo(sameFile.SrcFile, text2, fileInfoFromNewPakPairs3.ExpectSize);
			if (isBase)
			{
				if (fileInfoFromNewPakPairs3.IsCompleteFile())
				{
					localFileInfo.DeleteAll();
				}
				else if (UBlueprintPathsLibrary.FileExists(text2))
				{
					UKuroLauncherLibrary.MoveFile(newDir + sameFile.DestFile, text2);
				}
				else if (!fileInfoFromNewPakPairs3.IsCompleteFile())
				{
					fileInfoFromNewPakPairs3.DeleteSelf();
					DownloadList.Add(fileInfoFromNewPakPairs3);
				}
			}
			else if (fileInfoFromNewPakPairs3.IsCompleteFile())
			{
				if (!localFileInfo.IsRestartRequiredAfterHotPatchChunk)
				{
					int num = sameFile.SrcFile.LastIndexOf('.');
					string key;
					if (num <= 0)
					{
						LauncherLog instance = LauncherLog.Instance;
						_003C_003Ey__InlineArray2<(string, object)> buffer = default;
						buffer[0] = ("srcFile", sameFile.SrcFile);
						buffer[1] = ("filePath", localFileInfo.FilePath);
						instance.Warn("AnalyzePatch: SrcFile has no extension, fallback to full name.", buffer);
						key = sameFile.SrcFile;
					}
					else
					{
						key = sameFile.SrcFile.Substring(0, num);
					}
					AddToPakPairs(key, localFileInfo, OldPakPairs);
				}
			}
			else if (localFileInfo.IsCompleteFile())
			{
				MoveOpParams.Add(new MoveParams(localFileInfo, fileInfoFromNewPakPairs3));
			}
			else if (!fileInfoFromNewPakPairs3.IsCompleteFile())
			{
				fileInfoFromNewPakPairs3.DeleteSelf();
				DownloadList.Add(fileInfoFromNewPakPairs3);
			}
		}
	}

	private void AnalyzePatch(Dictionary<string, List<PatchInfo>> remotePatchMap, string oldVersion, string latestVersion, bool bIsBase, bool bForceDownload = false, bool bRevert = false)
	{
		bool flag = oldVersion == latestVersion;
		LauncherLog instance = LauncherLog.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("bIsBase", bIsBase);
		buffer[1] = ("oldVersion", oldVersion);
		buffer[2] = ("latestVersion", latestVersion);
		buffer[3] = ("isSameVer", flag);
		buffer[4] = ("bForceDownload", bForceDownload);
		buffer[5] = ("bIsPreDownload", IsPreDownload);
		buffer[6] = ("map", remotePatchMap);
		instance.Info("begin analyze and print the info", buffer);
		if (flag)
		{
			LauncherLog instance2 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("res", VersionInfo.GetResType());
			buffer2[1] = ("preDownload", IsPreDownload);
			instance2.Info("collect all files if local is miss", buffer2);
			CollectDownloadFiles(bIsBase);
			return;
		}
		string resFileDir = PathMisc.GetResFileDir(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType());
		string resFileDir2 = PathMisc.GetResFileDir(bIsBase ? oldVersion : VersionInfo.GetPackageVersion(), bIsBase ? "Base" : oldVersion, VersionInfo.GetResType());
		if (!remotePatchMap.TryGetValue(oldVersion, out List<PatchInfo> value))
		{
			value = new List<PatchInfo>();
		}
		bool flag2 = (value.Count <= 0) | bForceDownload;
		LauncherLog instance3 = LauncherLog.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer3 = default;
		buffer3[0] = ("useDiff", !flag2);
		buffer3[1] = ("diffCount", value.Count);
		buffer3[2] = ("forceDownload", bForceDownload);
		buffer3[3] = ("res", VersionInfo.GetResType());
		buffer3[4] = ("preDownload", IsPreDownload);
		instance3.Info("1st. use bin patch or not?", buffer3);
		if (flag2)
		{
			if (value.Count <= 0)
			{
				LauncherLog instance4 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
				buffer4[0] = ("res", VersionInfo.GetResType());
				buffer4[1] = ("preDownload", IsPreDownload);
				instance4.Info("there is no diff info at remote. clear old dir and collect all new files.", buffer4);
				DeleteOldDir(resFileDir2, bIsBase);
				CollectDownloadFiles(bIsBase);
				return;
			}
			LauncherLog instance5 = LauncherLog.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
			buffer5[0] = ("res", VersionInfo.GetResType());
			buffer5[1] = ("preDownload", IsPreDownload);
			instance5.Info("force download, clear diff and collect miss files.", buffer5);
			{
				foreach (PatchInfo item in value)
				{
					ClearDiffAndCollectDownload(item, resFileDir2, resFileDir, bIsBase);
				}
				return;
			}
		}
		foreach (PatchInfo item2 in value)
		{
			_ = item2.Group;
			if (!item2.Group)
			{
				continue;
			}
			bool flag3 = true;
			int num = 0;
			Dictionary<string, LocalFileInfo> dictionary = new Dictionary<string, LocalFileInfo>();
			List<LocalFileInfo> list = new List<LocalFileInfo>();
			if (UBlueprintPathsLibrary.DirectoryExists(resFileDir2))
			{
				foreach (string modFile in item2.ModFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, modFile);
					if (fileInfoFromNewPakPairs == null)
					{
						continue;
					}
					dictionary[modFile] = fileInfoFromNewPakPairs;
					string filePath = resFileDir2 + modFile;
					LocalFileInfo localFileInfo = new LocalFileInfo(modFile, filePath, 0L);
					if (localFileInfo.IsCompleteFile())
					{
						num++;
						if (!localFileInfo.IsRestartRequiredAfterHotPatchChunk)
						{
							list.Add(localFileInfo);
						}
					}
				}
			}
			flag3 = num > 0;
			LauncherLog instance6 = LauncherLog.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer6 = default;
			buffer6[0] = ("useDiff", flag3);
			buffer6[1] = ("group", item2.GroupName);
			buffer6[2] = ("res", VersionInfo.GetResType());
			buffer6[3] = ("preDownload", IsPreDownload);
			instance6.Info("2nd. use bin patch or not in each group?", buffer6);
			if (!flag3)
			{
				LauncherLog instance7 = LauncherLog.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer7 = default;
				buffer7[0] = ("res", VersionInfo.GetResType());
				buffer7[1] = ("preDownload", IsPreDownload);
				instance7.Info("cant use diff, clear diff and collect miss files.", buffer7);
				ClearDiffAndCollectDownload(item2, resFileDir2, resFileDir, bIsBase);
				continue;
			}
			foreach (string newFile in item2.NewFiles)
			{
				LocalFileInfo fileInfoFromNewPakPairs2 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, newFile);
				if (fileInfoFromNewPakPairs2 != null)
				{
					dictionary[newFile] = fileInfoFromNewPakPairs2;
				}
			}
			long num2 = 0L;
			if (!IsPreDownload)
			{
				foreach (string delFile in item2.DelFiles)
				{
					string filePath2 = resFileDir2 + delFile;
					ToDelOldFile(delFile, filePath2);
				}
				foreach (IdenticalPair sameFile in item2.SameFiles)
				{
					LocalFileInfo fileInfoFromNewPakPairs3 = GetFileInfoFromNewPakPairs(bIsBase ? "Base" : latestVersion, sameFile.DestFile);
					if (fileInfoFromNewPakPairs3 == null)
					{
						continue;
					}
					string text = resFileDir2 + sameFile.SrcFile;
					RecordSameFileSource(fileInfoFromNewPakPairs3.FilePath, text);
					LocalFileInfo localFileInfo2 = new LocalFileInfo(sameFile.SrcFile, text, fileInfoFromNewPakPairs3.ExpectSize);
					if (fileInfoFromNewPakPairs3.IsCompleteFile())
					{
						localFileInfo2.DeleteAll();
					}
					else if (localFileInfo2.IsCompleteFile())
					{
						MoveOpParams.Add(new MoveParams(localFileInfo2, fileInfoFromNewPakPairs3));
						if (ChunkTool.IsRestartRequiredAfterHotPatchChunk(text))
						{
							num2 += fileInfoFromNewPakPairs3.ExpectSize;
						}
					}
					else
					{
						localFileInfo2.DeleteAll();
						fileInfoFromNewPakPairs3.DeleteSelf();
						DownloadList.Add(fileInfoFromNewPakPairs3);
					}
				}
			}
			if (item2.DiffFile != null && item2.DiffFile.Size > 0)
			{
				string diffFilePath = PathMisc.GetDiffFilePath(VersionInfo.GetPackageVersion(), bIsBase ? "Base" : latestVersion, VersionInfo.GetResType(), item2.DiffFile.Name);
				string resFileRoute = PathMisc.GetResFileRoute(ResUri, bRevert ? oldVersion : latestVersion, item2.DiffFile.Name);
				DestFileInfo destFileInfo = new DestFileInfo(item2.DiffFile.Name, diffFilePath, item2.DiffFile.Size, resFileRoute, item2.DiffFile.Hash);
				long num3 = 0L;
				List<LocalFileInfo> list2 = new List<LocalFileInfo>();
				foreach (LocalFileInfo value2 in dictionary.Values)
				{
					if (!value2.IsCompleteFile())
					{
						num3 += value2.ExpectSize;
						list2.Add(value2);
					}
				}
				if (!destFileInfo.IsCompleteFile() && num3 <= item2.DiffFile.Size)
				{
					foreach (LocalFileInfo item3 in list2)
					{
						DownloadList.Add(item3);
					}
					if (IsPreDownload)
					{
						continue;
					}
					foreach (LocalFileInfo item4 in list)
					{
						if (!item4.IsRestartRequiredAfterHotPatchChunk && UBlueprintPathsLibrary.FileExists(item4.FilePath))
						{
							UKuroLauncherLibrary.DeleteFile(item4.FilePath);
						}
					}
				}
				else
				{
					PatchOpParams.Add(new PatchParams(destFileInfo, resFileDir2, resFileDir, list, dictionary, num2, item2.NewRefSize));
				}
				continue;
			}
			foreach (LocalFileInfo value3 in dictionary.Values)
			{
				DownloadList.Add(value3);
			}
		}
	}

	private void ResetCache()
	{
		LatestVersion = VersionInfo.LatestVersion;
		ManifestRoute = "";
		ManifestSavePath = "";
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text.Json;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Common;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.ServerStorage;
using CSharpScript.Game.ServerStorage.Container;
using CSharpScript.Game.Ui;
using CSharpScript.Launcher.Update;
using CSharpScript.Launcher.Update.ResourceDiffUpdate;
using Cysharp.Threading.Tasks;
using Cysharp.Threading.Tasks.CompilerServices;
using UnrealEngine;

namespace CSharpScript.Game.Module.RoleLangCustomModel;

[Model(0)]
public class RoleLangCustomModel : ModelBase
{
	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CRequestServerVoiceData_003Ed__29 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		public RoleLangCustomModel _003C_003E4__this;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_0058: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0064: Unknown result type (might be due to invalid IL or missing references)
			//IL_0020: Unknown result type (might be due to invalid IL or missing references)
			//IL_0025: Unknown result type (might be due to invalid IL or missing references)
			//IL_0028: Unknown result type (might be due to invalid IL or missing references)
			//IL_002d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0041: Unknown result type (might be due to invalid IL or missing references)
			//IL_0042: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			RoleLangCustomModel roleLangCustomModel = _003C_003E4__this;
			try
			{
				Awaiter<bool> val;
				if (num == 0)
				{
					val = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
					goto IL_0073;
				}
				if (!roleLangCustomModel.HasCheckServer)
				{
					val = RoleController.Instance.RequestPlayerVoiceLanguage().GetAwaiter();
					if (!val.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CRequestServerVoiceData_003Ed__29>(ref val, ref this);
						return;
					}
					goto IL_0073;
				}
				goto end_IL_000e;
				IL_0073:
				val.GetResult();
				end_IL_000e:;
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	[StructLayout(LayoutKind.Auto)]
	[CompilerGenerated]
	private struct _003CUploadAllPlayerVoiceLanguage_003Ed__37 : IAsyncStateMachine
	{
		public int _003C_003E1__state;

		public AsyncUniTaskMethodBuilder _003C_003Et__builder;

		private Awaiter<bool> _003C_003Eu__1;

		private void MoveNext()
		{
			//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
			//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
			//IL_00d5: Unknown result type (might be due to invalid IL or missing references)
			//IL_008d: Unknown result type (might be due to invalid IL or missing references)
			//IL_0092: Unknown result type (might be due to invalid IL or missing references)
			//IL_0096: Unknown result type (might be due to invalid IL or missing references)
			//IL_009b: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
			int num = _003C_003E1__state;
			try
			{
				Awaiter<bool> val2;
				if (num != 0)
				{
					Dictionary<int, int>? obj = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
					List<RoleVoiceSetting> list = new List<RoleVoiceSetting>();
					Dictionary<int, int>.Enumerator enumerator = obj.GetEnumerator();
					try
					{
						while (enumerator.MoveNext())
						{
							var (roleId, voiceLanguage) = enumerator.Current;
							RoleVoiceSetting val = RoleVoiceSetting.Create();
							val.RoleId = roleId;
							val.VoiceLanguage = voiceLanguage;
							list.Add(val);
						}
					}
					finally
					{
						if (num < 0)
						{
							((IDisposable)enumerator/*cast due to constrained. prefix*/).Dispose();
						}
					}
					val2 = RoleController.Instance.RequestPlayerRoleVoiceSet(list).GetAwaiter();
					if (!val2.IsCompleted)
					{
						num = (_003C_003E1__state = 0);
						_003C_003Eu__1 = val2;
						_003C_003Et__builder.AwaitUnsafeOnCompleted<Awaiter<bool>, _003CUploadAllPlayerVoiceLanguage_003Ed__37>(ref val2, ref this);
						return;
					}
				}
				else
				{
					val2 = _003C_003Eu__1;
					_003C_003Eu__1 = default;
					num = (_003C_003E1__state = -1);
				}
				val2.GetResult();
			}
			catch (Exception exception)
			{
				_003C_003E1__state = -2;
				_003C_003Et__builder.SetException(exception);
				return;
			}
			_003C_003E1__state = -2;
			_003C_003Et__builder.SetResult();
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

	public int RoleViewRoleId;

	public bool CanSetCustom;

	public bool NeedCoverAllPlayer;

	private bool StartLoadingInited;

	private readonly Dictionary<int, int> ServerVoiceData = new Dictionary<int, int>();

	private bool HasCheckServer;

	private bool HasConfirm;

	private RoleLangCustomUpdateManager UpdateManager;

	private readonly UiMask ConfirmViewMask = new UiMask();

	private const string ConfirmMaskTag = "RoleLangNetConfirmPop";

	private static RoleLangCustomModel? _Instance;

	public static RoleLangCustomModel Instance => _Instance;

	protected override bool OnInit()
	{
		UpdateManager = new RoleLangCustomUpdateManager();
		UpdateManager.Init();
		return true;
	}

	protected override bool OnClear()
	{
		UpdateManager.Clear();
		return true;
	}

	public RoleLangCustomUpdateManager GetUpdateManager()
	{
		return UpdateManager;
	}

	public bool CheckPackageAudioDownloading(int audioType)
	{
		string audioCodeById = GameSettingsManager.Instance.GetAudioCodeById(audioType);
		if (StringUtils.IsBlank(audioCodeById))
		{
			return false;
		}
		return LanguageUpdateManager.Instance.GetUpdater(audioCodeById)?.IsDownloading ?? false;
	}

	public List<RoleInstance> GetRoleList()
	{
		List<RoleInstance> list = new List<RoleInstance>();
		RoleInstance[] roleList = RoleModel.Instance.GetRoleList();
		foreach (RoleInstance roleInstance in roleList)
		{
			if (!StringUtils.IsBlank(RoleConfig.Instance.GetRoleLangStateGroup(roleInstance.GetRoleId())))
			{
				list.Add(roleInstance);
			}
		}
		return list;
	}

	public bool GetCanSetCustom()
	{
		return CanSetCustom;
	}

	public bool GetStartLoadingInited()
	{
		return StartLoadingInited;
	}

	public bool NeedDeleteButton()
	{
		if (ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceDownloadEnable())
		{
			return GameSettingsManager.Instance.IsValid(EFunction.VOICEPACKMANAGER);
		}
		return false;
	}

	public void CheckAndApplyPlayerVoiceAll()
	{
		//IL_01a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_01ad: Unknown result type (might be due to invalid IL or missing references)
		bool global = LocalStorage.GetGlobal(ELocalStorageGlobalKey.RoleLangCustomNeedCover, defaultValue: false);
		string packageAudio = LanguageSystem.Instance.PackageAudio;
		int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(packageAudio);
		Dictionary<int, int> dictionary = CleanLegacyRoleVoiceMap(LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>());
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray7<(string, object)> buffer = default;
		buffer[0] = ("coverAll", global);
		buffer[1] = ("CanSetCustom", CanSetCustom);
		buffer[2] = ("StartLoadingInited", StartLoadingInited);
		buffer[3] = ("NeedCoverAllPlayer", NeedCoverAllPlayer);
		buffer[4] = ("packageAudioCode", packageAudio);
		buffer[5] = ("packageLangType", languageTypeByAudioCode);
		buffer[6] = ("roleVoiceMap", JsonSerializer.Serialize(dictionary));
		instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice CheckAndApplyPlayerVoiceAll 进入", (ReadOnlySpan<(string, object)>)buffer);
		LocalStorage.SetGlobal(ELocalStorageGlobalKey.RoleLangCustomNeedCover, value: false);
		if (global)
		{
			NeedCoverAllPlayer = true;
			Log.Instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice CheckAndApplyPlayerVoiceAll 命中 coverAll，转交 ApplyPlayerVoiceAll", default(ReadOnlySpan<(string, object)>));
			ApplyPlayerVoiceAll();
			return;
		}
		StartLoadingInited = true;
		int num = languageTypeByAudioCode;
		IReadOnlyList<RoleInfo> readOnlyList = RoleConfig.Instance.GetRoleListByType(ERoleType.Common) ?? new List<RoleInfo>();
		Dictionary<int, int> dictionary2 = dictionary;
		List<int> list = new List<int>();
		foreach (RoleInfo item in readOnlyList)
		{
			RoleInfo current = item;
			int realId = GetRealId(current.Id);
			int langIndex = (dictionary2.ContainsKey(realId) ? dictionary2[realId] : num);
			bool flag = CheckAudioPackageValid(new RoleLangCustomLangPackageInfo
			{
				RoleId = current.Id,
				LangIndex = langIndex
			});
			ApplyPlayerVoice(current.Id, !flag);
			if (!flag)
			{
				list.Add(current.Id);
			}
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
		buffer2[0] = ("allRoleCount", readOnlyList.Count);
		buffer2[1] = ("coverRoleCount", list.Count);
		buffer2[2] = ("coverRoleList", JsonSerializer.Serialize(list));
		buffer2[3] = ("fallbackLangType", num);
		instance2.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice CheckAndApplyPlayerVoiceAll 完成", (ReadOnlySpan<(string, object)>)buffer2);
		if (list.Count > 0)
		{
			SystemSettingLogReport(num, ERoleLangLogReportType.NoResource, list.Count == readOnlyList.Count);
		}
	}

	private Dictionary<int, int> CleanLegacyRoleVoiceMap(Dictionary<int, int> roleMap)
	{
		bool flag = false;
		Dictionary<int, int> dictionary = new Dictionary<int, int>();
		foreach (var (key, num3) in roleMap)
		{
			try
			{
				LanguageSystem.Instance.GetLanguageDefineByType(num3);
			}
			catch
			{
				flag = true;
				continue;
			}
			dictionary[key] = num3;
		}
		if (flag)
		{
			Log.Instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice 清理旧格式 RoleVoiceMap", default(ReadOnlySpan<(string, object)>));
			LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleVoiceMap, dictionary);
		}
		return dictionary;
	}

	public bool CheckAudioPackageValid(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Invalid comparison between Unknown and I4
		if (!UKuroLauncherLibrary.NeedHotPatch() || !ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceDownloadEnable())
		{
			return true;
		}
		return (int)UpdateManager.GetDownloadStatus(info) == 2;
	}

	public void ApplyPlayerVoiceAll()
	{
		//IL_0133: Unknown result type (might be due to invalid IL or missing references)
		//IL_0138: Unknown result type (might be due to invalid IL or missing references)
		//IL_019d: Unknown result type (might be due to invalid IL or missing references)
		//IL_01a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_02d2: Unknown result type (might be due to invalid IL or missing references)
		string packageAudio = LanguageSystem.Instance.PackageAudio;
		int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(packageAudio);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("CanSetCustom", CanSetCustom);
		buffer[1] = ("StartLoadingInited", StartLoadingInited);
		buffer[2] = ("NeedCoverAllPlayer", NeedCoverAllPlayer);
		buffer[3] = ("packageAudioCode", packageAudio);
		buffer[4] = ("packageLangType", languageTypeByAudioCode);
		instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice ApplyPlayerVoiceAll 进入", (ReadOnlySpan<(string, object)>)buffer);
		if (!GetCanSetCustom())
		{
			Log.Instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice ApplyPlayerVoiceAll 提前退出：CanSetCustom 为 false", default(ReadOnlySpan<(string, object)>));
			return;
		}
		bool needCoverAllPlayer = NeedCoverAllPlayer;
		NeedCoverAllPlayer = false;
		IReadOnlyList<RoleInfo> readOnlyList = RoleConfig.Instance.GetRoleListByType(ERoleType.Common) ?? new List<RoleInfo>();
		if (needCoverAllPlayer)
		{
			ClearAllMark();
		}
		foreach (RoleInfo item in readOnlyList)
		{
			RoleInfo current = item;
			ApplyPlayerVoice(current.Id, needCoverAllPlayer);
		}
		if (StartLoadingInited)
		{
			Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
			List<RoleVoiceSetting> list = new List<RoleVoiceSetting>();
			HashSet<int> hashSet = new HashSet<int>();
			foreach (RoleInfo item2 in readOnlyList)
			{
				RoleInfo current2 = item2;
				int id = current2.Id;
				int realId = GetRealId(id);
				if (!dictionary.ContainsKey(realId) && !hashSet.Contains(realId) && (RoleModel.Instance.IsMainRole(id) || RoleModel.Instance.GetRoleDataById(id) != null))
				{
					RoleVoiceSetting val = RoleVoiceSetting.Create();
					val.RoleId = realId;
					int languageTypeByAudioCode2 = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
					val.VoiceLanguage = languageTypeByAudioCode2;
					list.Add(val);
					hashSet.Add(realId);
				}
			}
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
			buffer2[0] = ("needCoverAll", needCoverAllPlayer);
			buffer2[1] = ("allRoleCount", readOnlyList.Count);
			buffer2[2] = ("uploadCount", list.Count);
			instance2.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice ApplyPlayerVoiceAll 上报服务器", (ReadOnlySpan<(string, object)>)buffer2);
			RoleController.Instance.RequestPlayerRoleVoiceSet(list);
		}
		else
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("needCoverAll", needCoverAllPlayer);
			buffer3[1] = ("allRoleCount", readOnlyList.Count);
			instance3.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice ApplyPlayerVoiceAll 跳过上报：StartLoadingInited 为 false", (ReadOnlySpan<(string, object)>)buffer3);
		}
		StartLoadingInited = true;
		int num = languageTypeByAudioCode;
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
		buffer4[0] = ("langType", num);
		buffer4[1] = ("needCoverAll", needCoverAllPlayer);
		instance4.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice ApplyPlayerVoiceAll 完成", (ReadOnlySpan<(string, object)>)buffer4);
		SystemSettingLogReport(num, ERoleLangLogReportType.Player, needCoverAllPlayer);
	}

	public void GetServerVoiceData(IEnumerable<RoleVoice> serverData)
	{
		ServerVoiceData.Clear();
		foreach (RoleVoice serverDatum in serverData)
		{
			ServerVoiceData[serverDatum.RoleId] = serverDatum.VoiceId;
		}
		HasCheckServer = true;
	}

	public bool CheckServerVoiceDataSame(bool fromSettingAll = false)
	{
		if (HasConfirm || (HasCheckServer && ServerVoiceData.Count == 0))
		{
			return true;
		}
		bool flag = false;
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>();
		ServerStorageSet serverStorageSet = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet;
		if (hashSet.Count != serverStorageSet.Size())
		{
			flag = true;
		}
		else
		{
			foreach (int item in hashSet)
			{
				if (!serverStorageSet.Has(item))
				{
					flag = true;
					break;
				}
			}
		}
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
		if (!flag)
		{
			foreach (int item2 in serverStorageSet.GetContainer())
			{
				if (!ServerVoiceData.ContainsKey(item2))
				{
					flag = true;
					break;
				}
				if (!dictionary.ContainsKey(item2))
				{
					flag = true;
					break;
				}
				int num = ServerVoiceData[item2];
				if (dictionary[item2] != num)
				{
					flag = true;
					break;
				}
			}
		}
		if (!flag)
		{
			HasConfirm = true;
			return true;
		}
		if (CloudGameManager.Instance.IsCloudGame)
		{
			OnClickedConfirmConfirm();
			return true;
		}
		ConfirmViewMask.SetMask("RoleLangNetConfirmPop", value: true);
		UiManager.Instance.OpenView(EUiViewName.RoleLangNetConfirmPop, fromSettingAll, (bool _, int viewId) =>
		{
			if (!fromSettingAll && UiManager.Instance.GetViewByName(EUiViewName.RoleRootView) != null)
			{
				UiManager.Instance.GetViewByName(EUiViewName.RoleRootView).AddChildViewById(viewId);
			}
			else if (fromSettingAll && UiManager.Instance.GetViewByName(EUiViewName.RoleLangCustomView) != null)
			{
				UiManager.Instance.GetViewByName(EUiViewName.RoleLangCustomView).AddChildViewById(viewId);
			}
			ConfirmViewMask.SetMask("RoleLangNetConfirmPop", value: false);
		});
		return false;
	}

	public List<IRoleLangCustomLangPackageInfo> CheckNoResourceInfo()
	{
		List<IRoleLangCustomLangPackageInfo> list = new List<IRoleLangCustomLangPackageInfo>();
		HashSet<int> hashSet = new HashSet<int>();
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
		foreach (int item in (ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet).GetContainer())
		{
			if (hashSet.Contains(item) || !ServerVoiceData.ContainsKey(item))
			{
				continue;
			}
			int num = ServerVoiceData[item];
			if (!dictionary.ContainsKey(item) || dictionary[item] != num)
			{
				int roleIdByRealId = GetRoleIdByRealId(item);
				RoleLangCustomLangPackageInfo roleLangCustomLangPackageInfo = new RoleLangCustomLangPackageInfo
				{
					RoleId = roleIdByRealId,
					LangIndex = num
				};
				if (!CheckAudioPackageValid(roleLangCustomLangPackageInfo))
				{
					list.Add(roleLangCustomLangPackageInfo);
					hashSet.Add(item);
				}
			}
		}
		return list;
	}

	protected int GetRealId(int roleId)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		int result = roleId;
		if (RoleModel.Instance.IsMainRole(roleId))
		{
			MainRoleConfig value = RoleConfig.Instance.GetMainRoleById(roleId).Value;
			result = value.Gender;
		}
		return result;
	}

	protected int GetRoleIdByRealId(int realRoleId)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		if (realRoleId != 0 && realRoleId != 1)
		{
			return realRoleId;
		}
		MainRoleConfig val = RoleConfig.Instance.GetMainRoleByGender((LoginDefine.ELoginSex)realRoleId)[0];
		return val.Id;
	}

	public void OnClickedConfirmClose()
	{
		//IL_00a9: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_0153: Unknown result type (might be due to invalid IL or missing references)
		//IL_0177: Unknown result type (might be due to invalid IL or missing references)
		HasConfirm = true;
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
		List<RoleVoiceSetting> list = new List<RoleVoiceSetting>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (var (roleId, voiceLanguage) in dictionary)
		{
			RoleVoiceSetting val = RoleVoiceSetting.Create();
			val.RoleId = roleId;
			val.VoiceLanguage = voiceLanguage;
			list.Add(val);
		}
		foreach (RoleInfo item in RoleConfig.Instance.GetRoleListByType(ERoleType.Common) ?? new List<RoleInfo>())
		{
			RoleInfo current = item;
			int id = current.Id;
			int realId = GetRealId(id);
			if (!dictionary.ContainsKey(realId) && !hashSet.Contains(realId) && (RoleModel.Instance.IsMainRole(id) || RoleModel.Instance.GetRoleInstanceById(id) != null))
			{
				RoleVoiceSetting val2 = RoleVoiceSetting.Create();
				val2.RoleId = realId;
				int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
				val2.VoiceLanguage = languageTypeByAudioCode;
				list.Add(val2);
				hashSet.Add(realId);
			}
		}
		UniTaskExtensions.Forget(UniTaskExtensions.ContinueWith<bool>(RoleController.Instance.RequestPlayerRoleVoiceSet(list), (Action<bool>)((bool value) =>
		{
			if (value)
			{
				HashSet<int> values = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>();
				(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet).Overwrite(values);
			}
		})));
	}

	public void OnClickedConfirmConfirm()
	{
		//IL_00d8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		HasConfirm = true;
		HashSet<int> hashSet = new HashSet<int>((ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet).GetContainer());
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleLangCustomRecord, hashSet);
		foreach (int item in hashSet)
		{
			int lang = ServerVoiceData[item];
			int roleIdByRealId = GetRoleIdByRealId(item);
			RoleLangSetVoiceParam playerVoice = new RoleLangSetVoiceParam
			{
				RoleId = roleIdByRealId,
				Lang = lang,
				NeedRequest = false,
				IsCustom = true,
				IsCover = false
			};
			SetPlayerVoice(playerVoice);
		}
		int languageTypeByAudioCode = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
		foreach (RoleInfo item2 in RoleConfig.Instance.GetRoleListByType(ERoleType.Common) ?? new List<RoleInfo>())
		{
			RoleInfo current2 = item2;
			int id = current2.Id;
			if (!hashSet.Contains(GetRealId(id)))
			{
				RoleLangSetVoiceParam playerVoice2 = new RoleLangSetVoiceParam
				{
					RoleId = id,
					Lang = languageTypeByAudioCode,
					NeedRequest = false,
					IsCustom = false,
					IsCover = true
				};
				SetPlayerVoice(playerVoice2);
			}
		}
		EventSystem.Instance.Emit(EEventName.RoleLangCustomRefresh, -1);
	}

	[AsyncStateMachine(typeof(_003CRequestServerVoiceData_003Ed__29))]
	public UniTask RequestServerVoiceData()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		_003CRequestServerVoiceData_003Ed__29 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E4__this = this;
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CRequestServerVoiceData_003Ed__29>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public void ApplyPlayerVoice(int roleId, bool cover = false)
	{
		if (!StringUtils.IsBlank(RoleConfig.Instance.GetRoleLangStateGroup(roleId)))
		{
			if (cover)
			{
				RoleLangSetVoiceParam playerVoice = new RoleLangSetVoiceParam
				{
					RoleId = roleId,
					Lang = LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio),
					NeedRequest = false,
					IsCustom = false,
					IsCover = true
				};
				SetPlayerVoice(playerVoice);
			}
			else
			{
				int realId = GetRealId(roleId);
				Dictionary<int, int> player = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap);
				int lang = ((player != null && player.ContainsKey(realId)) ? player[realId] : LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio));
				RoleLangSetVoiceParam playerVoice2 = new RoleLangSetVoiceParam
				{
					RoleId = roleId,
					Lang = lang,
					NeedRequest = false,
					IsCustom = false,
					IsCover = cover
				};
				SetPlayerVoice(playerVoice2);
			}
		}
	}

	public void SetPlayerVoice(IRoleLangSetVoiceParam param)
	{
		//IL_018c: Unknown result type (might be due to invalid IL or missing references)
		int roleId = param.RoleId;
		bool needRequest = param.NeedRequest;
		bool isCustom = param.IsCustom;
		bool isCover = param.IsCover;
		string roleLangStateGroup = RoleConfig.Instance.GetRoleLangStateGroup(roleId);
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
		if (!StringUtils.IsBlank(roleLangStateGroup))
		{
			if (isCustom)
			{
				MarkRoleNeedCustom(roleId);
			}
			else if (isCover)
			{
				RemoveRoleMark(roleId);
			}
			int lang = param.Lang;
			int realId = GetRealId(roleId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray4<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("languageCode", lang);
			buffer[2] = ("isCustom", isCustom);
			buffer[3] = ("isCover", isCover);
			instance.Info((ELogModule)63, (ELogAuthor)78, "PlayerVoice 切换语音", (ReadOnlySpan<(string, object)>)buffer);
			if (isCustom)
			{
				dictionary[realId] = lang;
			}
			else if (isCover)
			{
				dictionary.Remove(realId);
			}
			LanguageDefine languageDefineByType = LanguageSystem.Instance.GetLanguageDefineByType(lang);
			AudioSystem.Instance.SetState(roleLangStateGroup, languageDefineByType.AudioCode, false);
			if (isCustom | isCover)
			{
				LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleVoiceMap, dictionary);
			}
			RoleVoiceSetting val = RoleVoiceSetting.Create();
			val.RoleId = realId;
			val.VoiceLanguage = GetRoleLangType(roleId);
			if (needRequest)
			{
				RoleController.Instance.RequestPlayerRoleVoiceSet(new List<RoleVoiceSetting> { val });
			}
			EventSystem.Instance.Emit(EEventName.RoleLangCustomRefresh, roleId);
		}
	}

	public void MarkRoleNeedCustom(int roleId)
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>();
		ServerStorageSet obj = ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet;
		int realId = GetRealId(roleId);
		hashSet.Add(realId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleLangCustomRecord, hashSet);
		obj.Add(realId);
	}

	public void RemoveRoleMark(int roleId)
	{
		HashSet<int> hashSet = LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>();
		int realId = GetRealId(roleId);
		hashSet.Remove(realId);
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleLangCustomRecord, hashSet);
		if (HasConfirm)
		{
			(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet).Remove(realId);
		}
	}

	public bool CheckIsMark(int roleId)
	{
		return (LocalStorage.GetPlayer<HashSet<int>>(ELocalStoragePlayerKey.RoleLangCustomRecord) ?? new HashSet<int>()).Contains(GetRealId(roleId));
	}

	public void ClearAllMark()
	{
		LocalStorage.SetPlayer(ELocalStoragePlayerKey.RoleLangCustomRecord, new HashSet<int>());
		(ServerStorageModel.Instance.Get((EClientStorageSystemIdType)54) as ServerStorageSet).Overwrite(new HashSet<int>());
	}

	public int GetRoleLangType(int roleId)
	{
		if (StringUtils.IsBlank(RoleConfig.Instance.GetRoleLangStateGroup(roleId)))
		{
			return LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
		}
		Dictionary<int, int> dictionary = LocalStorage.GetPlayer<Dictionary<int, int>>(ELocalStoragePlayerKey.RoleVoiceMap) ?? new Dictionary<int, int>();
		int realId = GetRealId(roleId);
		int num = (dictionary.ContainsKey(realId) ? dictionary[realId] : (-1));
		if (num == -1)
		{
			return LanguageSystem.Instance.GetLanguageTypeByAudioCode(LanguageSystem.Instance.PackageAudio);
		}
		return num;
	}

	[AsyncStateMachine(typeof(_003CUploadAllPlayerVoiceLanguage_003Ed__37))]
	public UniTask UploadAllPlayerVoiceLanguage()
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		_003CUploadAllPlayerVoiceLanguage_003Ed__37 obj = default;
		obj._003C_003Et__builder = AsyncUniTaskMethodBuilder.Create();
		obj._003C_003E1__state = -1;
		obj._003C_003Et__builder.Start<_003CUploadAllPlayerVoiceLanguage_003Ed__37>(ref obj);
		return obj._003C_003Et__builder.Task;
	}

	public ELanguageDownloadStatus GetDownloadStatus(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		if (!UKuroLauncherLibrary.NeedHotPatch() || !ResourceDiffUpdaterManager.Instance.VoiceModule.IsVoiceDownloadEnable())
		{
			return (ELanguageDownloadStatus)2;
		}
		return UpdateManager.GetDownloadStatus(info);
	}

	public List<int> GetDownloadProgress(int roleId, int langType)
	{
		return UpdateManager.GetDownloadProgress(new RoleLangCustomLangPackageInfo
		{
			RoleId = roleId,
			LangIndex = langType
		});
	}

	public void StartDownloading(IRoleLangCustomLangPackageInfo info)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UpdateManager.StartDownload(info);
	}

	public void PauseDownloading(IRoleLangCustomLangPackageInfo info)
	{
		UpdateManager.PauseDownload(info);
	}

	public void StartDownloadingList(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		UpdateManager.StartDownloadList(infoList);
	}

	public void PauseDownloadingList()
	{
		UpdateManager.PauseDownloadList();
	}

	public bool IsListDownloading()
	{
		return UpdateManager.IsListDownloading();
	}

	public void DeletePackageList(List<IRoleLangCustomLangPackageInfo> infoList)
	{
		UpdateManager.DeletePackageList(infoList);
	}

	public bool CheckSpaceEnough(IRoleLangCustomLangPackageInfo info)
	{
		string packageName = UpdateManager.GetPackageName(info);
		string text = UKuroLauncherLibrary.GameSavedDir();
		long num = 0L;
		UKuroLauncherLibrary.GetTotalAndFreeSpace(text, ref num);
		long num2 = num;
		long num3 = 0L;
		ResPackageInfo roleVoiceInfo = ResPackageInfo.GetRoleVoiceInfo(packageName);
		if (roleVoiceInfo != null)
		{
			(long, long) tuple = roleVoiceInfo.CalculateSavedSizeAndTotalSize();
			long item = tuple.Item1;
			num3 = tuple.Item2 - item;
		}
		return num2 >= num3 + 10485760;
	}

	public int PlayVoiceOnSetVoice(int roleId)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		RoleDataBase roleDataById = RoleModel.Instance.GetRoleDataById(roleId);
		Nullable roleConfig = AudioConfig.Instance.GetRoleConfig(roleDataById.GetRoleSkinId());
		AudioSystem instance = AudioSystem.Instance;
		RoleSkinAudio value = roleConfig.Value;
		return instance.PostEvent(value.JoinTeamEvent);
	}

	public void SystemSettingLogReport(int lang, ERoleLangLogReportType type, bool isAll)
	{
		RoleLangCustomSettingEvent roleLangCustomSettingEvent = new RoleLangCustomSettingEvent();
		roleLangCustomSettingEvent.i_language = lang;
		roleLangCustomSettingEvent.i_way = (int)type;
		roleLangCustomSettingEvent.i_cover = (isAll ? 1 : 2);
		LogReportController.Instance.LogReport(roleLangCustomSettingEvent);
	}

	public static RoleLangCustomModel GetOrCreateInstance()
	{
		if (_Instance == null)
		{
			CreateInstance();
		}
		return _Instance;
	}

	public static bool CreateInstance()
	{
		if (_Instance != null)
		{
			return true;
		}
		_Instance = new RoleLangCustomModel();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static RoleLangCustomModel()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

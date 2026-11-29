using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;
using CSharpScript.Game.Ui;
using Google.Protobuf;

[Controller(0)]
public class ActivityNewPlayerSupportActivityV2Controller : ActivityControllerBase
{
	private const int TrialRoleHelpId = 465;

	private ActivityNewPlayerSupportActivityV2Data? ActivityDataInternal;

	[StaticVariableRuleIgnore]
	private static readonly GachaDefine.EGachaViewType[] GachaPoolUpRoleCollectViewTypeList;

	private static ActivityNewPlayerSupportActivityV2Controller? _Instance;

	public ActivityNewPlayerSupportActivityV2Data? ActivityData => ActivityDataInternal;

	public static ActivityNewPlayerSupportActivityV2Controller Instance => _Instance;

	public static void ReportEntranceClick(ENewPlayerSupportEntrance entrance)
	{
		NewPlayerSupportEntranceClickLogEvent newPlayerSupportEntranceClickLogEvent = new NewPlayerSupportEntranceClickLogEvent();
		newPlayerSupportEntranceClickLogEvent.i_entrance_id = (int)entrance;
		LogReportController.Instance.LogReport(newPlayerSupportEntranceClickLogEvent);
	}

	public static PayShopJumpParam ResolveWeekCardShopJumpParam()
	{
		List<int> payShopTabIdList = PayShopModel.Instance.GetPayShopTabIdList(PayShopDefine.EPayShopTabType.NewPlayerShop);
		if (payShopTabIdList.Count == 0)
		{
			return new PayShopJumpParam
			{
				PayShopId = PayShopDefine.EPayShopTabType.Recommend,
				SwitchId = 0
			};
		}
		return new PayShopJumpParam
		{
			PayShopId = PayShopDefine.EPayShopTabType.NewPlayerShop,
			SwitchId = ((payShopTabIdList.Count <= 0) ? 1 : payShopTabIdList[0])
		};
	}

	protected override void OnRegisterNetEvent()
	{
		Net.Instance.Register((ENotifyMessageId)25849, (Action<IMessage, CallbackStatus>)OnTrialRoleUpdateNotify);
		Net.Instance.Register((ENotifyMessageId)27279, (Action<IMessage, CallbackStatus>)OnGachaRoleUpdateNotify);
	}

	protected override void OnUnRegisterNetEvent()
	{
		Net.Instance.UnRegister((ENotifyMessageId)25849);
		Net.Instance.UnRegister((ENotifyMessageId)27279);
	}

	protected override void OnOpenView(ActivityBaseData data)
	{
	}

	protected override string OnGetActivityResource(ActivityBaseData data)
	{
		return "UiItem_NewcomerPrivilege";
	}

	protected override ActivitySubViewBase OnCreateSubPageComponent(ActivityBaseData data)
	{
		return new ActivitySubViewNewPlayerSupportActivityV2();
	}

	protected override ActivityBaseData OnCreateActivityData(ActivityData data)
	{
		ActivityDataInternal = new ActivityNewPlayerSupportActivityV2Data();
		return ActivityDataInternal;
	}

	protected override bool OnGetIsOpeningActivityRelativeView()
	{
		return UiManager.Instance.IsViewOpen(EUiViewName.ActivityNewPlayerSupportTrialRoleView);
	}

	public void RequestTrialRoleLvUp(int trialRoleId)
	{
		NewPlayerSupportTrialRoleLvUpV2Request val = NewPlayerSupportTrialRoleLvUpV2Request.Create();
		val.TrialRoleId = trialRoleId;
		Net.Instance.Call((ERequestMessageId)21931, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			NewPlayerSupportTrialRoleLvUpV2Response val2 = (NewPlayerSupportTrialRoleLvUpV2Response)msg;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 22927);
				}
				else
				{
					ActivityData?.UpdateActivatedTrialRole(val2.RoleId, val2.CurUseRoleInfo);
				}
			}
		}), 0);
	}

	public void RequestSetCurUseTrialRole(int trialRoleId, Action<int> callback)
	{
		NewPlayerSupportSetCurUseTrialRoleV2Request val = NewPlayerSupportSetCurUseTrialRoleV2Request.Create();
		val.TrialRoleId = trialRoleId;
		Net.Instance.Call((ERequestMessageId)27127, (IMessage)(object)val, (Action<IMessage, CallbackStatus>)((IMessage? msg, CallbackStatus? _) =>
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0007: Expected Obj, but got Unknown
			//IL_000c: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			NewPlayerSupportSetCurUseTrialRoleV2Response val2 = (NewPlayerSupportSetCurUseTrialRoleV2Response)msg;
			if (val2 != null)
			{
				if ((int)val2.Code != 0)
				{
					ErrorCodeController.Instance.OpenErrorCodeTipView(val2.Code, 15454);
				}
				else
				{
					ActivityData?.UpdateCurUseTrialRole(val2.RoleId, val2.CurUseRoleInfo);
					callback(val2.RoleId);
				}
			}
		}), 0);
	}

	public void OpenTrialRoleView(int? selectedGroupId = null)
	{
		NewPlayerSupportTrialRoleViewModel newPlayerSupportTrialRoleViewModel = new NewPlayerSupportTrialRoleViewModel(ETrialRoleType.NewbieSupportTrialV2, ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleIcon") ?? "", ConfigCommonParamById.GetStringConfig("NewPlayerSupportTrialRoleTitle") ?? "", 465, selectedGroupId);
		newPlayerSupportTrialRoleViewModel.SetRequestTrialRoleLvUpFunc(RequestTrialRoleLvUp);
		newPlayerSupportTrialRoleViewModel.SetRequestSetCurUseTrialRoleFunc(RequestSetCurUseTrialRole);
		newPlayerSupportTrialRoleViewModel.SetTrialRoleGroupUnlockDesc(GetTrialRoleUnlockDesc());
		UiManager.Instance.OpenView(EUiViewName.ActivityNewPlayerSupportTrialRoleView, newPlayerSupportTrialRoleViewModel);
	}

	public void OpenAdventureV2View()
	{
		INewPlayerAdventureV2ViewOpenData param = new INewPlayerAdventureV2ViewOpenData
		{
			RoleIdList = CollectAdventureV2RoleIds()
		};
		UiManager.Instance.OpenView(EUiViewName.NewPlayerAdventureV2View, param);
	}

	public List<int> GetGachaPoolUpRoleForPanel()
	{
		return GetGachaPoolUpRole();
	}

	public List<int> CollectAdventureV2RoleIds()
	{
		HashSet<int> hashSet = new HashSet<int>();
		List<int> list = new List<int>();
		List<int> sourceRoleIds = FormationModel.Instance?.CurrentFormationData?.RoleIdList ?? new List<int>();
		AppendUniqueAdventureRoleIds(sourceRoleIds, list, hashSet);
		List<int> list2 = new List<int>();
		AppendUniqueAdventureRoleIds(GetGachaPoolUpRole(), list2, hashSet);
		List<int> list3 = new List<int>();
		RoleInstance[] array = RoleModel.Instance?.GetRoleListWithoutMainRole() ?? Array.Empty<RoleInstance>();
		for (int i = 0; i < array.Length; i++)
		{
			int roleId = array[i].GetRoleId();
			if (!IsInvalidAdventureRoleId(roleId) && !hashSet.Contains(roleId))
			{
				hashSet.Add(roleId);
				list3.Add(roleId);
			}
		}
		list3.Sort(SortByLevelQualityId);
		List<int> list4 = new List<int>();
		list4.AddRange(list2);
		list4.AddRange(list);
		list4.AddRange(list3);
		return list4;
	}

	private void AppendUniqueAdventureRoleIds(IEnumerable<int> sourceRoleIds, List<int> targetBucket, HashSet<int> seenRoleIds)
	{
		foreach (int sourceRoleId in sourceRoleIds)
		{
			if (!IsInvalidAdventureRoleId(sourceRoleId) && !seenRoleIds.Contains(sourceRoleId))
			{
				seenRoleIds.Add(sourceRoleId);
				targetBucket.Add(sourceRoleId);
			}
		}
	}

	private bool IsInvalidAdventureRoleId(int roleId)
	{
		if (roleId <= 0)
		{
			return true;
		}
		RoleModel instance = RoleModel.Instance;
		if (instance != null && instance.IsMainRole(roleId))
		{
			return true;
		}
		return RoleUtils.IsTrialRole(roleId);
	}

	private int SortByLevelQualityId(int roleIdA, int roleIdB)
	{
		int adventureRoleLevel = GetAdventureRoleLevel(roleIdA);
		int adventureRoleLevel2 = GetAdventureRoleLevel(roleIdB);
		if (adventureRoleLevel != adventureRoleLevel2)
		{
			return adventureRoleLevel2 - adventureRoleLevel;
		}
		int adventureRoleQualityId = GetAdventureRoleQualityId(roleIdA);
		int adventureRoleQualityId2 = GetAdventureRoleQualityId(roleIdB);
		if (adventureRoleQualityId != adventureRoleQualityId2)
		{
			return adventureRoleQualityId2 - adventureRoleQualityId;
		}
		return roleIdA - roleIdB;
	}

	private int GetAdventureRoleLevel(int roleId)
	{
		return (RoleModel.Instance?.GetRoleDataById(roleId))?.GetLevelData().GetLevel() ?? 0;
	}

	private int GetAdventureRoleQualityId(int roleId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable roleConfig = RoleConfig.Instance.GetRoleConfig(roleId);
		if (!roleConfig.HasValue)
		{
			return 0;
		}
		RoleInfo value = roleConfig.Value;
		return value.QualityId;
	}

	private List<int> GetGachaPoolUpRole()
	{
		Dictionary<GachaDefine.EGachaViewType, List<int>> dictionary = CreateGachaPoolUpRoleBucketMap();
		ProtoGachaInfo[] gachaInfoArray = GachaModel.Instance.GachaInfoArray;
		if (gachaInfoArray == null || gachaInfoArray.Length == 0)
		{
			return new List<int>();
		}
		ProtoGachaInfo[] array = gachaInfoArray;
		for (int i = 0; i < array.Length; i++)
		{
			ProtoGachaPoolInfo[] array2 = array[i].GetValidPoolList() ?? Array.Empty<ProtoGachaPoolInfo>();
			foreach (ProtoGachaPoolInfo protoGachaPoolInfo in array2)
			{
				TryCollectGachaPoolUpRole(protoGachaPoolInfo.Id, dictionary);
			}
		}
		int num = ActivityData?.NewPlayerPoolFinalGachaRoleId ?? 0;
		if (num > 0 && dictionary.TryGetValue(GachaDefine.EGachaViewType.NewPlayerCustom, out var value))
		{
			value.Add(num);
		}
		return GetSortedGachaPoolUpRoleList(dictionary);
	}

	private Dictionary<GachaDefine.EGachaViewType, List<int>> CreateGachaPoolUpRoleBucketMap()
	{
		Dictionary<GachaDefine.EGachaViewType, List<int>> dictionary = new Dictionary<GachaDefine.EGachaViewType, List<int>>();
		GachaDefine.EGachaViewType[] gachaPoolUpRoleCollectViewTypeList = GachaPoolUpRoleCollectViewTypeList;
		foreach (GachaDefine.EGachaViewType key in gachaPoolUpRoleCollectViewTypeList)
		{
			dictionary[key] = new List<int>();
		}
		return dictionary;
	}

	private void TryCollectGachaPoolUpRole(int poolId, Dictionary<GachaDefine.EGachaViewType, List<int>> roleBucketMap)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		Nullable gachaViewInfo = GachaConfig.Instance.GetGachaViewInfo(poolId);
		if (!gachaViewInfo.HasValue)
		{
			return;
		}
		GachaViewInfo value = gachaViewInfo.Value;
		GachaDefine.EGachaViewType type = (GachaDefine.EGachaViewType)value.Type;
		if (!roleBucketMap.TryGetValue(type, out List<int> value2))
		{
			return;
		}
		Nullable gachaPoolConfig = GachaConfig.Instance.GetGachaPoolConfig(poolId);
		if (gachaPoolConfig.HasValue)
		{
			ActivityRegressModel instance = ActivityRegressModel.Instance;
			GachaPool value3 = gachaPoolConfig.Value;
			ProtoGachaPoolInfo validGachaPool = instance.GetValidGachaPool(value3.GachaId);
			int num = (((validGachaPool?.PreviewIdList.Length ?? 0) > 0) ? validGachaPool.PreviewIdList[0] : 0);
			if (num > 0)
			{
				value2.Add(num);
			}
		}
	}

	private List<int> GetSortedGachaPoolUpRoleList(Dictionary<GachaDefine.EGachaViewType, List<int>> roleBucketMap)
	{
		List<int> list = new List<int>();
		HashSet<int> seenRoleIds = new HashSet<int>();
		GachaDefine.EGachaViewType[] gachaPoolUpRoleCollectViewTypeList = GachaPoolUpRoleCollectViewTypeList;
		foreach (GachaDefine.EGachaViewType key in gachaPoolUpRoleCollectViewTypeList)
		{
			if (roleBucketMap.TryGetValue(key, out List<int> value) && value.Count > 0)
			{
				value.Sort(SortByLevelQualityId);
				AppendUniqueAdventureRoleIds(value, list, seenRoleIds);
			}
		}
		return list;
	}

	private Dictionary<int, string> GetTrialRoleUnlockDesc()
	{
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		Dictionary<int, string> dictionary = new Dictionary<int, string>();
		int num = ActivityData?.Id ?? 0;
		if (num > 0)
		{
			foreach (NewPlayerSupV2Trial item in ConfigNewPlayerSupV2TrialByActivityId.GetConfigList(num, true) ?? Array.Empty<NewPlayerSupV2Trial>())
			{
				NewPlayerSupV2Trial current = item;
				Nullable conditionGroupConfig = ConditionConfig.Instance.GetConditionGroupConfig(current.ConditionGroup);
				object obj;
				if (!conditionGroupConfig.HasValue)
				{
					obj = null;
				}
				else
				{
					ConditionGroup valueOrDefault = conditionGroupConfig.GetValueOrDefault();
					obj = valueOrDefault.HintText;
				}
				string value = (string)obj;
				if (!string.IsNullOrEmpty(value))
				{
					dictionary[current.TrialRoleGroupId] = value;
				}
			}
		}
		if (dictionary.Count <= 0)
		{
			return ActivityNewPlayerSupportConfig.Instance.GetTrialRoleUnlockDesc();
		}
		return dictionary;
	}

	private void OnTrialRoleUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewPlayerSupportActivityTrialRoleUpdateV2Notify val = (NewPlayerSupportActivityTrialRoleUpdateV2Notify)msg;
		if (val.ActivityId != ActivityData?.Id)
		{
			return;
		}
		foreach (int item in val.TrialRoleId)
		{
			if (val.CurUseRoleInfo != null && val.CurUseRoleInfo.RoleId == item)
			{
				ActivityData?.UpdateActivatedTrialRole(item, val.CurUseRoleInfo);
			}
			else
			{
				ActivityData?.UpdateActivatedTrialRole(item, null);
			}
		}
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, ActivityData?.Id ?? 0);
	}

	private void OnGachaRoleUpdateNotify(IMessage? msg, CallbackStatus? status)
	{
		//IL_0001: Unknown result type (might be due to invalid IL or missing references)
		//IL_0007: Expected Obj, but got Unknown
		NewPlayerSupportV2GachaRoleUpdateNotify val = (NewPlayerSupportV2GachaRoleUpdateNotify)msg;
		if (val.ActivityId == ActivityData?.Id)
		{
			ActivityData?.UpdateDeduplicateGachaRoleIds((IReadOnlyList<int>)val.DeduplicateGachaRoleIds);
		}
	}

	public static ActivityNewPlayerSupportActivityV2Controller GetOrCreateInstance()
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
		_Instance = new ActivityNewPlayerSupportActivityV2Controller();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static ActivityNewPlayerSupportActivityV2Controller()
	{
		GachaPoolUpRoleCollectViewTypeList = new GachaDefine.EGachaViewType[4]
		{
			GachaDefine.EGachaViewType.RoleUp,
			GachaDefine.EGachaViewType.CarnivalRole,
			GachaDefine.EGachaViewType.CyberRole,
			GachaDefine.EGachaViewType.OldCarnivalRole
		};
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

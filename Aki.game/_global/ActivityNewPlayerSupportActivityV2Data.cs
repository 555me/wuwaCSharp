using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.RoleUi;

public class ActivityNewPlayerSupportActivityV2Data : ActivityBaseData
{
	private const int CacheKeyWeekCardClicked = 1;

	private const int CacheKeyGiftPackClicked = 2;

	private const int CacheKeyGachaClicked = 3;

	private const int CacheKeyLivenessClicked = 4;

	private Nullable ActivityConfig;

	private NewPlayerSupportActivityV2Pb? V2Data;

	private readonly Dictionary<int, NewPlayerSupV2Trial> TrialDisplayConfigMap = new Dictionary<int, NewPlayerSupV2Trial>();

	public TrialRoleGroupData? CurUseTrialRoleData => TrialRoleModel.Instance.GetCurUseTrialRole(ETrialRoleType.NewbieSupportTrialV2);

	public long NbWeekCardEndShowTime
	{
		get
		{
			NewPlayerSupportActivityV2Pb? v2Data = V2Data;
			if (v2Data == null)
			{
				return 0L;
			}
			return v2Data.NbWeekCardEndShowTime;
		}
	}

	public long NbGiftPackEndShowTime
	{
		get
		{
			NewPlayerSupportActivityV2Pb? v2Data = V2Data;
			if (v2Data == null)
			{
				return 0L;
			}
			return v2Data.NbGiftPackEndShowTime;
		}
	}

	public long NbGachaEndShowTime
	{
		get
		{
			NewPlayerSupportActivityV2Pb? v2Data = V2Data;
			if (v2Data == null)
			{
				return 0L;
			}
			return v2Data.NbGachaEndShowTime;
		}
	}

	public long NbLivenessEndShowTime
	{
		get
		{
			NewPlayerSupportActivityV2Pb? v2Data = V2Data;
			if (v2Data == null)
			{
				return 0L;
			}
			return v2Data.NbLivenessEndShowTime;
		}
	}

	public int NewPlayerPoolFinalGachaRoleId
	{
		get
		{
			NewPlayerSupportActivityV2Pb? v2Data = V2Data;
			if (v2Data == null)
			{
				return 0;
			}
			return v2Data.NewPlayerPoolFinalGachaRoleId;
		}
	}

	protected override void PhraseEx(ActivityData data)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		Nullable activityConfig = ConfigNewPlayerSupportActivityV2ById.GetConfig(Id, true);
		if (!activityConfig.HasValue)
		{
			IReadOnlyList<NewPlayerSupportActivityV2> configList = ConfigNewPlayerSupportActivityV2All.GetConfigList(true);
			if (configList != null && configList.Count > 0)
			{
				activityConfig = configList[0];
			}
		}
		ActivityConfig = activityConfig;
		InitTrialDisplayConfig();
		V2Data = data.NewPlayerSupportActivityV2Pb;
		if (V2Data != null)
		{
			ParseTrialRoles((IEnumerable<NewTrialRoleInfo>)V2Data.TrialRoleInfoList);
			ParseCurUseTrialRole(V2Data.CurUseTrialRoleId, V2Data.CurUseRoleInfo);
		}
	}

	public void UpdateCurUseTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		TrialRoleModel.Instance.SetCurUseTrialRole(trialRoleId, trialRoleInfo);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateActivatedTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		TrialRoleModel.Instance.SaveTrialRoleUnlockRedDotById(trialRoleId, isUnlock: true);
		TrialRoleModel.Instance.SetGroupTrialRoleId(trialRoleId, trialRoleInfo);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	public void UpdateDeduplicateGachaRoleIds(IReadOnlyList<int> roleIds)
	{
		if (V2Data != null)
		{
			V2Data.DeduplicateGachaRoleIds.Clear();
			V2Data.DeduplicateGachaRoleIds.AddRange((IEnumerable<int>)roleIds);
			EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
		}
	}

	public void MarkWeekCardEntranceClicked()
	{
		SaveEntranceClicked(1);
	}

	public void MarkGiftPackEntranceClicked()
	{
		SaveEntranceClicked(2);
	}

	public void MarkGachaEntranceClicked()
	{
		SaveEntranceClicked(3);
	}

	public void MarkLivenessEntranceClicked()
	{
		SaveEntranceClicked(4);
	}

	public long GetDisplayRemainEndTime()
	{
		return Math.Max(Math.Max(Math.Max(NbWeekCardEndShowTime, NbGiftPackEndShowTime), Math.Max(NbGachaEndShowTime, NbLivenessEndShowTime)), EndShowTime);
	}

	public int[] GetConfiguredGachaIds()
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activityConfig = ref ActivityConfig;
		object obj;
		if (!activityConfig.HasValue)
		{
			obj = null;
		}
		else
		{
			NewPlayerSupportActivityV2 valueOrDefault = activityConfig.GetValueOrDefault();
			obj = valueOrDefault.GetGachaIdsArray();
		}
		if (obj == null)
		{
			obj = Array.Empty<int>();
		}
		return (int[])obj;
	}

	public int? GetGachaOpenTabIdOrDefault()
	{
		int[] configuredGachaIds = GetConfiguredGachaIds();
		if (configuredGachaIds.Length == 0)
		{
			return null;
		}
		if (configuredGachaIds.Length >= 2)
		{
			int num = configuredGachaIds[0];
			int num2 = configuredGachaIds[1];
			bool flag = GachaModel.Instance.GetGachaInfo(num) != null;
			bool flag2 = GachaModel.Instance.GetGachaInfo(num2) != null;
			if (flag)
			{
				return num;
			}
			if (flag2)
			{
				return num2;
			}
		}
		return configuredGachaIds[0];
	}

	public (string RolePathResourceId, string BgPathResourceId)? GetCurrentTrialRoleDisplayResourceIds()
	{
		int num = CurUseTrialRoleData?.TrialRoleId ?? 0;
		int num2 = CurUseTrialRoleData?.TrialRoleGroupId ?? 0;
		if (num == 0 || num2 == 0)
		{
			return null;
		}
		if (!TrialDisplayConfigMap.TryGetValue(num2, out var value))
		{
			return null;
		}
		return (value.RolePathMale ?? string.Empty, value.RoleBgPathMale ?? string.Empty);
	}

	public bool GetTrialRoleEntranceRedDotState()
	{
		return IsTrialRoleEntranceRedDot();
	}

	public bool GetWeekCardEntranceRedDotState()
	{
		return IsWeekCardEntranceRedDot();
	}

	public bool GetGiftPackEntranceRedDotState()
	{
		return IsGiftPackEntranceRedDot();
	}

	public bool GetGachaEntranceRedDotState()
	{
		return IsGachaEntranceRedDot();
	}

	public bool GetLivenessEntranceRedDotState()
	{
		return IsLivenessEntranceRedDot();
	}

	public override bool GetExDataRedPointShowState()
	{
		return IsTrialRoleEntranceRedDot();
	}

	protected override bool GetExDataFinishShowState()
	{
		return false;
	}

	private void ParseCurUseTrialRole(int trialRoleId, roleInfo? trialRoleInfo)
	{
		if (RoleUtils.IsTrialRole(trialRoleId))
		{
			TrialRoleModel.Instance.SetCurUseTrialRole(trialRoleId, trialRoleInfo);
		}
	}

	private void ParseTrialRoles(IEnumerable<NewTrialRoleInfo> roleList)
	{
		//IL_00e3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		List<ITrialRoleCreateData> list = new List<ITrialRoleCreateData>();
		HashSet<int> hashSet = new HashSet<int>();
		foreach (NewTrialRoleInfo role in roleList)
		{
			list.Add(new TrialRoleCreateData
			{
				TrialRoleId = role.TrialRoleId,
				IsUnlocked = true
			});
			int? num = TrialRoleConfig.Instance?.GetTrialRoleGroupId(role.TrialRoleId);
			if (num.HasValue)
			{
				hashSet.Add(num.Value);
			}
		}
		Dictionary<int, List<TrialRoleInfo>> dictionary = TrialRoleConfig.Instance?.GetTrialRoleAllConfigByType(ETrialRoleType.NewbieSupportTrialV2);
		if (dictionary != null)
		{
			foreach (KeyValuePair<int, List<TrialRoleInfo>> item in dictionary)
			{
				int key = item.Key;
				List<TrialRoleInfo> value = item.Value;
				if (!hashSet.Contains(key) && value.Count > 0)
				{
					TrialRoleCreateData trialRoleCreateData = new TrialRoleCreateData();
					TrialRoleInfo val = value[0];
					trialRoleCreateData.TrialRoleId = val.Id;
					trialRoleCreateData.IsUnlocked = false;
					list.Add(trialRoleCreateData);
				}
			}
		}
		TrialRoleModel.Instance.AddTrialRoles(list);
	}

	private bool IsTrialRoleEntranceRedDot()
	{
		return TrialRoleModel.Instance.GetDataListByType(ETrialRoleType.NewbieSupportTrialV2).Exists((TrialRoleGroupData role) => TrialRoleModel.Instance.GetTrialRoleUnlockRedDotById(role.TrialRoleGroupId));
	}

	private bool IsLivenessEntranceRedDot()
	{
		if (IsLivenessEntranceUnlocked())
		{
			return !IsEntranceClicked(4);
		}
		return false;
	}

	private bool IsLivenessEntranceUnlocked()
	{
		return FunctionModel.Instance.IsOpen(10023005);
	}

	private bool IsWeekCardEntranceRedDot()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activityConfig = ref ActivityConfig;
		int? continueDays;
		NewPlayerSupportActivityV2 valueOrDefault;
		if (!activityConfig.HasValue)
		{
			continueDays = null;
		}
		else
		{
			valueOrDefault = activityConfig.GetValueOrDefault();
			continueDays = valueOrDefault.WeekCardContinueDays;
		}
		ref Nullable activityConfig2 = ref ActivityConfig;
		object ids;
		if (!activityConfig2.HasValue)
		{
			ids = null;
		}
		else
		{
			valueOrDefault = activityConfig2.GetValueOrDefault();
			ids = valueOrDefault.GetWeekCardIdsArray();
		}
		if (IsEntranceAvailable(continueDays, (int[]?)ids, NbWeekCardEndShowTime > 0))
		{
			return !IsEntranceClicked(1);
		}
		return false;
	}

	private bool IsGiftPackEntranceRedDot()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activityConfig = ref ActivityConfig;
		int? continueDays;
		NewPlayerSupportActivityV2 valueOrDefault;
		if (!activityConfig.HasValue)
		{
			continueDays = null;
		}
		else
		{
			valueOrDefault = activityConfig.GetValueOrDefault();
			continueDays = valueOrDefault.PayGiftsContinueDays;
		}
		ref Nullable activityConfig2 = ref ActivityConfig;
		object ids;
		if (!activityConfig2.HasValue)
		{
			ids = null;
		}
		else
		{
			valueOrDefault = activityConfig2.GetValueOrDefault();
			ids = valueOrDefault.GetPayGiftsArray();
		}
		if (IsEntranceAvailable(continueDays, (int[]?)ids, NbGiftPackEndShowTime > 0))
		{
			return !IsEntranceClicked(2);
		}
		return false;
	}

	private bool IsGachaEntranceRedDot()
	{
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		ref Nullable activityConfig = ref ActivityConfig;
		int? continueDays;
		NewPlayerSupportActivityV2 valueOrDefault;
		if (!activityConfig.HasValue)
		{
			continueDays = null;
		}
		else
		{
			valueOrDefault = activityConfig.GetValueOrDefault();
			continueDays = valueOrDefault.GachaContinueDays;
		}
		ref Nullable activityConfig2 = ref ActivityConfig;
		object ids;
		if (!activityConfig2.HasValue)
		{
			ids = null;
		}
		else
		{
			valueOrDefault = activityConfig2.GetValueOrDefault();
			ids = valueOrDefault.GetGachaIdsArray();
		}
		if (IsEntranceAvailable(continueDays, (int[]?)ids, NbGachaEndShowTime > 0))
		{
			return !IsEntranceClicked(3);
		}
		return false;
	}

	private void SaveEntranceClicked(int cacheKey)
	{
		ActivityModel.Instance.SaveActivityData(Id, cacheKey, 0, 0, 1);
		EventSystem.Instance.Emit(EEventName.RefreshCommonActivityRedDot, Id);
	}

	private bool IsEntranceClicked(int cacheKey)
	{
		return ActivityModel.Instance.GetActivityCacheData(Id, 0, cacheKey, 0, 0) == 1;
	}

	private bool IsEntranceAvailable(int? continueDays, int[]? ids, bool serverUnlocked)
	{
		if (!CheckIfInShowTime())
		{
			return false;
		}
		if (serverUnlocked)
		{
			return true;
		}
		if (!continueDays.HasValue || ids == null || ids.Length == 0)
		{
			return false;
		}
		return GetOpenedDays() >= Math.Max(continueDays.Value, 1);
	}

	private int GetOpenedDays()
	{
		if (BeginShowTime <= 0)
		{
			return 0;
		}
		return (int)(Math.Max(TimeUtil.Instance.GetServerTime() - (double)BeginShowTime, 0.0) / (double)TimeUtil.Instance.OneDaySeconds) + 1;
	}

	private void InitTrialDisplayConfig()
	{
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		TrialDisplayConfigMap.Clear();
		foreach (NewPlayerSupV2Trial item in ConfigNewPlayerSupV2TrialByActivityId.GetConfigList(Id, true) ?? Array.Empty<NewPlayerSupV2Trial>())
		{
			NewPlayerSupV2Trial current = item;
			TrialDisplayConfigMap[current.TrialRoleGroupId] = current;
		}
	}
}

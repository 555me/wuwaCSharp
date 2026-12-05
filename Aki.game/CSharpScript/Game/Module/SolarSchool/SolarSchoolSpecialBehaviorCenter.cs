using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityAction;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolSpecialBehaviorCenter : Singleton
{
	private readonly Dictionary<int, long> AppearConditionHandleMap = new Dictionary<int, long>();

	private int ActivityId;

	private bool IsUnlockedLastRefresh;

	private static SolarSchoolSpecialBehaviorCenter? _instance;

	private SolarSchoolPlayerData PlayerData => SolarSchoolGamePlayModel.Instance.PlayerData;

	public static SolarSchoolSpecialBehaviorCenter Instance
	{
		get
		{
			if (_instance == null)
			{
				_instance = new SolarSchoolSpecialBehaviorCenter();
				((Singleton)_instance).OnInit();
			}
			return _instance;
		}
	}

	public void Init(int activityId)
	{
		UnwatchAppearConditions();
		ActivityId = activityId;
		IsUnlockedLastRefresh = false;
		ValidateAppearDayConfig();
		ValidateFinishDeadlineConfig();
		RefreshAppear();
	}

	public void End()
	{
		UnwatchAppearConditions();
		ActivityId = 0;
		IsUnlockedLastRefresh = false;
	}

	public void RestoreFromSave(int activityId)
	{
		UnwatchAppearConditions();
		ActivityId = activityId;
		IsUnlockedLastRefresh = IsUnlocked();
		ValidateAppearDayConfig();
		ValidateFinishDeadlineConfig();
		RefreshAppear();
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray3<(string, object)> buffer = default;
		buffer[0] = ("activityId", activityId);
		buffer[1] = ("监听数", AppearConditionHandleMap.Count);
		buffer[2] = ("存档读入记录数", PlayerData.GetSpecialStateCount());
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 读档重建特批运行态", (ReadOnlySpan<(string, object)>)buffer);
	}

	public void OnDayStart(int dayIndex)
	{
		RefreshAppear();
		if (IsUnlocked())
		{
			CheckDeadline(dayIndex);
		}
	}

	public bool IsUnlocked()
	{
		return SolarSchoolGamePlayModel.Instance.IsFunctionUnlocked(ESolarSchoolFunction.Special);
	}

	private void RefreshAppear()
	{
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnlocked())
		{
			UnwatchAppearConditions();
			IsUnlockedLastRefresh = false;
			return;
		}
		if (!IsUnlockedLastRefresh)
		{
			IsUnlockedLastRefresh = true;
			ValidateUnlockTooLate();
		}
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (specialRow.HasValue)
			{
				UpdateAppear(specialRow.Value);
			}
		}
	}

	private void UpdateAppear(SolarSchoolBehavior row)
	{
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0107: Unknown result type (might be due to invalid IL or missing references)
		int behaviorId = row.BehaviorId;
		if (GetState(behaviorId) != ESolarSchoolSpecialState.None)
		{
			return;
		}
		if (IsAcceptDeadlinePassed(row, SolarSchoolGamePlayModel.Instance.TimeData.DayIndex))
		{
			if (AppearConditionHandleMap.ContainsKey(behaviorId))
			{
				UnregisterAppear(behaviorId);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", behaviorId);
				buffer[1] = ("acceptDeadline", row.AcceptDeadline);
				instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批到接取截止日仍未出现，停止监听出现条件", (ReadOnlySpan<(string, object)>)buffer);
			}
			return;
		}
		if (AppearConditionHandleMap.TryGetValue(behaviorId, out var value))
		{
			if (ActivityConditionCenter.Instance.TryGetCondition(value, out ActivityConditionBase _))
			{
				return;
			}
			AppearConditionHandleMap.Remove(behaviorId);
		}
		if (!IsAppearDayReached(row))
		{
			return;
		}
		if (row.ShowConditionGroupId == 0 || ActivityConditionCenter.Instance.CheckGroup(row.ShowConditionGroupId))
		{
			OnAppearHit(behaviorId);
			return;
		}
		long num = ActivityConditionCenter.Instance.RegisterGroup(row.ShowConditionGroupId, () =>
		{
			OnAppearConditionReached(behaviorId);
		});
		if (num == 0L)
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("behaviorId", behaviorId);
			buffer2[1] = ("showConditionGroupId", row.ShowConditionGroupId);
			instance2.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 特批注册出现监听失败，请检查条件是否可监听及条件构建日志", (ReadOnlySpan<(string, object)>)buffer2);
		}
		else
		{
			AppearConditionHandleMap[behaviorId] = num;
		}
	}

	private void OnAppearConditionReached(int behaviorId)
	{
		AppearConditionHandleMap.Remove(behaviorId);
		OnAppearHit(behaviorId);
	}

	private void OnAppearHit(int behaviorId)
	{
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ea: Unknown result type (might be due to invalid IL or missing references)
		if (GetState(behaviorId) == ESolarSchoolSpecialState.None)
		{
			PlayerData.SetSpecialState(behaviorId, ESolarSchoolSpecialState.Appeared);
			UnregisterAppear(behaviorId);
			Nullable specialRow = GetSpecialRow(behaviorId);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", behaviorId);
			ref(string, object) reference = ref buffer[1];
			int num;
			SolarSchoolBehavior valueOrDefault;
			if (!specialRow.HasValue)
			{
				num = 0;
			}
			else
			{
				valueOrDefault = specialRow.GetValueOrDefault();
				num = valueOrDefault.BindRoleId;
			}
			reference = ("bindRoleId", num);
			ref(string, object) reference2 = ref buffer[2];
			int num2;
			if (!specialRow.HasValue)
			{
				num2 = 0;
			}
			else
			{
				valueOrDefault = specialRow.GetValueOrDefault();
				num2 = valueOrDefault.DeliverEntry;
			}
			reference2 = ("deliverEntry", (ESolarSchoolDeliverEntry)num2);
			ref(string, object) reference3 = ref buffer[3];
			int num3;
			if (!specialRow.HasValue)
			{
				num3 = 0;
			}
			else
			{
				valueOrDefault = specialRow.GetValueOrDefault();
				num3 = valueOrDefault.AppearDay;
			}
			reference3 = ("appearDay", num3);
			buffer[4] = ("dayIndex", SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
			instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批出现", (ReadOnlySpan<(string, object)>)buffer);
		}
	}

	private void UnregisterAppear(int behaviorId)
	{
		if (AppearConditionHandleMap.Remove(behaviorId, out var value))
		{
			ActivityConditionCenter.Instance.Unregister(value);
		}
	}

	private void UnwatchAppearConditions()
	{
		long[] array = new long[AppearConditionHandleMap.Count];
		AppearConditionHandleMap.Values.CopyTo(array, 0);
		AppearConditionHandleMap.Clear();
		long[] array2 = array;
		foreach (long uniqueId in array2)
		{
			ActivityConditionCenter.Instance.Unregister(uniqueId);
		}
	}

	private void CheckDeadline(int dayIndex)
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (specialRow.HasValue && GetState(allSpecialBehaviorId) == ESolarSchoolSpecialState.Appeared && IsAcceptDeadlinePassed(specialRow.Value, dayIndex))
			{
				PlayerData.SetSpecialState(allSpecialBehaviorId, ESolarSchoolSpecialState.Failed);
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", allSpecialBehaviorId);
				ref(string, object) reference = ref buffer[1];
				SolarSchoolBehavior value = specialRow.Value;
				reference = ("acceptDeadline", value.AcceptDeadline);
				buffer[2] = ("dayIndex", dayIndex);
				instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批未接取即过期", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public List<SolarSchoolActionBase> SettleDeadlineFailures(int dayIndex)
	{
		//IL_0121: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Unknown result type (might be due to invalid IL or missing references)
		//IL_014d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0152: Unknown result type (might be due to invalid IL or missing references)
		//IL_0197: Unknown result type (might be due to invalid IL or missing references)
		//IL_019c: Unknown result type (might be due to invalid IL or missing references)
		//IL_01aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_01af: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolActionBase> list = new List<SolarSchoolActionBase>();
		if (!IsUnlocked())
		{
			return list;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (!specialRow.HasValue || GetState(allSpecialBehaviorId) != ESolarSchoolSpecialState.Accepted)
			{
				continue;
			}
			int finishDeadline = GetFinishDeadline(allSpecialBehaviorId);
			if (finishDeadline <= 0 || dayIndex < finishDeadline)
			{
				continue;
			}
			PlayerData.SetSpecialState(allSpecialBehaviorId, ESolarSchoolSpecialState.Failed);
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray6<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", allSpecialBehaviorId);
			buffer[1] = ("finishDeadline", finishDeadline);
			buffer[2] = ("dayIndex", dayIndex);
			buffer[3] = ("完成次数", GetFinishedCount(allSpecialBehaviorId));
			ref(string, object) reference = ref buffer[4];
			SolarSchoolBehavior value = specialRow.Value;
			reference = ("需要次数", value.FinishCount);
			ref(string, object) reference2 = ref buffer[5];
			value = specialRow.Value;
			reference2 = ("failAction", value.FailAction);
			instance2.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批到期未完成，判失败", (ReadOnlySpan<(string, object)>)buffer);
			SolarSchoolActionBase solarSchoolActionBase = instance.CreateAction(EActivityActionType.SolarSchoolPopup, SolarSchoolPopupAction.CreateEventPopupParams(ESolarSchoolPopupId.SpecialBehaviorFail, allSpecialBehaviorId));
			if (solarSchoolActionBase != null)
			{
				list.Add(solarSchoolActionBase);
			}
			value = specialRow.Value;
			if (value.FailAction != 0)
			{
				value = specialRow.Value;
				SolarSchoolActionBase solarSchoolActionBase2 = instance.CreateAction(value.FailAction);
				if (solarSchoolActionBase2 != null)
				{
					list.Add(solarSchoolActionBase2);
				}
			}
		}
		return list;
	}

	private bool IsAcceptDeadlinePassed(SolarSchoolBehavior row, int dayIndex)
	{
		if (row.AcceptDeadline > 0)
		{
			return dayIndex > row.AcceptDeadline;
		}
		return false;
	}

	private bool IsAppearDayReached(SolarSchoolBehavior row)
	{
		if (row.AppearDay > 0)
		{
			return SolarSchoolGamePlayModel.Instance.TimeData.DayIndex >= row.AppearDay;
		}
		return true;
	}

	private void ValidateAppearDayConfig()
	{
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_006b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ef: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f4: Unknown result type (might be due to invalid IL or missing references)
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (!specialRow.HasValue)
			{
				continue;
			}
			SolarSchoolBehavior value = specialRow.Value;
			if (value.AppearDay <= 0)
			{
				continue;
			}
			value = specialRow.Value;
			if (value.AcceptDeadline > 0)
			{
				value = specialRow.Value;
				int appearDay = value.AppearDay;
				value = specialRow.Value;
				if (appearDay > value.AcceptDeadline)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("behaviorId", allSpecialBehaviorId);
					ref(string, object) reference = ref buffer[1];
					value = specialRow.Value;
					reference = ("appearDay", value.AppearDay);
					ref(string, object) reference2 = ref buffer[2];
					value = specialRow.Value;
					reference2 = ("acceptDeadline", value.AcceptDeadline);
					instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：出现日晚于接取截止日，该特批永远不会出现", (ReadOnlySpan<(string, object)>)buffer);
				}
			}
		}
	}

	private void ValidateFinishDeadlineConfig()
	{
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_00bc: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ed: Unknown result type (might be due to invalid IL or missing references)
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0120: Unknown result type (might be due to invalid IL or missing references)
		//IL_0175: Unknown result type (might be due to invalid IL or missing references)
		//IL_017a: Unknown result type (might be due to invalid IL or missing references)
		int totalDay = SolarSchoolGamePlayModel.Instance.TotalDay;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (!specialRow.HasValue)
			{
				continue;
			}
			SolarSchoolBehavior value = specialRow.Value;
			if (value.FinishDeadline <= 0)
			{
				continue;
			}
			value = specialRow.Value;
			int finishDeadline = value.FinishDeadline;
			value = specialRow.Value;
			if (finishDeadline < value.AcceptDeadline)
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", allSpecialBehaviorId);
				ref(string, object) reference = ref buffer[1];
				value = specialRow.Value;
				reference = ("finishDeadline", value.FinishDeadline);
				ref(string, object) reference2 = ref buffer[2];
				value = specialRow.Value;
				reference2 = ("acceptDeadline", value.AcceptDeadline);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：完成截止日早于接取截止日", (ReadOnlySpan<(string, object)>)buffer);
			}
			if (totalDay > 0)
			{
				value = specialRow.Value;
				if (value.FinishDeadline > totalDay)
				{
					Log instance2 = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
					buffer2[0] = ("behaviorId", allSpecialBehaviorId);
					ref(string, object) reference3 = ref buffer2[1];
					value = specialRow.Value;
					reference3 = ("finishDeadline", value.FinishDeadline);
					buffer2[2] = ("totalDay", totalDay);
					instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：完成截止日超过总天数", (ReadOnlySpan<(string, object)>)buffer2);
				}
			}
		}
	}

	private void ValidateUnlockTooLate()
	{
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Unknown result type (might be due to invalid IL or missing references)
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (specialRow.HasValue && GetState(allSpecialBehaviorId) == ESolarSchoolSpecialState.None && IsAcceptDeadlinePassed(specialRow.Value, dayIndex))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer = default;
				buffer[0] = ("behaviorId", allSpecialBehaviorId);
				ref(string, object) reference = ref buffer[1];
				SolarSchoolBehavior value = specialRow.Value;
				reference = ("acceptDeadline", value.AcceptDeadline);
				buffer[2] = ("解锁日", dayIndex);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：特批功能解锁晚于接取截止日，该特批永远不会出现", (ReadOnlySpan<(string, object)>)buffer);
			}
		}
	}

	public ESolarSchoolSpecialState GetState(int behaviorId)
	{
		return PlayerData.GetSpecialState(behaviorId);
	}

	public bool TryMarkFinished(int behaviorId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d2: Unknown result type (might be due to invalid IL or missing references)
		if (GetState(behaviorId) != ESolarSchoolSpecialState.Accepted)
		{
			return false;
		}
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (specialRow.HasValue)
		{
			SolarSchoolBehavior value = specialRow.Value;
			if (value.FinishCount > 0)
			{
				int finishedCount = GetFinishedCount(behaviorId);
				value = specialRow.Value;
				if (finishedCount >= value.FinishCount)
				{
					PlayerData.SetSpecialState(behaviorId, ESolarSchoolSpecialState.Finished);
					SolarSchoolGamePlayModel.Instance.SummaryRecordData.RecordCompletedNotice();
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("behaviorId", behaviorId);
					buffer[1] = ("完成次数", GetFinishedCount(behaviorId));
					ref(string, object) reference = ref buffer[2];
					value = specialRow.Value;
					reference = ("需要次数", value.FinishCount);
					instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批完成", (ReadOnlySpan<(string, object)>)buffer);
					return true;
				}
			}
		}
		return false;
	}

	public int GetAppearedBehaviorIdByRole(int roleId)
	{
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		if (roleId == 0 || !IsUnlocked())
		{
			return 0;
		}
		int num = 0;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			if (GetState(allSpecialBehaviorId) != ESolarSchoolSpecialState.Appeared)
			{
				continue;
			}
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (!specialRow.HasValue)
			{
				continue;
			}
			SolarSchoolBehavior value = specialRow.Value;
			if (value.BindRoleId != roleId)
			{
				continue;
			}
			value = specialRow.Value;
			if (value.DeliverEntry == 2)
			{
				value = specialRow.Value;
				if (value.ShowInMap && (num == 0 || allSpecialBehaviorId < num))
				{
					num = allSpecialBehaviorId;
				}
			}
		}
		return num;
	}

	public bool ShowAcceptEntry(int roleId)
	{
		if (!IsUnlocked())
		{
			return false;
		}
		if (SolarSchoolGamePlayModel.Instance.InstanceType != ESolarSchoolInstanceType.Normal)
		{
			return false;
		}
		return GetAppearedBehaviorIdByRole(roleId) != 0;
	}

	public int GetUnviewedTalkBehaviorIdByRole(int roleId)
	{
		int appearedBehaviorIdByRole = GetAppearedBehaviorIdByRole(roleId);
		if (appearedBehaviorIdByRole == 0 || PlayerData.IsSpecialTalkViewed(appearedBehaviorIdByRole))
		{
			return 0;
		}
		return appearedBehaviorIdByRole;
	}

	public void MarkSpecialTalkViewed(int behaviorId)
	{
		PlayerData.MarkSpecialTalkViewed(behaviorId);
	}

	public bool HasUnviewedSpecialBehavior(int roleId)
	{
		if (ShowAcceptEntry(roleId))
		{
			return GetUnviewedTalkBehaviorIdByRole(roleId) != 0;
		}
		return false;
	}

	public bool HasUnviewedSpecialBehaviorAtLocation(int locationId)
	{
		return HasUnviewedSpecialBehavior(SolarSchoolGamePlayModel.Instance.MapData.GetLocationRole(locationId).RoleId);
	}

	public bool CanAccept(int behaviorId)
	{
		return GetAcceptFailType(behaviorId) == ESolarSchoolSpecialAcceptFailType.None;
	}

	public ESolarSchoolSpecialAcceptFailType GetAcceptFailType(int behaviorId)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		if (!IsUnlocked())
		{
			return ESolarSchoolSpecialAcceptFailType.NotUnlocked;
		}
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (!specialRow.HasValue)
		{
			return ESolarSchoolSpecialAcceptFailType.ConfigMissing;
		}
		if (GetState(behaviorId) != ESolarSchoolSpecialState.Appeared)
		{
			return ESolarSchoolSpecialAcceptFailType.StateNotAppeared;
		}
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		if (IsAcceptDeadlinePassed(specialRow.Value, dayIndex))
		{
			return ESolarSchoolSpecialAcceptFailType.AcceptDeadlinePassed;
		}
		if (FindUnsatisfiedAcceptAttr(behaviorId).HasValue)
		{
			return ESolarSchoolSpecialAcceptFailType.AttrNotSatisfied;
		}
		return ESolarSchoolSpecialAcceptFailType.None;
	}

	public void LogAcceptFail(int behaviorId, string scene)
	{
		ESolarSchoolSpecialAcceptFailType acceptFailType = GetAcceptFailType(behaviorId);
		switch (acceptFailType)
		{
		case ESolarSchoolSpecialAcceptFailType.None:
			break;
		case ESolarSchoolSpecialAcceptFailType.NotUnlocked:
		{
			Log instance6 = Log.Instance;
			string text6 = "[SolarSchool] " + scene + "：特批功能未解锁";
			_003C_003Ey__InlineArray2<(string, object)> buffer6 = default;
			buffer6[0] = ("behaviorId", behaviorId);
			buffer6[1] = ("dayIndex", SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
			instance6.Error((ELogModule)352, (ELogAuthor)79, text6, (ReadOnlySpan<(string, object)>)buffer6);
			break;
		}
		case ESolarSchoolSpecialAcceptFailType.ConfigMissing:
		{
			Log instance5 = Log.Instance;
			string text5 = "[SolarSchool] " + scene + "：特批配表行不存在";
			_003C_003Ey__InlineArray2<(string, object)> buffer5 = default;
			buffer5[0] = ("behaviorId", behaviorId);
			buffer5[1] = ("activityId", ActivityId);
			instance5.Error((ELogModule)352, (ELogAuthor)79, text5, (ReadOnlySpan<(string, object)>)buffer5);
			break;
		}
		case ESolarSchoolSpecialAcceptFailType.StateNotAppeared:
		{
			Log instance4 = Log.Instance;
			string text4 = "[SolarSchool] " + scene + "：特批状态不是已出现";
			_003C_003Ey__InlineArray2<(string, object)> buffer4 = default;
			buffer4[0] = ("behaviorId", behaviorId);
			buffer4[1] = ("state", GetState(behaviorId));
			instance4.Error((ELogModule)352, (ELogAuthor)79, text4, (ReadOnlySpan<(string, object)>)buffer4);
			break;
		}
		case ESolarSchoolSpecialAcceptFailType.AcceptDeadlinePassed:
		{
			Log instance3 = Log.Instance;
			string text3 = "[SolarSchool] " + scene + "：已过接取截止日";
			_003C_003Ey__InlineArray3<(string, object)> buffer3 = default;
			buffer3[0] = ("behaviorId", behaviorId);
			buffer3[1] = ("acceptDeadline", GetAcceptDeadline(behaviorId));
			buffer3[2] = ("dayIndex", SolarSchoolGamePlayModel.Instance.TimeData.DayIndex);
			instance3.Error((ELogModule)352, (ELogAuthor)79, text3, (ReadOnlySpan<(string, object)>)buffer3);
			break;
		}
		case ESolarSchoolSpecialAcceptFailType.AttrNotSatisfied:
		{
			SolarSchoolAttrRequire value = FindUnsatisfiedAcceptAttr(behaviorId).Value;
			Log instance2 = Log.Instance;
			string text2 = "[SolarSchool] " + scene + "：接取属性不达标";
			_003C_003Ey__InlineArray4<(string, object)> buffer2 = default;
			buffer2[0] = ("behaviorId", behaviorId);
			buffer2[1] = ("attr", value.Attr);
			buffer2[2] = ("当前值", PlayerData.GetAttr(value.Attr));
			buffer2[3] = ("需求值", value.RequireValue);
			instance2.Error((ELogModule)352, (ELogAuthor)79, text2, (ReadOnlySpan<(string, object)>)buffer2);
			break;
		}
		default:
		{
			Log instance = Log.Instance;
			string text = "[SolarSchool] " + scene + "：未处理的失败类型";
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", behaviorId);
			buffer[1] = ("failType", acceptFailType);
			instance.Error((ELogModule)352, (ELogAuthor)79, text, (ReadOnlySpan<(string, object)>)buffer);
			break;
		}
		}
	}

	public List<SolarSchoolAttrRequire> GetAcceptAttrRequireList(int behaviorId)
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolAttrRequire> list = new List<SolarSchoolAttrRequire>();
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (!specialRow.HasValue)
		{
			return list;
		}
		int num = 0;
		while (true)
		{
			int num2 = num;
			SolarSchoolBehavior value = specialRow.Value;
			if (num2 >= value.AttrRequireLength)
			{
				break;
			}
			value = specialRow.Value;
			Nullable val = value.AttrRequire(num);
			if (val.HasValue)
			{
				DicIntInt value2 = val.Value;
				ESolarSchoolSecondAttr key = (ESolarSchoolSecondAttr)value2.Key;
				if (key != ESolarSchoolSecondAttr.None)
				{
					value2 = val.Value;
					list.Add(new SolarSchoolAttrRequire(key, value2.Value));
				}
			}
			num++;
		}
		return list;
	}

	private SolarSchoolAttrRequire? FindUnsatisfiedAcceptAttr(int behaviorId)
	{
		foreach (SolarSchoolAttrRequire acceptAttrRequire in GetAcceptAttrRequireList(behaviorId))
		{
			if (PlayerData.GetAttr(acceptAttrRequire.Attr) < acceptAttrRequire.RequireValue)
			{
				return acceptAttrRequire;
			}
		}
		return null;
	}

	public bool IsAcceptLimitReached()
	{
		return GetInProgressCount() >= GetAcceptMaxInProgress();
	}

	public int GetInProgressCount()
	{
		int num = 0;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			if (GetState(allSpecialBehaviorId) == ESolarSchoolSpecialState.Accepted)
			{
				num++;
			}
		}
		return num;
	}

	public int GetAcceptMaxInProgress()
	{
		return SolarSchoolConfig.Instance.TryGetParamInt(ActivityId, "SpecialAcceptMaxInProgress") ?? 3;
	}

	public bool NeedDeadlineWarning(int behaviorId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (specialRow.HasValue)
		{
			SolarSchoolBehavior value = specialRow.Value;
			if (value.FinishCount > 0)
			{
				int finishDeadline = GetFinishDeadline(behaviorId);
				if (finishDeadline <= 0)
				{
					return true;
				}
				value = specialRow.Value;
				int num = value.FinishCount - GetFinishedCount(behaviorId);
				if (num <= 0)
				{
					return false;
				}
				return CountUsableTimes(specialRow.Value, finishDeadline) < num;
			}
		}
		return false;
	}

	public bool TryAccept(int behaviorId)
	{
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		if (!CanAccept(behaviorId))
		{
			LogAcceptFail(behaviorId, "接取特批失败");
			return false;
		}
		SolarSchoolBehavior value = GetSpecialRow(behaviorId).Value;
		int num = CalcFinishDeadline(value);
		if (num <= 0)
		{
			return false;
		}
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		PlayerData.SetSpecialState(behaviorId, ESolarSchoolSpecialState.Accepted);
		UnregisterAppear(behaviorId);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("behaviorId", behaviorId);
		buffer[1] = ("acceptedDayIndex", dayIndex);
		buffer[2] = ("finishDeadline", num);
		buffer[3] = ("需要次数", value.FinishCount);
		buffer[4] = ("占用星期", string.Join(",", value.GetOccupyDayOfWeekArray()));
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批接取成功", (ReadOnlySpan<(string, object)>)buffer);
		if (value.AcceptAction != 0)
		{
			SolarSchoolGamePlayModel instance2 = SolarSchoolGamePlayModel.Instance;
			SolarSchoolActionBase solarSchoolActionBase = instance2.CreateAction(value.AcceptAction);
			if (solarSchoolActionBase != null && !instance2.TryInjectActionToCurrentTask(solarSchoolActionBase))
			{
				Log instance3 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("behaviorId", behaviorId);
				buffer2[1] = ("acceptAction", value.AcceptAction);
				instance3.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批接取 AVG 未投递：当前无可注入 Task", (ReadOnlySpan<(string, object)>)buffer2);
			}
		}
		return true;
	}

	public List<int> GetSchedulableBehaviorIds()
	{
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		if (!IsUnlocked())
		{
			return list;
		}
		int dayIndex = SolarSchoolGamePlayModel.Instance.TimeData.DayIndex;
		foreach (int allSpecialBehaviorId in GetAllSpecialBehaviorIds())
		{
			if (GetState(allSpecialBehaviorId) != ESolarSchoolSpecialState.Accepted)
			{
				continue;
			}
			int finishDeadline = GetFinishDeadline(allSpecialBehaviorId);
			if (finishDeadline > 0 && dayIndex > finishDeadline)
			{
				continue;
			}
			Nullable specialRow = GetSpecialRow(allSpecialBehaviorId);
			if (specialRow.HasValue)
			{
				SolarSchoolBehavior value = specialRow.Value;
				if (value.GetOccupyDayOfWeekArray().Length != 0)
				{
					list.Add(allSpecialBehaviorId);
				}
			}
		}
		list.Sort();
		return list;
	}

	public int GetFinishedCount(int behaviorId)
	{
		return PlayerData.GetCompletedCount(behaviorId);
	}

	public int GetFinishDeadline(int behaviorId)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (specialRow.HasValue)
		{
			return CalcFinishDeadline(specialRow.Value);
		}
		return 0;
	}

	public int GetAcceptDeadline(int behaviorId)
	{
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		Nullable specialRow = GetSpecialRow(behaviorId);
		if (specialRow.HasValue)
		{
			SolarSchoolBehavior value = specialRow.Value;
			return value.AcceptDeadline;
		}
		return 0;
	}

	private int CalcFinishDeadline(SolarSchoolBehavior row)
	{
		if (row.FinishDeadline > 0)
		{
			return row.FinishDeadline;
		}
		int[] occupyDayOfWeekArray = row.GetOccupyDayOfWeekArray();
		if (occupyDayOfWeekArray.Length == 0 || row.FinishValidWeek <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", row.BehaviorId);
			buffer[1] = ("occupyCount", occupyDayOfWeekArray.Length);
			buffer[2] = ("finishValidWeek", row.FinishValidWeek);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：占用星期为空或完成有效周数未配，无法算完成截止日", (ReadOnlySpan<(string, object)>)buffer);
			return 0;
		}
		int num = 0;
		int[] array = occupyDayOfWeekArray;
		foreach (int num2 in array)
		{
			if (num2 < 1 || num2 > 5)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray3<(string, object)> buffer2 = default;
				buffer2[0] = ("behaviorId", row.BehaviorId);
				buffer2[1] = ("weekday", num2);
				buffer2[2] = ("可排星期上限", 5);
				instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：占用星期超出可排范围，该特批永远置入不进排期表", (ReadOnlySpan<(string, object)>)buffer2);
				return 0;
			}
			if (num2 > num)
			{
				num = num2;
			}
		}
		int totalDay = SolarSchoolGamePlayModel.Instance.TotalDay;
		if (totalDay <= 0)
		{
			Log instance3 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer3 = default;
			buffer3[0] = ("behaviorId", row.BehaviorId);
			buffer3[1] = ("activityId", ActivityId);
			instance3.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 总天数读取失败，无法算完成截止日，检查 SolarSchoolParam 的 TotalDays 配置", (ReadOnlySpan<(string, object)>)buffer3);
			return 0;
		}
		int j = SolarSchoolGamePlayModel.Instance.TimeData.GetMondayDayIndex(row.AcceptDeadline) + 7;
		int num3 = 0;
		for (; j + num - 1 <= totalDay; j += 7)
		{
			if (IsValidWeek(j, occupyDayOfWeekArray))
			{
				num3++;
				if (num3 >= row.FinishValidWeek)
				{
					return j + num - 1;
				}
			}
		}
		Log instance4 = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer4 = default;
		buffer4[0] = ("behaviorId", row.BehaviorId);
		buffer4[1] = ("finishValidWeek", row.FinishValidWeek);
		buffer4[2] = ("已找到有效周", num3);
		buffer4[3] = ("acceptDeadline", row.AcceptDeadline);
		buffer4[4] = ("totalDay", totalDay);
		instance4.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 特批配表错误：总天数内凑不满有效周，该特批不可能完成", (ReadOnlySpan<(string, object)>)buffer4);
		return 0;
	}

	private bool IsValidWeek(int mondayDayIndex, int[] occupy)
	{
		SolarSchoolScheduleData scheduleData = SolarSchoolGamePlayModel.Instance.ScheduleData;
		foreach (int num in occupy)
		{
			if (!scheduleData.IsNormalDayByDayIndex(mondayDayIndex + num - 1))
			{
				return false;
			}
		}
		return true;
	}

	private int CountUsableTimes(SolarSchoolBehavior row, int finishDeadline)
	{
		//IL_006c: Unknown result type (might be due to invalid IL or missing references)
		int[] occupyDayOfWeekArray = row.GetOccupyDayOfWeekArray();
		if (occupyDayOfWeekArray.Length == 0)
		{
			return 0;
		}
		int num = 0;
		int num2 = int.MaxValue;
		int[] array = occupyDayOfWeekArray;
		foreach (int num3 in array)
		{
			if (num3 > num)
			{
				num = num3;
			}
			if (num3 < num2)
			{
				num2 = num3;
			}
		}
		int currentMondayDayIndex = SolarSchoolGamePlayModel.Instance.TimeData.CurrentMondayDayIndex;
		int num4 = 0;
		for (int j = currentMondayDayIndex; j + num - 1 <= finishDeadline; j += 7)
		{
			if (IsValidWeek(j, occupyDayOfWeekArray) && (j != currentMondayDayIndex || IsFirstDayPlaceable(row, num2)))
			{
				num4++;
			}
		}
		return num4 * occupyDayOfWeekArray.Length;
	}

	private bool IsFirstDayPlaceable(SolarSchoolBehavior row, int firstWeekday)
	{
		//IL_0000: Unknown result type (might be due to invalid IL or missing references)
		ESolarSchoolTimeSlot[] availableSlots = SolarSchoolUtils.GetAvailableSlots(row);
		if (availableSlots.Length != 1)
		{
			return true;
		}
		return SolarSchoolGamePlayModel.Instance.TimeData.IsSlotAtOrAfterNow(firstWeekday, availableSlots[0]);
	}

	private List<int> GetAllSpecialBehaviorIds()
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		List<int> list = new List<int>();
		IReadOnlyList<SolarSchoolBehavior> behaviorListByActivityId = SolarSchoolConfig.Instance.GetBehaviorListByActivityId(ActivityId);
		if (behaviorListByActivityId == null)
		{
			return list;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SolarSchoolBehavior item in behaviorListByActivityId)
		{
			SolarSchoolBehavior current = item;
			if (current.BehaviorType == 4 && hashSet.Add(current.BehaviorId))
			{
				list.Add(current.BehaviorId);
			}
		}
		list.Sort();
		return list;
	}

	private Nullable GetSpecialRow(int behaviorId)
	{
		return PlayerData.GetCurrentLevelRow(behaviorId);
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		SolarSchoolSpecialBehaviorCenter? instance = _instance;
		if (instance != null)
		{
			((Singleton)instance).OnClear();
		}
		_instance = null;
	}

	static SolarSchoolSpecialBehaviorCenter()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Runtime.CompilerServices;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

public class SolarSchoolPlayerData : SolarSchoolRecordBase
{
	public EPlayerGender Gender = EPlayerGender.None;

	private readonly Dictionary<ESolarSchoolSecondAttr, SolarSchoolAttrData> AttrMap = new Dictionary<ESolarSchoolSecondAttr, SolarSchoolAttrData>();

	private readonly Dictionary<(int Type, int BehaviorId), int> BuffEffectValues = new Dictionary<(int, int), int>();

	public const int PermanentBuffDurationDays = -1;

	public const int UnsettledWeeklyRewardDayIndex = -1;

	private readonly Dictionary<int, int> Buffs = new Dictionary<int, int>();

	private readonly Dictionary<int, SolarSchoolBehaviorData> BehaviorMap = new Dictionary<int, SolarSchoolBehaviorData>();

	private readonly Dictionary<int, long> BehaviorUnlockHandleMap = new Dictionary<int, long>();

	private readonly List<int> UnlockedBehaviorNotifyQueue = new List<int>();

	private bool NotifyingBehaviorUnlocked;

	private readonly Dictionary<ESolarSchoolInfluence, int> InfluenceLevels = new Dictionary<ESolarSchoolInfluence, int>();

	private readonly Dictionary<int, SolarSchoolExamResult> ExamResults = new Dictionary<int, SolarSchoolExamResult>();

	private readonly Dictionary<ESolarSchoolExamType, int> LatestExamIds = new Dictionary<ESolarSchoolExamType, int>();

	public int LastWeeklyRewardDayIndex { get; private set; } = -1;

	private SolarSchoolAttrData GetOrCreateAttrData(ESolarSchoolSecondAttr attr)
	{
		if (!AttrMap.TryGetValue(attr, out SolarSchoolAttrData value))
		{
			value = new SolarSchoolAttrData(attr);
			AttrMap[attr] = value;
		}
		return value;
	}

	public void InitAttr()
	{
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0077: Unknown result type (might be due to invalid IL or missing references)
		AttrMap.Clear();
		ClearBuffs();
		ESolarSchoolSecondAttr[] values = Enum.GetValues<ESolarSchoolSecondAttr>();
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in values)
		{
			if (eSolarSchoolSecondAttr != ESolarSchoolSecondAttr.None)
			{
				Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(eSolarSchoolSecondAttr);
				if (!attrConfig.HasValue)
				{
					Log.Instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 属性初始化失败：SolarSchoolAttr 表缺该维度配置", new ReadOnlySpan<(string, object)>(("attr", (object)eSolarSchoolSecondAttr)));
					continue;
				}
				SolarSchoolAttrData orCreateAttrData = GetOrCreateAttrData(eSolarSchoolSecondAttr);
				SolarSchoolAttr value = attrConfig.Value;
				orCreateAttrData.BaseValue = value.InitValue;
			}
		}
	}

	public int GetBaseAttr(ESolarSchoolSecondAttr attr)
	{
		return AttrMap.GetValueOrDefault(attr)?.BaseValue ?? 0;
	}

	public bool IsAttrImportant(ESolarSchoolSecondAttr attr)
	{
		return AttrMap.GetValueOrDefault(attr)?.IsImportant ?? false;
	}

	public void ReplaceImportantAttrs(IReadOnlyCollection<ESolarSchoolSecondAttr> attrs)
	{
		HashSet<ESolarSchoolSecondAttr> hashSet = new HashSet<ESolarSchoolSecondAttr>(attrs);
		foreach (SolarSchoolAttrData value in AttrMap.Values)
		{
			if (value.SetImportant(hashSet.Contains(value.Attr)))
			{
				EventSystem.Instance.Emit(EEventName.SolarSchoolAttrImportantChanged, value.Attr);
			}
		}
		SolarSchoolGamePlayModel.Instance.LogReporter.ReportImportantAttrSelect(hashSet);
	}

	public int GetAttrBonus(ESolarSchoolSecondAttr attr)
	{
		return GetAttrBonusValue(attr) + GetBuffEffectValue((int)attr);
	}

	public int GetAttr(ESolarSchoolSecondAttr attr)
	{
		return ClampAttr(attr, (long)GetBaseAttr(attr) + (long)GetAttrBonus(attr));
	}

	private int ClampAttr(ESolarSchoolSecondAttr attr, long value)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(attr);
		int num;
		SolarSchoolAttr valueOrDefault;
		if (!attrConfig.HasValue)
		{
			num = int.MinValue;
		}
		else
		{
			valueOrDefault = attrConfig.GetValueOrDefault();
			num = valueOrDefault.MinValue;
		}
		long min = num;
		int num2;
		if (!attrConfig.HasValue)
		{
			num2 = int.MaxValue;
		}
		else
		{
			valueOrDefault = attrConfig.GetValueOrDefault();
			num2 = valueOrDefault.MaxValue;
		}
		long max = num2;
		return (int)Math.Clamp(value, min, max);
	}

	public int[] GetAttrList()
	{
		ESolarSchoolSecondAttr[] attrsShowList = SolarSchoolDefine.AttrsShowList;
		int[] array = new int[attrsShowList.Length];
		for (int i = 0; i < attrsShowList.Length; i++)
		{
			array[i] = GetAttr(attrsShowList[i]);
		}
		return array;
	}

	public void SetAttr(ESolarSchoolSecondAttr attr, int value)
	{
		int attr2 = GetAttr(attr);
		int baseAttr = GetBaseAttr(attr);
		int requestedDelta = value - baseAttr;
		int num = ClampAttr(attr, value);
		if (baseAttr == num)
		{
			EmitAttrChanged(attr, attr2, attr2, requestedDelta);
			return;
		}
		GetOrCreateAttrData(attr).BaseValue = num;
		int attr3 = GetAttr(attr);
		SolarSchoolGamePlayModel.Instance.SummaryRecordData.RecordAttrChange(attr, attr3 - attr2);
		SolarSchoolController.Instance.EnqueueAttrChange(attr, attr2, attr3);
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray5<(string, object)> buffer = default;
		buffer[0] = ("attr", attr);
		buffer[1] = ("oldBase", baseAttr);
		buffer[2] = ("newBase", num);
		buffer[3] = ("old", attr2);
		buffer[4] = ("new", attr3);
		instance.Info((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 基础属性变化", (ReadOnlySpan<(string, object)>)buffer);
		EmitAttrChanged(attr, attr2, attr3, requestedDelta);
	}

	public void AddAttr(ESolarSchoolSecondAttr attr, int delta)
	{
		SetAttr(attr, GetBaseAttr(attr) + delta);
	}

	public void AddAttrBonus(ESolarSchoolSecondAttr attr, int delta)
	{
		if (delta != 0)
		{
			int attr2 = GetAttr(attr);
			int attrBonus = GetAttrBonus(attr);
			GetOrCreateAttrData(attr).BonusValue = GetAttrBonusValue(attr) + delta;
			int attr3 = GetAttr(attr);
			SolarSchoolGamePlayModel.Instance.SummaryRecordData.RecordAttrChange(attr, attr3 - attr2);
			SolarSchoolController.Instance.EnqueueAttrChange(attr, attr2, attr3);
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray5<(string, object)> buffer = default;
			buffer[0] = ("attr", attr);
			buffer[1] = ("oldBonus", attrBonus);
			buffer[2] = ("newBonus", GetAttrBonus(attr));
			buffer[3] = ("old", attr2);
			buffer[4] = ("new", attr3);
			instance.Info((ELogModule)352, (ELogAuthor)100, "[SolarSchool] 属性加成变化", (ReadOnlySpan<(string, object)>)buffer);
			EmitAttrChanged(attr, attr2, attr3, delta);
		}
	}

	private int GetAttrBonusValue(ESolarSchoolSecondAttr attr)
	{
		return AttrMap.GetValueOrDefault(attr)?.BonusValue ?? 0;
	}

	public void ReplaceAttrBonuses(IReadOnlyDictionary<ESolarSchoolSecondAttr, int> bonusValues)
	{
		foreach (SolarSchoolAttrData value in AttrMap.Values)
		{
			value.BonusValue = 0;
		}
		foreach (KeyValuePair<ESolarSchoolSecondAttr, int> bonusValue in bonusValues)
		{
			if (bonusValue.Value != 0)
			{
				GetOrCreateAttrData(bonusValue.Key).BonusValue = bonusValue.Value;
			}
		}
	}

	public int GetBuffEffectValue(int type, int behaviorId = 0)
	{
		int num = BuffEffectValues.GetValueOrDefault((type, 0), 0);
		if (behaviorId > 0)
		{
			num += BuffEffectValues.GetValueOrDefault((type, behaviorId), 0);
		}
		return num;
	}

	public int GetBehaviorBuffEffectValue(int type, int behaviorId)
	{
		if (behaviorId <= 0)
		{
			return 0;
		}
		return BuffEffectValues.GetValueOrDefault((type, behaviorId), 0);
	}

	public void ReplaceBuffEffects(Dictionary<(int Type, int BehaviorId), int> effectValues, bool silentAttributeChanges)
	{
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = (silentAttributeChanges ? null : CaptureAttrValues());
		Dictionary<ESolarSchoolSecondAttr, int> dictionary2 = null;
		if (dictionary != null)
		{
			dictionary2 = new Dictionary<ESolarSchoolSecondAttr, int>();
			foreach (ESolarSchoolSecondAttr key in dictionary.Keys)
			{
				dictionary2[key] = GetAttrBonus(key);
			}
		}
		BuffEffectValues.Clear();
		foreach (KeyValuePair<(int, int), int> effectValue in effectValues)
		{
			if (effectValue.Value != 0)
			{
				BuffEffectValues[effectValue.Key] = effectValue.Value;
			}
		}
		if (dictionary == null)
		{
			return;
		}
		foreach (KeyValuePair<ESolarSchoolSecondAttr, int> item in dictionary)
		{
			int attr = GetAttr(item.Key);
			SolarSchoolController.Instance.EnqueueAttrChange(item.Key, item.Value, attr);
			EmitAttrChanged(item.Key, item.Value, attr, GetAttrBonus(item.Key) - dictionary2[item.Key]);
		}
	}

	private Dictionary<ESolarSchoolSecondAttr, int> CaptureAttrValues()
	{
		Dictionary<ESolarSchoolSecondAttr, int> dictionary = new Dictionary<ESolarSchoolSecondAttr, int>();
		ESolarSchoolSecondAttr[] values = Enum.GetValues<ESolarSchoolSecondAttr>();
		foreach (ESolarSchoolSecondAttr eSolarSchoolSecondAttr in values)
		{
			if (eSolarSchoolSecondAttr != ESolarSchoolSecondAttr.None)
			{
				dictionary[eSolarSchoolSecondAttr] = GetAttr(eSolarSchoolSecondAttr);
			}
		}
		return dictionary;
	}

	private void EmitAttrChanged(ESolarSchoolSecondAttr attr, int oldValue, int newValue, int requestedDelta)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		if (oldValue != newValue)
		{
			EventSystem.Instance.Emit(EEventName.SolarSchoolAttrChanged, attr);
		}
		Nullable attrConfig = SolarSchoolGamePlayModel.Instance.GetAttrConfig(attr);
		if (!attrConfig.HasValue)
		{
			return;
		}
		SolarSchoolGamePlayModel instance = SolarSchoolGamePlayModel.Instance;
		SolarSchoolAttr value = attrConfig.Value;
		instance.EnqueueRewardTip(ESolarSchoolRewardTipType.Attr, value.Id, requestedDelta);
		if (oldValue != newValue)
		{
			int num = SolarSchoolUtils.CalcAttrRankTier(attrConfig.Value, oldValue);
			if (SolarSchoolUtils.CalcAttrRankTier(attrConfig.Value, newValue) > num)
			{
				SolarSchoolGamePlayModel.Instance.EnqueueAttrRankUp(new SolarSchoolAttrRankUpInfo
				{
					Attr = attr,
					OldValue = oldValue,
					NewValue = newValue
				});
			}
		}
	}

	public static bool IsValidBuffDuration(int durationDays)
	{
		if (durationDays != -1)
		{
			return durationDays > 0;
		}
		return true;
	}

	public bool HasBuff(int buffId)
	{
		return Buffs.ContainsKey(buffId);
	}

	public int GetBuffRemainingDays(int buffId)
	{
		if (!Buffs.TryGetValue(buffId, out var value))
		{
			return 0;
		}
		return value;
	}

	public IReadOnlyList<int> GetActiveBuffIds()
	{
		int[] array = new int[Buffs.Count];
		Buffs.Keys.CopyTo(array, 0);
		Array.Sort(array);
		return Array.AsReadOnly(array);
	}

	public bool TryAddBuff(int buffId, int durationDays, out bool isNew)
	{
		isNew = false;
		if (buffId <= 0 || !IsValidBuffDuration(durationDays))
		{
			return false;
		}
		if (!Buffs.TryGetValue(buffId, out var value))
		{
			Buffs.Add(buffId, durationDays);
			isNew = true;
			return true;
		}
		if (value == -1 || durationDays == -1)
		{
			Buffs[buffId] = -1;
		}
		else if (durationDays > value)
		{
			Buffs[buffId] = durationDays;
		}
		return true;
	}

	public bool RemoveBuff(int buffId)
	{
		return Buffs.Remove(buffId);
	}

	public List<int> AdvanceBuffDays()
	{
		List<int> list = new List<int>();
		int[] array = new int[Buffs.Count];
		Buffs.Keys.CopyTo(array, 0);
		int[] array2 = array;
		foreach (int num in array2)
		{
			int num2 = Buffs[num];
			if (num2 != -1)
			{
				num2--;
				if (num2 <= 0)
				{
					Buffs.Remove(num);
					list.Add(num);
				}
				else
				{
					Buffs[num] = num2;
				}
			}
		}
		list.Sort();
		return list;
	}

	public bool IsWeeklyRewardSettled(int mondayDayIndex)
	{
		if (mondayDayIndex >= 0)
		{
			return LastWeeklyRewardDayIndex == mondayDayIndex;
		}
		return false;
	}

	public bool MarkWeeklyRewardSettled(int mondayDayIndex)
	{
		if (mondayDayIndex < 0 || mondayDayIndex <= LastWeeklyRewardDayIndex)
		{
			return false;
		}
		LastWeeklyRewardDayIndex = mondayDayIndex;
		return true;
	}

	public void ClearBuffs()
	{
		Buffs.Clear();
		BuffEffectValues.Clear();
		LastWeeklyRewardDayIndex = -1;
	}

	private SolarSchoolBehaviorData EnsureBehaviorData(int behaviorId)
	{
		if (!BehaviorMap.TryGetValue(behaviorId, out SolarSchoolBehaviorData value))
		{
			value = new SolarSchoolBehaviorData(behaviorId);
			BehaviorMap[behaviorId] = value;
		}
		return value;
	}

	public SolarSchoolBehaviorData? GetBehaviorData(int behaviorId)
	{
		return BehaviorMap.GetValueOrDefault(behaviorId);
	}

	public int GetCompletedCount(int behaviorId)
	{
		return GetBehaviorData(behaviorId)?.CompletedCount ?? 0;
	}

	public int GetSuccessCount(int behaviorId)
	{
		return GetBehaviorData(behaviorId)?.SuccessCount ?? 0;
	}

	public void WatchBehaviorsUnlock(int activityId)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		UnwatchBehaviorsUnlock();
		IReadOnlyList<SolarSchoolBehavior> behaviorListByActivityId = SolarSchoolConfig.Instance.GetBehaviorListByActivityId(activityId);
		if (behaviorListByActivityId == null)
		{
			return;
		}
		HashSet<int> hashSet = new HashSet<int>();
		foreach (SolarSchoolBehavior item in behaviorListByActivityId)
		{
			SolarSchoolBehavior current = item;
			if (hashSet.Add(current.BehaviorId))
			{
				WatchBehaviorUnlock(current.BehaviorId);
			}
		}
	}

	public void UnwatchBehaviorsUnlock()
	{
		long[] array = new long[BehaviorUnlockHandleMap.Count];
		BehaviorUnlockHandleMap.Values.CopyTo(array, 0);
		BehaviorUnlockHandleMap.Clear();
		long[] array2 = array;
		foreach (long uniqueId in array2)
		{
			ActivityConditionCenter.Instance.Unregister(uniqueId);
		}
		UnlockedBehaviorNotifyQueue.Clear();
		NotifyingBehaviorUnlocked = false;
	}

	private void WatchBehaviorUnlock(int behaviorId)
	{
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		if (BehaviorUnlockHandleMap.ContainsKey(behaviorId))
		{
			return;
		}
		Nullable currentLevelRow = GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return;
		}
		SolarSchoolBehavior value = currentLevelRow.Value;
		if (value.ShowConditionGroupId == 0)
		{
			return;
		}
		value = currentLevelRow.Value;
		int showConditionGroupId = value.ShowConditionGroupId;
		if (HasBehaviorUnlockedCondition(showConditionGroupId))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", behaviorId);
			buffer[1] = ("showConditionGroupId", showConditionGroupId);
			instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为显示条件禁止包含行为已解锁条件", (ReadOnlySpan<(string, object)>)buffer);
		}
		else if (!SolarSchoolGamePlayModel.Instance.IsBehaviorUnlocked(behaviorId))
		{
			long num = ActivityConditionCenter.Instance.RegisterGroup(showConditionGroupId, () =>
			{
				OnBehaviorUnlockConditionReached(behaviorId);
			});
			if (num == 0L)
			{
				Log instance2 = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
				buffer2[0] = ("behaviorId", behaviorId);
				buffer2[1] = ("showConditionGroupId", showConditionGroupId);
				instance2.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 行为注册解锁监听失败，请检查显示条件是否可监听及条件构建日志", (ReadOnlySpan<(string, object)>)buffer2);
			}
			else
			{
				BehaviorUnlockHandleMap[behaviorId] = num;
			}
		}
	}

	private bool HasBehaviorUnlockedCondition(int conditionGroupId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		Nullable conditionGroupConfig = ActivityConditionConfig.Instance.GetConditionGroupConfig(conditionGroupId);
		if (!conditionGroupConfig.HasValue)
		{
			return false;
		}
		ActivityConditionGroup value = conditionGroupConfig.Value;
		int[] groupIdArray = value.GetGroupIdArray();
		foreach (int conditionId in groupIdArray)
		{
			Nullable conditionConfig = ActivityConditionConfig.Instance.GetConditionConfig(conditionId);
			if (conditionConfig.HasValue)
			{
				ActivityCondition value2 = conditionConfig.Value;
				if (value2.Type == 22)
				{
					return true;
				}
			}
		}
		return false;
	}

	private void OnBehaviorUnlockConditionReached(int behaviorId)
	{
		BehaviorUnlockHandleMap.Remove(behaviorId);
		if (!SolarSchoolGamePlayModel.Instance.IsBehaviorUnlocked(behaviorId))
		{
			WatchBehaviorUnlock(behaviorId);
			return;
		}
		UnlockedBehaviorNotifyQueue.Add(behaviorId);
		if (NotifyingBehaviorUnlocked)
		{
			return;
		}
		NotifyingBehaviorUnlocked = true;
		try
		{
			for (int i = 0; i < UnlockedBehaviorNotifyQueue.Count; i++)
			{
				EventSystem.Instance.Emit(EEventName.SolarSchoolBehaviorUnlocked, UnlockedBehaviorNotifyQueue[i]);
			}
		}
		finally
		{
			UnlockedBehaviorNotifyQueue.Clear();
			NotifyingBehaviorUnlocked = false;
		}
	}

	public void OnBehaviorExecuted(int behaviorId, bool success)
	{
		EnsureBehaviorData(behaviorId).OnExecuted(success);
		EventSystem.Instance.Emit(EEventName.SolarSchoolBehaviorSettled, behaviorId, success);
	}

	public void GmAddBehaviorCount(int behaviorId, int delta)
	{
		EnsureBehaviorData(behaviorId).AddCount(delta);
		EventSystem.Instance.Emit(EEventName.SolarSchoolBehaviorSettled, behaviorId, p2: true);
	}

	public Nullable GetCurrentLevelRow(int behaviorId)
	{
		return SolarSchoolConfig.Instance.SelectBehaviorRow(SolarSchoolGamePlayModel.Instance.ActivityId, behaviorId, GetCompletedCount(behaviorId));
	}

	public string GetBehaviorName(int behaviorId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return string.Empty;
		}
		SolarSchoolBehavior value = currentLevelRow.Value;
		return SolarSchoolUtils.GetTextWithPlaceholder(value.Name);
	}

	public string GetBehaviorNameWithLevel(int behaviorId)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_0073: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		Nullable currentLevelRow = GetCurrentLevelRow(behaviorId);
		if (!currentLevelRow.HasValue)
		{
			return string.Empty;
		}
		SolarSchoolBehavior value = currentLevelRow.Value;
		string textWithPlaceholder = SolarSchoolUtils.GetTextWithPlaceholder(value.Name);
		value = currentLevelRow.Value;
		if (value.BehaviorType != 4)
		{
			value = currentLevelRow.Value;
			if (value.Level > 0)
			{
				DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(4, 2);
				defaultInterpolatedStringHandler.AppendFormatted(textWithPlaceholder);
				defaultInterpolatedStringHandler.AppendLiteral(" Lv.");
				value = currentLevelRow.Value;
				defaultInterpolatedStringHandler.AppendFormatted(value.Level);
				return defaultInterpolatedStringHandler.ToStringAndClear();
			}
		}
		return textWithPlaceholder;
	}

	public ESolarSchoolSpecialState GetSpecialState(int behaviorId)
	{
		return GetBehaviorData(behaviorId)?.SpecialState ?? ESolarSchoolSpecialState.None;
	}

	public void SetSpecialState(int behaviorId, ESolarSchoolSpecialState state)
	{
		if (EnsureBehaviorData(behaviorId).SetSpecialState(state))
		{
			EventSystem.Instance.Emit(EEventName.SolarSchoolSpecialStateChanged, behaviorId);
		}
	}

	public bool IsSpecialTalkViewed(int behaviorId)
	{
		return GetBehaviorData(behaviorId)?.SpecialTalkViewed ?? false;
	}

	public void MarkSpecialTalkViewed(int behaviorId)
	{
		EnsureBehaviorData(behaviorId).MarkSpecialTalkViewed();
	}

	public int GetSpecialStateCount()
	{
		return CountSpecialState(null);
	}

	public int GetFinishedSpecialCount()
	{
		return CountSpecialState(ESolarSchoolSpecialState.Finished);
	}

	private int CountSpecialState(ESolarSchoolSpecialState? filter)
	{
		int num = 0;
		foreach (SolarSchoolBehaviorData value in BehaviorMap.Values)
		{
			if (value.SpecialState != ESolarSchoolSpecialState.None && (!filter.HasValue || value.SpecialState == filter))
			{
				num++;
			}
		}
		return num;
	}

	public int GetInfluenceLevel(ESolarSchoolInfluence influence)
	{
		return InfluenceLevels.GetValueOrDefault(influence, 0);
	}

	public bool HasInfluence(ESolarSchoolInfluence influence)
	{
		return GetInfluenceLevel(influence) > 0;
	}

	public IReadOnlyList<int> GetInfluenceIds()
	{
		List<int> list = new List<int>();
		foreach (KeyValuePair<ESolarSchoolInfluence, int> influenceLevel in InfluenceLevels)
		{
			if (influenceLevel.Value > 0)
			{
				list.Add((int)influenceLevel.Key);
			}
		}
		return list;
	}

	public bool SetInfluenceLevel(ESolarSchoolInfluence influence, int level)
	{
		if (influence == ESolarSchoolInfluence.None || !Enum.IsDefined(typeof(ESolarSchoolInfluence), influence) || level <= 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("influence", influence);
			buffer[1] = ("level", level);
			instance.Error((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 设置阵营等级参数无效", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		int influenceLevel = GetInfluenceLevel(influence);
		if (level == influenceLevel)
		{
			return true;
		}
		InfluenceLevels[influence] = level;
		if (influenceLevel <= 0)
		{
			SolarSchoolController.Instance.EnqueueJoinInfluence((int)influence);
			SolarSchoolGamePlayModel.Instance.LogReporter.ReportInfluenceJoin(influence);
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("influence", influence);
		buffer2[1] = ("level", level);
		instance2.Info((ELogModule)352, (ELogAuthor)59, "[SolarSchool] 阵营等级变更", (ReadOnlySpan<(string, object)>)buffer2);
		EventSystem.Instance.Emit(EEventName.SolarSchoolInfluenceChanged);
		return true;
	}

	public int GetExamScore(int examId)
	{
		if (!TryGetExamResult(examId, out SolarSchoolExamResult result))
		{
			return 0;
		}
		return result.Score;
	}

	public void SetExamPublish(int examId, bool isPublished)
	{
		if (TryGetExamResult(examId, out SolarSchoolExamResult result))
		{
			result.IsPublished = isPublished;
		}
	}

	public void InitExamResult(int examId)
	{
		ExamResults[examId] = new SolarSchoolExamResult(examId, 0, 0);
	}

	public int AddExamScore(int examId, int value)
	{
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a6: Unknown result type (might be due to invalid IL or missing references)
		Nullable exam = SolarSchoolConfig.Instance.GetExam(examId);
		if (!exam.HasValue)
		{
			return -1;
		}
		if (!TryGetExamResult(examId, out SolarSchoolExamResult result))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("examId", examId);
			buffer[1] = ("value", value);
			instance.Error((ELogModule)352, (ELogAuthor)38, "[SolarSchool][Exam] 考试成绩未初始化", (ReadOnlySpan<(string, object)>)buffer);
			return -1;
		}
		SolarSchoolExamResult solarSchoolExamResult = result;
		long value2 = (long)result.Score + (long)value;
		SolarSchoolExam value3 = exam.Value;
		long min = value3.ScoreMin;
		value3 = exam.Value;
		solarSchoolExamResult.Score = (int)Math.Clamp(value2, min, value3.ScoreMax);
		return result.Score;
	}

	public IReadOnlyDictionary<int, SolarSchoolExamResult> GetExamResults()
	{
		return ExamResults;
	}

	public bool TryGetExamResult(int examId, [NotNullWhen(true)] out SolarSchoolExamResult? result)
	{
		return ExamResults.TryGetValue(examId, out result);
	}

	public bool TryGetLatestExamResult(ESolarSchoolExamType examType, [NotNullWhen(true)] out SolarSchoolExamResult? result)
	{
		result = null;
		if (LatestExamIds.TryGetValue(examType, out var value))
		{
			return ExamResults.TryGetValue(value, out result);
		}
		return false;
	}

	public void SetExamResult(SolarSchoolExamResult result, ESolarSchoolExamType examType)
	{
		ExamResults[result.ExamId] = result;
		LatestExamIds[examType] = result.ExamId;
		SolarSchoolController.Instance.EnqueueExamFinish(result.ExamId, result.Score);
		EventSystem.Instance.Emit(EEventName.SolarSchoolExamScoreChanged, result.ExamId);
	}

	public override void Serialize(SolarSchoolSaveGamePb gameData)
	{
		SolarSchoolPlayerDataPb val = SolarSchoolPlayerDataPb.Create();
		foreach (KeyValuePair<ESolarSchoolSecondAttr, SolarSchoolAttrData> item in AttrMap)
		{
			SolarSchoolAttrPb val2 = SolarSchoolAttrPb.Create();
			val2.AttrType = (SolarSchoolAttrType)item.Key;
			val2.Value = item.Value.BaseValue;
			val2.Important = item.Value.IsImportant;
			val.Attr.Add(val2);
		}
		foreach (KeyValuePair<ESolarSchoolInfluence, int> influenceLevel in InfluenceLevels)
		{
			if (influenceLevel.Value > 0)
			{
				SolarSchoolInfluenceLevelPb val3 = SolarSchoolInfluenceLevelPb.Create();
				val3.InfluenceId = (int)influenceLevel.Key;
				val3.Level = influenceLevel.Value;
				val.InfluenceLevels.Add(val3);
			}
		}
		foreach (KeyValuePair<int, SolarSchoolBehaviorData> item2 in BehaviorMap)
		{
			SolarSchoolBehaviorCountPb val4 = SolarSchoolBehaviorCountPb.Create();
			val4.BehaviorId = item2.Key;
			val4.TotalCount = item2.Value.CompletedCount;
			val4.SuccessCount = item2.Value.SuccessCount;
			val4.SpecialState = (int)item2.Value.SpecialState;
			val.Behavior.Add(val4);
		}
		foreach (KeyValuePair<int, int> buff in Buffs)
		{
			SolarSchoolIdCountPb val5 = SolarSchoolIdCountPb.Create();
			val5.Id = buff.Key;
			val5.Count = buff.Value;
			val.Buff.Add(val5);
		}
		gameData.Player = val;
		SerializeExam(gameData);
	}

	public override void Deserialize(SolarSchoolSaveGamePb gameData)
	{
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Expected I4, but got Unknown
		AttrMap.Clear();
		BuffEffectValues.Clear();
		Buffs.Clear();
		LastWeeklyRewardDayIndex = -1;
		BehaviorMap.Clear();
		InfluenceLevels.Clear();
		ExamResults.Clear();
		LatestExamIds.Clear();
		if (gameData.Player == null)
		{
			return;
		}
		foreach (SolarSchoolAttrPb item in gameData.Player.Attr)
		{
			ESolarSchoolSecondAttr attr = (ESolarSchoolSecondAttr)item.AttrType;
			SolarSchoolAttrData orCreateAttrData = GetOrCreateAttrData(attr);
			orCreateAttrData.BaseValue = ClampAttr(attr, item.Value);
			orCreateAttrData.SetImportant(item.Important);
		}
		foreach (SolarSchoolInfluenceLevelPb influenceLevel in gameData.Player.InfluenceLevels)
		{
			ESolarSchoolInfluence influenceId = (ESolarSchoolInfluence)influenceLevel.InfluenceId;
			if (influenceId != ESolarSchoolInfluence.None && Enum.IsDefined(typeof(ESolarSchoolInfluence), influenceId) && influenceLevel.Level > 0)
			{
				InfluenceLevels[influenceId] = influenceLevel.Level;
			}
		}
		foreach (SolarSchoolBehaviorCountPb item2 in gameData.Player.Behavior)
		{
			EnsureBehaviorData(item2.BehaviorId).RestoreFromSave(item2.TotalCount, item2.SuccessCount, (ESolarSchoolSpecialState)item2.SpecialState);
		}
		foreach (SolarSchoolIdCountPb item3 in gameData.Player.Buff)
		{
			if (!IsValidBuffDuration(item3.Count))
			{
				Log instance = Log.Instance;
				_003C_003Ey__InlineArray2<(string, object)> buffer = default;
				buffer[0] = ("buffId", item3.Id);
				buffer[1] = ("remainingDays", item3.Count);
				instance.Error((ELogModule)352, (ELogAuthor)79, "[SolarSchool] 存档 Buff 剩余天数非法，已丢弃", (ReadOnlySpan<(string, object)>)buffer);
			}
			else
			{
				Buffs[item3.Id] = item3.Count;
			}
		}
		DeserializeExam(gameData);
	}

	private void SerializeExam(SolarSchoolSaveGamePb gameData)
	{
		SolarSchoolExamDataPb val = SolarSchoolExamDataPb.Create();
		foreach (KeyValuePair<int, SolarSchoolExamResult> examResult in ExamResults)
		{
			SolarSchoolExamResult val2 = SolarSchoolExamResult.Create();
			val2.Id = examResult.Key;
			val2.Score = examResult.Value.Score;
			val2.Rank = examResult.Value.Rank;
			val2.Published = examResult.Value.IsPublished;
			val.Exam.Add(val2);
		}
		gameData.Exam = val;
	}

	private void DeserializeExam(SolarSchoolSaveGamePb game)
	{
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		if (game.Exam == null)
		{
			return;
		}
		foreach (SolarSchoolExamResult item in game.Exam.Exam)
		{
			ExamResults[item.Id] = new SolarSchoolExamResult(item.Id, item.Score, item.Rank, item.Published);
			Nullable exam = SolarSchoolConfig.Instance.GetExam(item.Id);
			if (exam.HasValue)
			{
				SolarSchoolExam value = exam.Value;
				ESolarSchoolExamType examType = (ESolarSchoolExamType)value.ExamType;
				if (!LatestExamIds.TryGetValue(examType, out var value2) || item.Id > value2)
				{
					LatestExamIds[examType] = item.Id;
				}
			}
		}
	}
}

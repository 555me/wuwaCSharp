using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;
using Aki.Config;
using CSharpScript.Game.Common;
using CSharpScript.Game.Module.ActivityCondition;
using CSharpScript.Game.Ui;
using Google.Protobuf.Collections;

namespace CSharpScript.Game.Module.SolarSchool;

public static class SolarSchoolUtils
{
	private const float MinRate = 0.5f;

	private const float MaxRate = 1f;

	private const int FiveAttrStart = 1;

	private const int FiveAttrEnd = 5;

	private const string PlaceholderPattern = "\\{(?<Key>\\w+)(?::(?<Param>[^}]*))?\\}";

	private const int ScoreTexRateBase = 10000;

	private static readonly DateTime CalendarAnchor = new DateTime(2024, 3, 15);

	private const int BitsPerWord = 64;

	internal static SolarSchoolSlotLocalData LoadLocalSlot(int activityId, int slotId)
	{
		SolarSchoolLocalStorageData player = LocalStorage.GetPlayer<SolarSchoolLocalStorageData>(ELocalStoragePlayerKey.SolarSchoolLocalRecords);
		if (player == null || !player.Activities.TryGetValue(activityId, out SolarSchoolActivityLocalData value) || !value.Slots.TryGetValue(slotId, out SolarSchoolSlotLocalData value2))
		{
			return new SolarSchoolSlotLocalData();
		}
		return CloneLocalSlot(value2);
	}

	internal static bool SaveLocalSlot(int activityId, int slotId, SolarSchoolSlotLocalData slotData)
	{
		if (activityId <= 0 || slotId < 0)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("slotId", slotId);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 保存本地记录失败：存档定位参数非法", (ReadOnlySpan<(string, object)>)buffer);
			return false;
		}
		SolarSchoolLocalStorageData solarSchoolLocalStorageData = LocalStorage.GetPlayer<SolarSchoolLocalStorageData>(ELocalStoragePlayerKey.SolarSchoolLocalRecords) ?? new SolarSchoolLocalStorageData();
		Dictionary<int, SolarSchoolActivityLocalData> dictionary = CloneLocalActivities(solarSchoolLocalStorageData.Activities);
		if (!dictionary.TryGetValue(activityId, out var value))
		{
			value = new SolarSchoolActivityLocalData();
		}
		Dictionary<int, SolarSchoolSlotLocalData> dictionary2 = CloneLocalSlots(value.Slots);
		dictionary2[slotId] = CloneLocalSlot(slotData);
		dictionary[activityId] = new SolarSchoolActivityLocalData
		{
			Slots = dictionary2
		};
		SolarSchoolLocalStorageData value2 = new SolarSchoolLocalStorageData
		{
			Activities = dictionary,
			RedDots = CloneRedDotMap(solarSchoolLocalStorageData.RedDots)
		};
		if (LocalStorage.SetPlayer(ELocalStoragePlayerKey.SolarSchoolLocalRecords, value2))
		{
			return true;
		}
		Log instance2 = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
		buffer2[0] = ("activityId", activityId);
		buffer2[1] = ("slotId", slotId);
		instance2.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 保存本地记录失败：LocalStorage 写入失败", (ReadOnlySpan<(string, object)>)buffer2);
		return false;
	}

	internal static SolarSchoolSlotLocalData AddLocalRecord(SolarSchoolSlotLocalData source, ESolarSchoolLocalRecordType recordType, int recordId)
	{
		Dictionary<ESolarSchoolLocalRecordType, HashSet<int>> dictionary = CloneLocalRecords(source.Records);
		HashSet<int> hashSet = (dictionary.TryGetValue(recordType, out var value) ? new HashSet<int>(value) : new HashSet<int>());
		hashSet.Add(recordId);
		dictionary[recordType] = hashSet;
		return new SolarSchoolSlotLocalData
		{
			Records = dictionary
		};
	}

	internal static SolarSchoolSlotLocalData CloneLocalSlot(SolarSchoolSlotLocalData source)
	{
		return new SolarSchoolSlotLocalData
		{
			Records = CloneLocalRecords(source.Records)
		};
	}

	private static Dictionary<int, SolarSchoolActivityLocalData> CloneLocalActivities(IReadOnlyDictionary<int, SolarSchoolActivityLocalData> source)
	{
		Dictionary<int, SolarSchoolActivityLocalData> dictionary = new Dictionary<int, SolarSchoolActivityLocalData>(source.Count);
		foreach (var (key, solarSchoolActivityLocalData2) in source)
		{
			dictionary[key] = new SolarSchoolActivityLocalData
			{
				Slots = CloneLocalSlots(solarSchoolActivityLocalData2.Slots)
			};
		}
		return dictionary;
	}

	private static Dictionary<int, SolarSchoolSlotLocalData> CloneLocalSlots(IReadOnlyDictionary<int, SolarSchoolSlotLocalData> source)
	{
		Dictionary<int, SolarSchoolSlotLocalData> dictionary = new Dictionary<int, SolarSchoolSlotLocalData>(source.Count);
		foreach (var (key, source2) in source)
		{
			dictionary[key] = CloneLocalSlot(source2);
		}
		return dictionary;
	}

	private static Dictionary<ESolarSchoolLocalRecordType, HashSet<int>> CloneLocalRecords(IReadOnlyDictionary<ESolarSchoolLocalRecordType, HashSet<int>> source)
	{
		Dictionary<ESolarSchoolLocalRecordType, HashSet<int>> dictionary = new Dictionary<ESolarSchoolLocalRecordType, HashSet<int>>(source.Count);
		foreach (var (key, collection) in source)
		{
			dictionary[key] = new HashSet<int>(collection);
		}
		return dictionary;
	}

	internal static SolarSchoolRedDotLocalData LoadRedDotData(int activityId)
	{
		SolarSchoolLocalStorageData player = LocalStorage.GetPlayer<SolarSchoolLocalStorageData>(ELocalStoragePlayerKey.SolarSchoolLocalRecords);
		if (player == null || !player.RedDots.TryGetValue(activityId, out SolarSchoolRedDotLocalData value) || value == null)
		{
			return new SolarSchoolRedDotLocalData();
		}
		return CloneRedDotData(value);
	}

	internal static bool SaveRedDotData(int activityId, SolarSchoolRedDotLocalData data)
	{
		if (activityId <= 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 保存红点记录失败：活动 id 非法", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return false;
		}
		SolarSchoolLocalStorageData solarSchoolLocalStorageData = LocalStorage.GetPlayer<SolarSchoolLocalStorageData>(ELocalStoragePlayerKey.SolarSchoolLocalRecords) ?? new SolarSchoolLocalStorageData();
		Dictionary<int, SolarSchoolRedDotLocalData> dictionary = CloneRedDotMap(solarSchoolLocalStorageData.RedDots);
		dictionary[activityId] = CloneRedDotData(data);
		if (LocalStorage.SetPlayer(ELocalStoragePlayerKey.SolarSchoolLocalRecords, new SolarSchoolLocalStorageData
		{
			Activities = CloneLocalActivities(solarSchoolLocalStorageData.Activities),
			RedDots = dictionary
		}))
		{
			return true;
		}
		Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 保存红点记录失败：LocalStorage 写入失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		return false;
	}

	private static SolarSchoolRedDotLocalData CloneRedDotData(SolarSchoolRedDotLocalData source)
	{
		return new SolarSchoolRedDotLocalData
		{
			GoEntranceRedDotConsumed = source.GoEntranceRedDotConsumed,
			ViewedGalleryIds = new HashSet<int>(source.ViewedGalleryIds),
			TabAckedGalleryIds = new HashSet<int>(source.TabAckedGalleryIds)
		};
	}

	private static Dictionary<int, SolarSchoolRedDotLocalData> CloneRedDotMap(IReadOnlyDictionary<int, SolarSchoolRedDotLocalData> source)
	{
		Dictionary<int, SolarSchoolRedDotLocalData> dictionary = new Dictionary<int, SolarSchoolRedDotLocalData>(source.Count);
		foreach (var (key, source2) in source)
		{
			dictionary[key] = CloneRedDotData(source2);
		}
		return dictionary;
	}

	public static float CalcSuccessRate(int activityId, int[] attrValues, int[] lowers, int[] uppers, float[] weights, int p)
	{
		float num = 0f;
		for (int i = 1; i <= 5; i++)
		{
			int num2 = i - 1;
			num += weights[num2] * CalcAttrHitRatio(attrValues[num2], lowers[num2], uppers[num2]);
		}
		int paramNumber = SolarSchoolConfig.Instance.GetParamNumber(activityId, "TiredThreshold");
		int paramNumber2 = SolarSchoolConfig.Instance.GetParamNumber(activityId, "SickThreshold");
		return Math.Min(Math.Max(num, 0.5f) * CalcFatigueFactor(p, paramNumber, paramNumber2), 1f);
	}

	public static float CalcAttrHitRatio(int value, int lower, int upper)
	{
		if (value <= lower)
		{
			return 0f;
		}
		if (value >= upper)
		{
			return 1f;
		}
		return (float)(value - lower) / (float)(upper - lower);
	}

	public static float CalcFatigueFactor(int p, int a, int b)
	{
		return CalcFatigueStage(p, a, b) switch
		{
			ESolarSchoolFatigueStage.Healthy => 2f, 
			ESolarSchoolFatigueStage.Tired => 1f, 
			_ => 0f, 
		};
	}

	public static ESolarSchoolFatigueStage CalcFatigueStage(int p, int a, int b)
	{
		if (p < a)
		{
			return ESolarSchoolFatigueStage.Healthy;
		}
		if (p < b)
		{
			return ESolarSchoolFatigueStage.Tired;
		}
		return ESolarSchoolFatigueStage.Sick;
	}

	public static string GetAttrValueText(ESolarSchoolSecondAttr attr, int value)
	{
		if (attr != ESolarSchoolSecondAttr.Fatigue)
		{
			return value.ToString();
		}
		return $"{value}%";
	}

	public static string GetAttrDeltaText(ESolarSchoolSecondAttr attr, int delta)
	{
		string attrValueText = GetAttrValueText(attr, delta);
		if (delta <= 0)
		{
			return attrValueText;
		}
		return "+" + attrValueText;
	}

	public static int CalcAttrRankTier(SolarSchoolAttr config, int value)
	{
		int[] ranksArray = config.GetRanksArray();
		int result = 0;
		for (int i = 0; i < ranksArray.Length && value >= ranksArray[i]; i++)
		{
			result = i + 1;
		}
		return result;
	}

	public static float CalcAttrRankRatio(SolarSchoolAttr config, int value)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		int[] ranksArray = config.GetRanksArray();
		if (ranksArray.Length == 0)
		{
			return CalcRatio(value, config.MinValue, config.MaxValue);
		}
		int num = CalcAttrRankTier(config, value);
		if (num >= ranksArray.Length)
		{
			return 1f;
		}
		return CalcRatio(value, (num == 0) ? config.MinValue : ranksArray[num - 1], ranksArray[num]);
	}

	private static float CalcRatio(int value, int lower, int upper)
	{
		if (upper <= lower)
		{
			if (value < upper)
			{
				return 0f;
			}
			return 1f;
		}
		return Math.Clamp((float)(value - lower) / (float)(upper - lower), 0f, 1f);
	}

	public static void CollectOptionRows(int activityId, int instanceId, ESolarSchoolOptionOwnerType ownerType, Dictionary<int, List<SolarSchoolOptions>> result)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		result.Clear();
		foreach (SolarSchoolOptions option in SolarSchoolConfig.Instance.GetOptionList(activityId, instanceId, (int)ownerType))
		{
			SolarSchoolOptions current = option;
			if (!result.TryGetValue(current.OwnerId, out List<SolarSchoolOptions> value))
			{
				value = new List<SolarSchoolOptions>();
				result[current.OwnerId] = value;
			}
			value.Add(current);
		}
		foreach (List<SolarSchoolOptions> value2 in result.Values)
		{
			value2.Sort((SolarSchoolOptions a, SolarSchoolOptions b) => a.Sort.CompareTo(b.Sort));
		}
	}

	public static List<SolarSchoolOptionInfo> CheckOptions(List<SolarSchoolOptions>? rows)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolOptionInfo> list = new List<SolarSchoolOptionInfo>();
		if (rows == null)
		{
			return list;
		}
		foreach (SolarSchoolOptions row in rows)
		{
			SolarSchoolOptions current = row;
			if (current.ConditionId == 0 || ActivityConditionCenter.Instance.CheckGroup(current.ConditionId))
			{
				list.Add(new SolarSchoolOptionInfo(current, canClick: true));
			}
			else if (current.LockMode == 1)
			{
				list.Add(new SolarSchoolOptionInfo(current, canClick: false));
			}
		}
		return list;
	}

	public static string GetConditionHintText(int conditionGroupId)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		if (conditionGroupId == 0)
		{
			return string.Empty;
		}
		Nullable val = ActivityConditionConfig.Instance?.GetConditionGroupConfig(conditionGroupId);
		object textId;
		if (!val.HasValue)
		{
			textId = null;
		}
		else
		{
			ActivityConditionGroup valueOrDefault = val.GetValueOrDefault();
			textId = valueOrDefault.HintText;
		}
		return GetTextWithPlaceholder((string?)textId);
	}

	public static List<SolarSchoolJumpAccessInfo> CollectQuestRewardJumps(int rewardId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0033: Unknown result type (might be due to invalid IL or missing references)
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_0079: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolJumpAccessInfo> list = new List<SolarSchoolJumpAccessInfo>();
		Nullable questReward = SolarSchoolConfig.Instance.GetQuestReward(rewardId);
		if (!questReward.HasValue)
		{
			return list;
		}
		SolarSchoolQuestReward value = questReward.Value;
		if (value.JumpMap >= 0)
		{
			value = questReward.Value;
			list.Add(new SolarSchoolJumpAccessInfo(ESolarSchoolJumpAccess.Map, value.JumpMap));
		}
		value = questReward.Value;
		if (value.JumpSchedule >= 0)
		{
			value = questReward.Value;
			list.Add(new SolarSchoolJumpAccessInfo(ESolarSchoolJumpAccess.Schedule, value.JumpSchedule));
		}
		value = questReward.Value;
		if (value.JumpFriend >= 0)
		{
			value = questReward.Value;
			list.Add(new SolarSchoolJumpAccessInfo(ESolarSchoolJumpAccess.Friend, value.JumpFriend));
		}
		return list;
	}

	public static void RunQuestRewardJump(SolarSchoolJumpAccessInfo info)
	{
		switch (info.Access)
		{
		case ESolarSchoolJumpAccess.Map:
			if (info.Param == 0)
			{
				SolarSchoolGamePlayModel.Instance.OpenMapView();
				break;
			}
			SolarSchoolGamePlayModel.Instance.OpenMapView(new SolarSchoolMapPanelParam
			{
				FocusLocationId = info.Param
			});
			break;
		case ESolarSchoolJumpAccess.Schedule:
			SolarSchoolGamePlayModel.Instance.TryOpenScheduleView();
			break;
		case ESolarSchoolJumpAccess.Friend:
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolInfoOverviewView, new SolarSchoolInfoOverviewViewParam
			{
				TargetTabViewName = EUiTabViewName.SolarSchoolInfoFriendTabView,
				TargetRoleId = info.Param
			});
			break;
		}
	}

	public static string GetJumpAccessTextKey(SolarSchoolJumpAccessInfo info)
	{
		ESolarSchoolJumpAccess access = info.Access;
		int param = info.Param;
		return access switch
		{
			ESolarSchoolJumpAccess.Map => (param == 0) ? "SolarSchool_QuestTree_Jump4" : "SolarSchool_QuestTree_Jump1", 
			ESolarSchoolJumpAccess.Schedule => "SolarSchool_QuestTree_Jump2", 
			ESolarSchoolJumpAccess.Friend => (param == 0) ? "SolarSchool_QuestTree_Jump5" : "SolarSchool_QuestTree_Jump3", 
			_ => string.Empty, 
		};
	}

	public static string GetJumpAccessNameTextId(SolarSchoolJumpAccessInfo info)
	{
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		if (info.Param <= 0)
		{
			return string.Empty;
		}
		string text;
		switch (info.Access)
		{
		case ESolarSchoolJumpAccess.Map:
		{
			object obj2;
			if (info.Param != 0)
			{
				Nullable location = SolarSchoolConfig.Instance.GetLocation(info.Param);
				if (!location.HasValue)
				{
					obj2 = null;
				}
				else
				{
					SolarSchoolLocation valueOrDefault2 = location.GetValueOrDefault();
					obj2 = valueOrDefault2.Name;
				}
			}
			else
			{
				obj2 = string.Empty;
			}
			text = (string)obj2;
			break;
		}
		case ESolarSchoolJumpAccess.Friend:
		{
			object obj;
			if (info.Param != 0)
			{
				Nullable role = SolarSchoolConfig.Instance.GetRole(info.Param);
				if (!role.HasValue)
				{
					obj = null;
				}
				else
				{
					SolarSchoolRole valueOrDefault = role.GetValueOrDefault();
					obj = valueOrDefault.Name;
				}
			}
			else
			{
				obj = string.Empty;
			}
			text = (string)obj;
			break;
		}
		default:
			text = string.Empty;
			break;
		}
		return text ?? string.Empty;
	}

	public static void ShowTipsPopup(int itemId, int count = 0, Action? onClose = null)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolTipsPopupView, new SolarSchoolTipsPopupParam
		{
			ItemId = itemId,
			Count = count,
			CloseCallback = onClose
		});
	}

	public static void ShowItemDetailPopup(int itemId, int count = 0, Action? onClose = null)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolTipsPopupView, new SolarSchoolTipsPopupParam
		{
			ItemId = itemId,
			Count = count,
			ShowTitle = false,
			CloseCallback = onClose
		});
	}

	public static void ShowCostConfirmPopup(int confirmConfigId, int costNum, Action onConfirm)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)confirmConfigId);
		confirmBoxDataNew.SetTextArgs(costNum.ToString());
		confirmBoxDataNew.FunctionMap[2] = onConfirm;
		ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
	}

	public static void ShowNotEnoughPopup(int confirmConfigId)
	{
		if (confirmConfigId > 0)
		{
			ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew((EConfirmBoxConfigId)confirmConfigId);
			ConfirmBoxController.Instance.ShowConfirmBoxNew(confirmBoxDataNew);
		}
	}

	public static void ShowBuildPopup(string tipsKey, string iconPath, Action? onConfirm = null, Action? onClose = null, params object?[] tipsArgs)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolBuildPopupView, new SolarSchoolBuildPopupParam
		{
			TipsKey = tipsKey,
			TipsArgs = tipsArgs,
			IconPath = iconPath,
			OnConfirm = onConfirm,
			CloseCallback = onClose
		});
	}

	public static void ShowFavorLevelUpPopup(int roleId, int previousLevel, int finalLevel, Action? onClose = null, Action? onOpenFailed = null)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolFavorLevelUpPopupView, new SolarSchoolFavorLevelUpPopupParam
		{
			RoleId = roleId,
			PreviousLevel = previousLevel,
			FinalLevel = finalLevel,
			CloseCallback = onClose
		}, (bool success, int _) =>
		{
			if (!success)
			{
				onOpenFailed?.Invoke();
			}
		});
	}

	public static void ShowBehaviorDonePopup(int behaviorId, Action? onClose = null, string? textKey = null, bool showAttrList = true)
	{
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolBehaviorDonePopupView, new SolarSchoolBehaviorDonePopupParam
		{
			BehaviorId = behaviorId,
			CloseCallback = onClose,
			TextKey = (textKey ?? string.Empty),
			ShowAttrList = showAttrList
		});
	}

	public static void ShowBehaviorLevelUpPopup(int behaviorId, Action? onClose = null)
	{
		ConfirmBoxDataNew confirmBoxDataNew = new ConfirmBoxDataNew(EConfirmBoxConfigId.SolarSchoolBehaviorLevelUp)
		{
			DestroyFunction = onClose
		};
		confirmBoxDataNew.SetTextArgs(SolarSchoolGamePlayModel.Instance.PlayerData.GetBehaviorName(behaviorId) ?? string.Empty);
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolConfirmPopupView, confirmBoxDataNew);
	}

	public static List<IActivityConditionData> BuildConditionDataList(int conditionGroupId, Dictionary<int, (string TitleId, string IconPath)>? extraMap = null)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_008d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		List<IActivityConditionData> list = new List<IActivityConditionData>();
		if (!ActivityConditionCenter.Instance.TryGetGroupConditionIds(conditionGroupId, out IReadOnlyList<int> conditionIds))
		{
			return list;
		}
		foreach (int item in conditionIds)
		{
			Nullable conditionConfig = ActivityConditionConfig.Instance.GetConditionConfig(item);
			if (conditionConfig.HasValue)
			{
				ActivityCondition value = conditionConfig.Value;
				if (!string.IsNullOrEmpty(value.Description))
				{
					(string, string) tuple = ((extraMap != null && extraMap.TryGetValue(item, out (string, string) value2)) ? value2 : (string.Empty, string.Empty));
					SolarSchoolUnlockConditionData solarSchoolUnlockConditionData = new SolarSchoolUnlockConditionData
					{
						ConditionId = item
					};
					value = conditionConfig.Value;
					solarSchoolUnlockConditionData.ConditionTextId = value.Description;
					solarSchoolUnlockConditionData.IsFinished = ActivityConditionCenter.Instance.CheckCondition(item);
					(solarSchoolUnlockConditionData.TitleId, solarSchoolUnlockConditionData.IconPath) = tuple;
					list.Add(solarSchoolUnlockConditionData);
				}
			}
		}
		return list;
	}

	public static void ShowUnlockItemPopup(int conditionGroupId, string? titleId = null, Dictionary<int, (string TitleId, string IconPath)>? extraMap = null, Action? onClose = null)
	{
		if (!ActivityConditionCenter.Instance.TryGetGroupConditionIds(conditionGroupId, out IReadOnlyList<int> _))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 解锁弹窗的条件组不存在", new ReadOnlySpan<(string, object)>(("conditionGroupId", (object)conditionGroupId)));
		}
		else
		{
			UiManager.Instance.OpenView(EUiViewName.SolarSchoolUnlockItemPopupView, new SolarSchoolUnlockItemPopupParam(conditionGroupId, BuildConditionDataList(conditionGroupId, extraMap), titleId, onClose));
		}
	}

	public static void ShowJumpAccessPopup(List<SolarSchoolJumpAccessInfo> jumps, Action<SolarSchoolJumpAccessInfo> onSelected, Action? onClose = null)
	{
		if (jumps.Count == 0)
		{
			return;
		}
		SolarSchoolJumpAccessPopupParam solarSchoolJumpAccessPopupParam = new SolarSchoolJumpAccessPopupParam
		{
			TitleId = "SolarSchool_QuestTree_NodeTitle",
			TipsId = "SolarSchool_QuestTree_NodeDesc",
			CloseCallback = onClose
		};
		foreach (SolarSchoolJumpAccessInfo jump in jumps)
		{
			solarSchoolJumpAccessPopupParam.DataList.Add(new SolarSchoolJumpAccessItemData
			{
				Info = jump,
				TextId = GetJumpAccessTextKey(jump),
				TextParam = GetJumpAccessNameTextId(jump),
				OnJump = () =>
				{
					onSelected(jump);
				}
			});
		}
		UiManager.Instance.OpenView(EUiViewName.SolarSchoolJumpAccessPopupView, solarSchoolJumpAccessPopupParam);
	}

	public static int CalcExamBaseScore(int examId, int[] attrValues)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0142: Unknown result type (might be due to invalid IL or missing references)
		//IL_0147: Unknown result type (might be due to invalid IL or missing references)
		Nullable exam = SolarSchoolConfig.Instance.GetExam(examId);
		if (!exam.HasValue)
		{
			return 0;
		}
		SolarSchoolExam value = exam.Value;
		int[] attrMaxArray = value.GetAttrMaxArray();
		value = exam.Value;
		int[] attrWeightArray = value.GetAttrWeightArray();
		float num = 0f;
		int num2 = 0;
		for (int i = 1; i <= 5; i++)
		{
			int num3 = i - 1;
			if (num3 >= attrWeightArray.Length || num3 >= attrMaxArray.Length || num3 >= attrValues.Length)
			{
				break;
			}
			int num4 = attrWeightArray[num3];
			if (num4 != 0)
			{
				int num5 = attrMaxArray[num3];
				if (num5 <= 0)
				{
					Log instance = Log.Instance;
					_003C_003Ey__InlineArray3<(string, object)> buffer = default;
					buffer[0] = ("examId", examId);
					buffer[1] = ("attrType", i);
					buffer[2] = ("weight", num4);
					instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Exam] 考验属性配了权重但没配属性值，跳过该维", (ReadOnlySpan<(string, object)>)buffer);
				}
				else
				{
					num += Math.Min((float)attrValues[num3] / (float)num5, 1f) * (float)num4;
					num2 += num4;
				}
			}
		}
		if (num2 <= 0)
		{
			return 0;
		}
		value = exam.Value;
		return (int)Math.Round((float)value.ScoreMax * num / (float)num2);
	}

	public static bool CanPlaceInSlot(SolarSchoolBehavior behavior, ESolarSchoolTimeSlot slot)
	{
		for (int i = 0; i < behavior.AvailableTimeSlotLength; i++)
		{
			if (behavior.AvailableTimeSlot(i) == (int)slot)
			{
				return true;
			}
		}
		return false;
	}

	public static ESolarSchoolTimeSlot[] GetAvailableSlots(SolarSchoolBehavior behavior)
	{
		ESolarSchoolTimeSlot[] array = new ESolarSchoolTimeSlot[behavior.AvailableTimeSlotLength];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = (ESolarSchoolTimeSlot)behavior.AvailableTimeSlot(i);
		}
		return array;
	}

	public static string GetOccupyTagText(ESolarSchoolTimeSlot slot)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(slot);
		object obj;
		if (!timeSlot.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolTimeSlot valueOrDefault = timeSlot.GetValueOrDefault();
			obj = valueOrDefault.ShortName;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return string.Format(ConfigMultiTextLang.GetLocalTextNew("SolarSchool_OptionOccupiedTime", (string)null) ?? string.Empty, ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? string.Empty);
	}

	public static string GetWeekdayText(DayOfWeek dayOfWeek)
	{
		return ConfigMultiTextLang.GetLocalTextNew(dayOfWeek switch
		{
			DayOfWeek.Monday => "SolarSchool_WeekdayMonday", 
			DayOfWeek.Tuesday => "SolarSchool_WeekdayTuesday", 
			DayOfWeek.Wednesday => "SolarSchool_WeekdayWednesday", 
			DayOfWeek.Thursday => "SolarSchool_WeekdayThursday", 
			DayOfWeek.Friday => "SolarSchool_WeekdayFriday", 
			DayOfWeek.Saturday => "SolarSchool_WeekdaySaturday", 
			_ => "SolarSchool_WeekdaySunday", 
		}, (string)null) ?? string.Empty;
	}

	public static string GetLoadingWeekdayText(DayOfWeek dayOfWeek)
	{
		return ConfigMultiTextLang.GetLocalTextNew(dayOfWeek switch
		{
			DayOfWeek.Monday => "SolarSchool_WeekdayMonday2", 
			DayOfWeek.Tuesday => "SolarSchool_WeekdayTuesday2", 
			DayOfWeek.Wednesday => "SolarSchool_WeekdayWednesday2", 
			DayOfWeek.Thursday => "SolarSchool_WeekdayThursday2", 
			DayOfWeek.Friday => "SolarSchool_WeekdayFriday2", 
			DayOfWeek.Saturday => "SolarSchool_WeekdaySaturday2", 
			_ => "SolarSchool_WeekdaySunday2", 
		}, (string)null) ?? string.Empty;
	}

	public static string GetDayTransitionSequenceName(ESolarSchoolMapTimePhase phase)
	{
		if (phase != ESolarSchoolMapTimePhase.Dusk)
		{
			return "Day_To_Day";
		}
		return "Dusk_To_Day";
	}

	public static string GetTimeSlotText(ESolarSchoolTimeSlot slot)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		Nullable timeSlot = SolarSchoolConfig.Instance.GetTimeSlot(slot);
		object obj;
		if (!timeSlot.HasValue)
		{
			obj = null;
		}
		else
		{
			SolarSchoolTimeSlot valueOrDefault = timeSlot.GetValueOrDefault();
			obj = valueOrDefault.Name;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		string text = (string)obj;
		if (string.IsNullOrEmpty(text))
		{
			return string.Empty;
		}
		return ConfigMultiTextLang.GetLocalTextNew(text, (string)null) ?? string.Empty;
	}

	public static string GetTextWithPlaceholder(string? textId)
	{
		if (string.IsNullOrEmpty(textId))
		{
			return string.Empty;
		}
		return ReplacePlaceholder(ConfigMultiTextLang.GetLocalTextNew(textId, (string)null));
	}

	public static string ReplacePlaceholder(string? content)
	{
		if (string.IsNullOrEmpty(content))
		{
			return string.Empty;
		}
		return Regex.Replace(content, "\\{(?<Key>\\w+)(?::(?<Param>[^}]*))?\\}", (Match match) => GetPlaceholderText(match.Groups["Key"].Value, match.Groups["Param"].Value) ?? match.Value);
	}

	private static string? GetPlaceholderText(string key, string param)
	{
		if (!Enum.TryParse<ESolarSchoolTextPlaceholder>(key, out var result))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("key", key);
			buffer[1] = ("param", param);
			instance.Info((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Text] 未知的文本占位符 Key", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		switch (result)
		{
		case ESolarSchoolTextPlaceholder.Rank:
		{
			if (!TryGetExamResult(result, param, out SolarSchoolExamResult result3))
			{
				return null;
			}
			return result3.Rank.ToString();
		}
		case ESolarSchoolTextPlaceholder.Score:
		{
			if (!TryGetExamResult(result, param, out SolarSchoolExamResult result2))
			{
				return null;
			}
			string rankIcon = result2.GetRankIcon();
			if (!string.IsNullOrEmpty(rankIcon))
			{
				return BuildScoreIconRichText(rankIcon);
			}
			return null;
		}
		default:
		{
			Log instance2 = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer2 = default;
			buffer2[0] = ("placeholder", result);
			buffer2[1] = ("param", param);
			instance2.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool][Text] 文本占位符没有对应的取值实现", (ReadOnlySpan<(string, object)>)buffer2);
			return null;
		}
		}
	}

	private static string BuildScoreIconRichText(string iconPath)
	{
		int num = SolarSchoolConfig.Instance.GetParamNumber(SolarSchoolGamePlayModel.Instance.GetActivityId(), "ScoreTexInTxtRate", 10000);
		if (num <= 0)
		{
			num = 10000;
		}
		string value = ((float)num / 10000f).ToString("0.####");
		return $"<texture={iconPath},{value}/>";
	}

	private static bool TryGetExamResult(ESolarSchoolTextPlaceholder placeholder, string param, [NotNullWhen(true)] out SolarSchoolExamResult? result)
	{
		result = null;
		if (!int.TryParse(param, out var result2) || result2 <= 0)
		{
			return false;
		}
		if (!SolarSchoolGamePlayModel.Instance.PlayerData.TryGetExamResult(result2, out result))
		{
			return false;
		}
		return true;
	}

	public static void PlayAudio(string? audioId)
	{
		if (!StringUtils.IsEmpty(audioId))
		{
			AudioSystem.Instance.PostEvent(audioId);
		}
	}

	public static int GetRoleSpineIdByScene(ESolarSchoolSpineScene scene)
	{
		bool flag = SolarSchoolGamePlayModel.Instance.GetPlayerGender() == EPlayerGender.Male;
		string text = scene switch
		{
			ESolarSchoolSpineScene.ChoiceEnter => flag ? "HeroChoiceEnterSpineIdList" : "HeroineChoiceEnterSpineIdList", 
			ESolarSchoolSpineScene.ChoiceCorrect => flag ? "HeroChoiceCorrectSpineIdList" : "HeroineChoiceCorrectSpineIdList", 
			ESolarSchoolSpineScene.ChoiceFail => flag ? "HeroChoiceFailSpineIdList" : "HeroineChoiceFailSpineIdList", 
			ESolarSchoolSpineScene.Shop => "ShopSpineIdList", 
			ESolarSchoolSpineScene.ShopBuy => "ShopSpineIdListBuy", 
			_ => string.Empty, 
		};
		if (StringUtils.IsEmpty(text))
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 角色场景没有对应的活动参数键", new ReadOnlySpan<(string, object)>(("scene", (object)scene)));
			return 0;
		}
		IReadOnlyList<int> paramIntArray = SolarSchoolConfig.Instance.GetParamIntArray(SolarSchoolGamePlayModel.Instance.GetActivityId(), text);
		if (paramIntArray.Count == 0)
		{
			return 0;
		}
		return paramIntArray[RandomSystem.GetRandomInteger() % paramIntArray.Count];
	}

	public static List<SolarSchoolEnding> FilterAvailableEndings(IEnumerable<SolarSchoolEnding> source, ESolarSchoolEndingType endingType)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolEnding> list = new List<SolarSchoolEnding>();
		foreach (SolarSchoolEnding item in source)
		{
			SolarSchoolEnding current = item;
			if (current.EndingType == (int)endingType && (current.ConditionId == 0 || ActivityConditionCenter.Instance.CheckGroup(current.ConditionId)))
			{
				list.Add(current);
			}
		}
		NoLinq.SortStable<SolarSchoolEnding>(list, (Comparison<SolarSchoolEnding>)((SolarSchoolEnding left, SolarSchoolEnding right) =>
		{
			int num = left.Sort.CompareTo(right.Sort);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		}));
		return list;
	}

	public static int ToMonthDay(int month, int day)
	{
		return month * 100 + day;
	}

	public static DateTime GetDate(int dayIndex)
	{
		return CalendarAnchor.AddDays(dayIndex - 1);
	}

	public static (int Month, int Day) GetMonthDay(int dayIndex)
	{
		DateTime date = GetDate(dayIndex);
		return (Month: date.Month, Day: date.Day);
	}

	public static DayOfWeek? GetDayOfWeek(int month, int day)
	{
		int year = ((ToMonthDay(month, day) < ToMonthDay(CalendarAnchor.Month, CalendarAnchor.Day)) ? (CalendarAnchor.Year + 1) : CalendarAnchor.Year);
		bool flag = ((month < 1 || month > 12) ? true : false);
		if (flag || day < 1 || day > DateTime.DaysInMonth(year, month))
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("month", month);
			buffer[1] = ("day", day);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 日期非法，无法计算周几", (ReadOnlySpan<(string, object)>)buffer);
			return null;
		}
		return new DateTime(year, month, day).DayOfWeek;
	}

	public static int GetWeekday(int dayIndex)
	{
		DayOfWeek dayOfWeek = GetDate(dayIndex).DayOfWeek;
		if (dayOfWeek != DayOfWeek.Sunday)
		{
			return (int)dayOfWeek;
		}
		return 7;
	}

	public static int GetMondayDayIndex(int dayIndex)
	{
		return dayIndex - (GetWeekday(dayIndex) - 1);
	}

	public static int GetFirstMondayDayIndex()
	{
		int mondayDayIndex = GetMondayDayIndex(1);
		if (mondayDayIndex < 1)
		{
			return mondayDayIndex + 7;
		}
		return mondayDayIndex;
	}

	public static ESolarSchoolDayType GetDayType(int dayIndex)
	{
		DayOfWeek dayOfWeek = GetDate(dayIndex).DayOfWeek;
		if ((dayOfWeek != DayOfWeek.Sunday && dayOfWeek != DayOfWeek.Saturday) || 1 == 0)
		{
			return ESolarSchoolDayType.Weekday;
		}
		return ESolarSchoolDayType.Weekend;
	}

	public static void SetSaveBit(RepeatedField<long> bits, int bitFlag)
	{
		if (bitFlag >= 0)
		{
			int num = bitFlag / 64;
			while (bits.Count <= num)
			{
				bits.Add(0L);
			}
			int num2 = num;
			bits[num2] |= 1L << bitFlag % 64;
		}
	}

	public static bool GetSaveBit(RepeatedField<long> bits, int bitFlag)
	{
		if (bitFlag < 0)
		{
			return false;
		}
		int num = bitFlag / 64;
		if (num >= bits.Count)
		{
			return false;
		}
		return (bits[num] & (1L << bitFlag % 64)) != 0;
	}

	public static long SetSaveBit(long bits, int bitFlag)
	{
		if (bitFlag < 0)
		{
			return bits;
		}
		if (bitFlag >= 64)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)38, "[SolarSchool] 单字位图 BitFlag 越界，该位丢失", new ReadOnlySpan<(string, object)>(("bitFlag", (object)bitFlag)));
			return bits;
		}
		return bits | (1L << bitFlag);
	}

	public static bool GetSaveBit(long bits, int bitFlag)
	{
		if (bitFlag < 0 || bitFlag >= 64)
		{
			return false;
		}
		return (bits & (1L << bitFlag)) != 0;
	}
}

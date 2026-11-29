using System;
using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.ActivityCondition;

namespace CSharpScript.Game.Module.SolarSchool;

[Config(0)]
public class SolarSchoolConfig : ConfigBase
{
	private static SolarSchoolConfig? _Instance;

	public static SolarSchoolConfig Instance => _Instance;

	public Nullable GetViewInfo(string viewName)
	{
		return ConfigSolarSchoolViewInfoByViewName.GetConfig(viewName, true);
	}

	public IReadOnlyList<SolarSchoolViewInfo> GetViewInfoList(int activityId)
	{
		return ConfigSolarSchoolViewInfoByActivityId.GetConfigList(activityId, true) ?? Array.Empty<SolarSchoolViewInfo>();
	}

	public Nullable GetActivityAction(int id)
	{
		Nullable config = ConfigActivityActionById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取 ActivityAction 配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetFlow(int id)
	{
		Nullable config = ConfigSolarSchoolFlowById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取 SolarSchoolFlow 配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolCalendar>? GetCalendarListByDayIndex(int dayIndex)
	{
		IReadOnlyList<SolarSchoolCalendar> configList = ConfigSolarSchoolCalendarByDayIndex.GetConfigList(dayIndex, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取日历列表失败", new ReadOnlySpan<(string, object)>(("dayIndex", (object)dayIndex)));
			return null;
		}
		return configList;
	}

	public Nullable GetCalendarDay(int activityId, int dayIndex)
	{
		return FindCalendarDay(activityId, dayIndex);
	}

	public bool HasCalendarDay(int activityId, int dayIndex)
	{
		return FindCalendarDay(activityId, dayIndex).HasValue;
	}

	private Nullable FindCalendarDay(int activityId, int dayIndex)
	{
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		//IL_00be: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ae: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b3: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolCalendar> configList = ConfigSolarSchoolCalendarByDayIndex.GetConfigList(dayIndex, true);
		if (configList == null || configList.Count == 0)
		{
			return null;
		}
		Nullable val = null;
		Nullable val2 = null;
		int num = 0;
		foreach (SolarSchoolCalendar item in configList)
		{
			SolarSchoolCalendar current = item;
			if (current.ActivityId != activityId)
			{
				continue;
			}
			SolarSchoolCalendar value;
			if (current.ConditionGroupId == 0)
			{
				num++;
				if (val2.HasValue)
				{
					int id = current.Id;
					value = val2.Value;
					if (id <= value.Id)
					{
						continue;
					}
				}
				val2 = current;
			}
			else
			{
				if (!ActivityConditionCenter.Instance.CheckGroup(current.ConditionGroupId))
				{
					continue;
				}
				if (val.HasValue)
				{
					int id2 = current.Id;
					value = val.Value;
					if (id2 <= value.Id)
					{
						continue;
					}
				}
				val = current;
			}
		}
		if (num >= 2)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray3<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("dayIndex", dayIndex);
			buffer[2] = ("fallbackCount", num);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 同一天配了多条兜底行(ConditionGroupId=0)，只有 Id 最大的会生效", (ReadOnlySpan<(string, object)>)buffer);
		}
		return val ?? val2;
	}

	public IReadOnlyList<SolarSchoolBehavior>? GetBehaviorListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolBehavior> configList = ConfigSolarSchoolBehaviorByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取行为列表失败(按活动)", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		}
		return configList;
	}

	public List<SolarSchoolBehavior> GetBehaviorListByBehaviorId(int activityId, int behaviorId)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolBehavior> list = new List<SolarSchoolBehavior>();
		IReadOnlyList<SolarSchoolBehavior> configList = ConfigSolarSchoolBehaviorByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取行为列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return list;
		}
		foreach (SolarSchoolBehavior item in configList)
		{
			SolarSchoolBehavior current = item;
			if (current.BehaviorId == behaviorId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable SelectBehaviorRow(int activityId, int behaviorId, int completedCount)
	{
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_0082: Unknown result type (might be due to invalid IL or missing references)
		//IL_0087: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolBehavior> behaviorListByBehaviorId = GetBehaviorListByBehaviorId(activityId, behaviorId);
		if (behaviorListByBehaviorId.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为无配表行", new ReadOnlySpan<(string, object)>(("behaviorId", (object)behaviorId)));
			return null;
		}
		Nullable result = null;
		foreach (SolarSchoolBehavior item in behaviorListByBehaviorId)
		{
			SolarSchoolBehavior current = item;
			if (current.RequireCount > completedCount)
			{
				continue;
			}
			if (result.HasValue)
			{
				int level = current.Level;
				SolarSchoolBehavior value = result.Value;
				if (level <= value.Level)
				{
					continue;
				}
			}
			result = current;
		}
		if (!result.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("behaviorId", behaviorId);
			buffer[1] = ("count", completedCount);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为无满足完成次数的等级行", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	public Nullable GetBehaviorRowByLevel(int activityId, int behaviorId, int level)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolBehavior> configList = ConfigSolarSchoolBehaviorByActivityId.GetConfigList(activityId, true);
		if (configList != null)
		{
			foreach (SolarSchoolBehavior item in configList)
			{
				SolarSchoolBehavior current = item;
				if (current.BehaviorId == behaviorId && current.Level == level)
				{
					return current;
				}
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("behaviorId", behaviorId);
		buffer[1] = ("level", level);
		instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 行为无指定等级的配表行", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public ESolarSchoolBehaviorType? GetBehaviorType(int activityId, int behaviorId)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolBehavior> configList = ConfigSolarSchoolBehaviorByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return null;
		}
		foreach (SolarSchoolBehavior item in configList)
		{
			SolarSchoolBehavior current = item;
			if (current.BehaviorId == behaviorId)
			{
				return (ESolarSchoolBehaviorType)current.BehaviorType;
			}
		}
		return null;
	}

	public Nullable GetItem(int id)
	{
		Nullable config = ConfigSolarSchoolItemById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取道具配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolItem>? GetAllItems()
	{
		IReadOnlyList<SolarSchoolItem> configList = ConfigSolarSchoolItemAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取全部道具配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolItem> GetItemListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolItem> configList = ConfigSolarSchoolItemByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取 SolarSchoolItem 列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolItem>();
		}
		return configList;
	}

	public Nullable GetItemEffect(int id)
	{
		Nullable config = ConfigSolarSchoolItemEffectById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取道具效果配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolItemEffect>? GetAllItemEffects()
	{
		IReadOnlyList<SolarSchoolItemEffect> configList = ConfigSolarSchoolItemEffectAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取全部道具效果配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetBuff(int id)
	{
		Nullable config = ConfigSolarSchoolBuffById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取 Buff 配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetBuffEffect(int id)
	{
		Nullable config = ConfigSolarSchoolBuffEffectById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取 Buff 效果配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetRewards(int id)
	{
		Nullable config = ConfigSolarSchoolRewardsById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取奖励组配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolRewards>? GetAllRewardGroups()
	{
		IReadOnlyList<SolarSchoolRewards> configList = ConfigSolarSchoolRewardsAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取全部奖励组配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetReward(int id)
	{
		Nullable config = ConfigSolarSchoolRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取奖励明细配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolReward>? GetAllRewards()
	{
		IReadOnlyList<SolarSchoolReward> configList = ConfigSolarSchoolRewardAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取全部奖励明细配置失败", default(ReadOnlySpan<(string, object)>));
		}
		return configList;
	}

	public Nullable GetRole(int id)
	{
		Nullable config = ConfigSolarSchoolRoleById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取角色配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolRole>? GetAllRoles(int activityId, ESolarSchoolRoleClassify classify = ESolarSchoolRoleClassify.Normal)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolRole> configList = ConfigSolarSchoolRoleByActivityId.GetConfigList(activityId, true);
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取全部角色配置失败", default(ReadOnlySpan<(string, object)>));
			return null;
		}
		List<SolarSchoolRole> list = new List<SolarSchoolRole>();
		foreach (SolarSchoolRole item in configList)
		{
			SolarSchoolRole current = item;
			if (current.Classify == (int)classify)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public Nullable GetRoleSchedule(int id)
	{
		Nullable config = ConfigSolarSchoolRoleScheduleById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取角色行程配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolRoleSchedule>? GetRoleScheduleList(int activityId)
	{
		IReadOnlyList<SolarSchoolRoleSchedule> configList = ConfigSolarSchoolRoleScheduleByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取角色行程列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		}
		return configList;
	}

	public Nullable GetQuest(int id)
	{
		Nullable config = ConfigSolarSchoolQuestById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetQuestNode(int id)
	{
		Nullable config = ConfigSolarSchoolQuestNodeById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务节点配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetQuestReward(int id)
	{
		Nullable config = ConfigSolarSchoolQuestRewardById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务奖励配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolQuest> GetQuestListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolQuest> configList = ConfigSolarSchoolQuestByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolQuest>();
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolQuestNode> GetQuestNodeListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolQuestNode> configList = ConfigSolarSchoolQuestNodeByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务节点列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolQuestNode>();
		}
		return configList;
	}

	public Nullable GetQuestDisplay(int id)
	{
		Nullable config = ConfigSolarSchoolQuestDisplayById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务展示配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolQuestDisplay> GetQuestDisplayListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolQuestDisplay> configList = ConfigSolarSchoolQuestDisplayByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取任务展示列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolQuestDisplay>();
		}
		return configList;
	}

	public Nullable GetQuestDisplayByDayIndex(int activityId, int dayIndex)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolQuestDisplay item in GetQuestDisplayListByActivityId(activityId))
		{
			SolarSchoolQuestDisplay current = item;
			if (dayIndex >= current.StartDayIndex && dayIndex <= current.EndDayIndex)
			{
				return current;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("activityId", activityId);
		buffer[1] = ("dayIndex", dayIndex);
		instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 当前天数没有对应的任务展示时间段，检查 SolarSchoolQuestDisplay 是否无缝覆盖", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public Nullable GetLocation(int id)
	{
		Nullable config = ConfigSolarSchoolLocationById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取地点配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolLocation> GetLocationListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolLocation> configList = ConfigSolarSchoolLocationByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return Array.Empty<SolarSchoolLocation>();
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolLocation> GetLocationList(int activityId, int instanceId)
	{
		IReadOnlyList<SolarSchoolLocation> configList = ConfigSolarSchoolLocationByActivityIdAndInstanceId.GetConfigList(activityId, instanceId, true);
		if (configList == null)
		{
			return Array.Empty<SolarSchoolLocation>();
		}
		return configList;
	}

	public Nullable GetActivityHomeLocation(int activityId)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolLocation item in GetLocationListByActivityId(activityId))
		{
			SolarSchoolLocation current = item;
			if (current.IsHome)
			{
				return current;
			}
		}
		Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 地点表未配 IsHome 的家", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		return null;
	}

	public Nullable GetEndLocation(int activityId, int instanceId)
	{
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		foreach (SolarSchoolLocation location in GetLocationList(activityId, instanceId))
		{
			SolarSchoolLocation current = location;
			if (current.IsEndLocation)
			{
				return current;
			}
		}
		return null;
	}

	public Nullable GetRoleFavorLevel(int roleId, int favorLevel)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolRoleFavorLevel> configList = ConfigSolarSchoolRoleFavorLevelByRoleId.GetConfigList(roleId, true);
		Nullable result = null;
		if (configList != null)
		{
			foreach (SolarSchoolRoleFavorLevel item in configList)
			{
				SolarSchoolRoleFavorLevel current = item;
				if (current.FavorLevel == favorLevel)
				{
					result = current;
					break;
				}
			}
		}
		if (!result.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("roleId", roleId);
			buffer[1] = ("favorLevel", favorLevel);
			instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取角色好感等级配置失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return result;
	}

	public IReadOnlyList<SolarSchoolRoleFavorLevel>? GetRoleFavorLevelList(int roleId)
	{
		IReadOnlyList<SolarSchoolRoleFavorLevel> configList = ConfigSolarSchoolRoleFavorLevelByRoleId.GetConfigList(roleId, true);
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取角色好感等级列表失败", new ReadOnlySpan<(string, object)>(("roleId", (object)roleId)));
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolRoleTalk>? GetRoleTalkList(int activityId, int roleId, ESolarSchoolRoleTalkType talkType)
	{
		return ConfigSolarSchoolRoleTalkByActivityIdAndRoleIdAndTalkType.GetConfigList(activityId, roleId, (int)talkType, true);
	}

	public Nullable GetRoleSpine(int id)
	{
		Nullable config = ConfigSolarSchoolRoleSpineById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取角色表现配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetShop(int id)
	{
		Nullable config = ConfigSolarSchoolShopById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取商店配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolShop>? GetShopListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolShop> configList = ConfigSolarSchoolShopByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取活动商店配置失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolShopRefresh>? GetShopRefreshListByShopId(int shopId)
	{
		IReadOnlyList<SolarSchoolShopRefresh> configList = ConfigSolarSchoolShopRefreshByShopId.GetConfigList(shopId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取商店刷新配置失败", new ReadOnlySpan<(string, object)>(("shopId", (object)shopId)));
		}
		return configList;
	}

	public Nullable GetShopRefresh(int shopId, int week)
	{
		Nullable config = ConfigSolarSchoolShopRefreshByShopIdAndWeek.GetConfig(shopId, week, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("shopId", shopId);
			buffer[1] = ("week", week);
			instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取商店当前周期刷新配置失败", (ReadOnlySpan<(string, object)>)buffer);
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolShopGoods>? GetShopGoodsListByGroupId(int groupId)
	{
		IReadOnlyList<SolarSchoolShopGoods> configList = ConfigSolarSchoolShopGoodsByGroupId.GetConfigList(groupId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取商店商品组配置失败", new ReadOnlySpan<(string, object)>(("groupId", (object)groupId)));
		}
		return configList;
	}

	public Nullable GetSpan(int id)
	{
		Nullable config = ConfigSolarSchoolSpanById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取区间设定配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolSpan>? GetSpanList(int activityId)
	{
		IReadOnlyList<SolarSchoolSpan> configList = ConfigSolarSchoolSpanByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取区间设定列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return null;
		}
		return configList;
	}

	public Nullable GetAttr(int id)
	{
		Nullable config = ConfigSolarSchoolAttrById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取属性配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolAttr>? GetAttrList(int activityId)
	{
		IReadOnlyList<SolarSchoolAttr> configList = ConfigSolarSchoolAttrByActivityId.GetConfigList(activityId, true);
		if (configList == null || configList.Count == 0)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取属性配置列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return null;
		}
		return configList;
	}

	public Nullable TryGetAttrByType(int activityId, int attrType)
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolAttr> configList = ConfigSolarSchoolAttrByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return null;
		}
		foreach (SolarSchoolAttr item in configList)
		{
			SolarSchoolAttr current = item;
			if (current.AttrType == attrType)
			{
				return current;
			}
		}
		return null;
	}

	public bool HasAvgParam(int activityId, string key)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		if (string.IsNullOrEmpty(key))
		{
			return false;
		}
		IReadOnlyList<SolarSchoolAvgParam> configList = ConfigSolarSchoolAvgParamByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return false;
		}
		foreach (SolarSchoolAvgParam item in configList)
		{
			SolarSchoolAvgParam current = item;
			if (current.Key == key)
			{
				return true;
			}
		}
		return false;
	}

	public int GetSaveSlotCount(int activityId)
	{
		//IL_0044: Unknown result type (might be due to invalid IL or missing references)
		//IL_0049: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolActivityById.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取 SolarSchoolActivity 配置失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return 0;
		}
		SolarSchoolActivity value = config.Value;
		return value.SaveSlot;
	}

	public IReadOnlyList<SolarSchoolAvgParam> GetAvgParamListByActivityId(int activityId)
	{
		IReadOnlyList<SolarSchoolAvgParam> configList = ConfigSolarSchoolAvgParamByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取 SolarSchoolAvgParam 列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolAvgParam>();
		}
		return configList;
	}

	public Nullable GetParam(int id)
	{
		Nullable config = ConfigSolarSchoolParamById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取活动参数配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetInstance(int activityId, int instanceId)
	{
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolInstance> configList = ConfigSolarSchoolInstanceByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取副本列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return null;
		}
		foreach (SolarSchoolInstance item in configList)
		{
			SolarSchoolInstance current = item;
			if (current.Id == instanceId)
			{
				return current;
			}
		}
		Log instance = Log.Instance;
		_003C_003Ey__InlineArray2<(string, object)> buffer = default;
		buffer[0] = ("activityId", activityId);
		buffer[1] = ("instanceId", instanceId);
		instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 副本主表缺该 InstanceId", (ReadOnlySpan<(string, object)>)buffer);
		return null;
	}

	public List<SolarSchoolOptions> GetOptionList(int activityId, int instanceId, int ownerType)
	{
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		List<SolarSchoolOptions> list = new List<SolarSchoolOptions>();
		IReadOnlyList<SolarSchoolOptions> configList = ConfigSolarSchoolOptionsByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取选项列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return list;
		}
		foreach (SolarSchoolOptions item in configList)
		{
			SolarSchoolOptions current = item;
			if (current.InstanceId == instanceId && current.OwnerType == ownerType)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public bool HasOptionRows(int activityId, int instanceId, int ownerType, int ownerId)
	{
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolOptions> configList = ConfigSolarSchoolOptionsByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return false;
		}
		foreach (SolarSchoolOptions item in configList)
		{
			SolarSchoolOptions current = item;
			if (current.InstanceId == instanceId && current.OwnerType == ownerType && current.OwnerId == ownerId)
			{
				return true;
			}
		}
		return false;
	}

	public int GetParamInt(int activityId, string key, int fallback = 0)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolParamByActivityIdAndKey.GetConfig(activityId, key, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("key", key);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 活动参数缺 Key", (ReadOnlySpan<(string, object)>)buffer);
			return fallback;
		}
		SolarSchoolParam value = config.Value;
		return value.IntValue;
	}

	public int GetParamNumber(int activityId, string key, int fallback = 0)
	{
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolParamByActivityIdAndKey.GetConfig(activityId, key, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("key", key);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 活动参数缺 Key", (ReadOnlySpan<(string, object)>)buffer);
			return fallback;
		}
		SolarSchoolParam value = config.Value;
		return value.IntValue;
	}

	public string? TryGetParamString(int activityId, string key)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolParamByActivityIdAndKey.GetConfig(activityId, key, true);
		if (!config.HasValue)
		{
			return null;
		}
		SolarSchoolParam value = config.Value;
		return value.StringValue;
	}

	public int? TryGetParamInt(int activityId, string key)
	{
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0023: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolParamByActivityIdAndKey.GetConfig(activityId, key, true);
		if (!config.HasValue)
		{
			return null;
		}
		SolarSchoolParam value = config.Value;
		return value.IntValue;
	}

	public IReadOnlyList<int> GetParamIntArray(int activityId, string key)
	{
		//IL_0075: Unknown result type (might be due to invalid IL or missing references)
		//IL_007a: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSolarSchoolParamByActivityIdAndKey.GetConfig(activityId, key, true);
		if (!config.HasValue)
		{
			Log instance = Log.Instance;
			_003C_003Ey__InlineArray2<(string, object)> buffer = default;
			buffer[0] = ("activityId", activityId);
			buffer[1] = ("key", key);
			instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 活动参数缺 Key", (ReadOnlySpan<(string, object)>)buffer);
			return Array.Empty<int>();
		}
		SolarSchoolParam value = config.Value;
		return value.IntArrayValue();
	}

	private Nullable GetInfluence(int influenceId)
	{
		return ConfigSolarSchoolInfluenceById.GetConfig(influenceId, true) ?? ((Nullable)null);
	}

	public Nullable GetInfluence(ESolarSchoolInfluence influence)
	{
		if (influence == ESolarSchoolInfluence.None || !Enum.IsDefined(typeof(ESolarSchoolInfluence), influence))
		{
			return null;
		}
		return GetInfluence((int)influence);
	}

	public Nullable GetInfluenceLevelConfig(ESolarSchoolInfluence influence, int level)
	{
		if (influence == ESolarSchoolInfluence.None || !Enum.IsDefined(typeof(ESolarSchoolInfluence), influence) || level <= 0)
		{
			return null;
		}
		return ConfigSolarSchoolInfluenceLevelByInfluenceTypeAndLevel.GetConfig((int)influence, level, true);
	}

	public IReadOnlyList<SolarSchoolFunction> GetFunctionList(int activityId)
	{
		IReadOnlyList<SolarSchoolFunction> configList = ConfigSolarSchoolFunctionByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取功能解锁列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolFunction>();
		}
		return configList;
	}

	public Nullable GetTimeSlot(int id)
	{
		Nullable config = ConfigSolarSchoolTimeSlotById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取时段配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return null;
		}
		return config;
	}

	public Nullable GetTimeSlot(ESolarSchoolTimeSlot slot)
	{
		if (slot != ESolarSchoolTimeSlot.None)
		{
			return GetTimeSlot((int)slot);
		}
		return null;
	}

	public Nullable GetDatePeriod(int activityId, int dayIndex)
	{
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolDatePeriod> configList = ConfigSolarSchoolDatePeriodByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			return null;
		}
		Nullable result = null;
		SolarSchoolDatePeriod value;
		foreach (SolarSchoolDatePeriod item in configList)
		{
			SolarSchoolDatePeriod current = item;
			if (dayIndex >= current.StartDayIndex && dayIndex <= current.EndDayIndex)
			{
				return current;
			}
			if (result.HasValue)
			{
				int endDayIndex = current.EndDayIndex;
				value = result.Value;
				if (endDayIndex <= value.EndDayIndex)
				{
					continue;
				}
			}
			result = current;
		}
		if (result.HasValue)
		{
			value = result.Value;
			if (dayIndex > value.EndDayIndex)
			{
				return result;
			}
		}
		return null;
	}

	public IReadOnlyList<SolarSchoolTimeSlot> GetTimeSlotListOrdered(int activityId)
	{
		IReadOnlyList<SolarSchoolTimeSlot> configList = ConfigSolarSchoolTimeSlotByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取时段列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolTimeSlot>();
		}
		List<SolarSchoolTimeSlot> list = new List<SolarSchoolTimeSlot>(configList);
		list.Sort((SolarSchoolTimeSlot left, SolarSchoolTimeSlot right) => left.Order.CompareTo(right.Order));
		return list;
	}

	public IReadOnlyList<SolarSchoolBehaviorCategory> GetBehaviorCategoryListOrdered(int activityId)
	{
		IReadOnlyList<SolarSchoolBehaviorCategory> configList = ConfigSolarSchoolBehaviorCategoryByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取行为分类列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolBehaviorCategory>();
		}
		List<SolarSchoolBehaviorCategory> list = new List<SolarSchoolBehaviorCategory>(configList);
		list.Sort((SolarSchoolBehaviorCategory left, SolarSchoolBehaviorCategory right) => left.Sort.CompareTo(right.Sort));
		return list;
	}

	public Nullable GetEventCheck(int id)
	{
		return ConfigSolarSchoolEventCheckById.GetConfig(id, true);
	}

	public Nullable GetEventProbability(int id)
	{
		return ConfigSolarSchoolEventProbabilityById.GetConfig(id, true);
	}

	public bool TryMapEventProbability(int realPercent, out int mappedPercent)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001e: Unknown result type (might be due to invalid IL or missing references)
		mappedPercent = realPercent;
		IReadOnlyList<SolarSchoolEventProbability> configList = ConfigSolarSchoolEventProbabilityAll.GetConfigList(true);
		if (configList == null)
		{
			return false;
		}
		foreach (SolarSchoolEventProbability item in configList)
		{
			SolarSchoolEventProbability current = item;
			if (realPercent >= current.ProbabilityRangeMin && realPercent < current.ProbabilityRangeMax)
			{
				mappedPercent = current.ProbabilityMapping;
				return true;
			}
		}
		return false;
	}

	public Nullable GetEventCheckOpt(int id)
	{
		return ConfigSolarSchoolEventCheckOptById.GetConfig(id, true);
	}

	public IReadOnlyList<SolarSchoolEventCheckOpt>? GetEventCheckOptListByGroupId(int groupId)
	{
		return ConfigSolarSchoolEventCheckOptByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetAffairs(int id)
	{
		return ConfigSolarSchoolAffairsById.GetConfig(id, true);
	}

	public Nullable GetAffairsOption(int id)
	{
		return ConfigSolarSchoolAffairsOptionById.GetConfig(id, true);
	}

	public IReadOnlyList<SolarSchoolAffairsOption>? GetAffairsOptionList(int groupId)
	{
		return ConfigSolarSchoolAffairsOptionByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetForum(int id)
	{
		return ConfigSolarSchoolForumById.GetConfig(id, true);
	}

	public Nullable GetForumPost(int id)
	{
		return ConfigSolarSchoolForumPostById.GetConfig(id, true);
	}

	public Nullable GetLetter(int id)
	{
		return ConfigSolarSchoolLetterById.GetConfig(id, true);
	}

	public Nullable GetLetterPage(int id)
	{
		return ConfigSolarSchoolLetterPageById.GetConfig(id, true);
	}

	public Nullable GetExam(int id)
	{
		return ConfigSolarSchoolExamById.GetConfig(id, true);
	}

	public Nullable GetExamByInstanceId(int instanceId)
	{
		return ConfigSolarSchoolExamByInstanceId.GetConfig(instanceId, true);
	}

	public IReadOnlyList<SolarSchoolExamScoreRank>? GetExamScoreRankListByGroupId(int groupId)
	{
		return ConfigSolarSchoolExamScoreRankByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetExamEvent(int id)
	{
		return ConfigSolarSchoolExamEventById.GetConfig(id, true);
	}

	public Nullable GetExamChoice(int id)
	{
		return ConfigSolarSchoolExamChoiceById.GetConfig(id, true);
	}

	public IReadOnlyList<SolarSchoolExamChoice>? GetExamChoiceListByGroupId(int groupId)
	{
		return ConfigSolarSchoolExamChoiceByGroupId.GetConfigList(groupId, true);
	}

	public Nullable GetSolarSchoolPopup(int id)
	{
		return ConfigSolarSchoolPopupById.GetConfig(id, true);
	}

	public IReadOnlyList<SolarSchoolEnding> GetEndingList(int activityId)
	{
		IReadOnlyList<SolarSchoolEnding> configList = ConfigSolarSchoolEndingByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取结局列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolEnding>();
		}
		return configList;
	}

	public IReadOnlyList<SolarSchoolEndingFlow> GetEndingFlowList(int activityId)
	{
		IReadOnlyList<SolarSchoolEndingFlow> configList = ConfigSolarSchoolEndingFlowByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)100, "[SolarSchool] 获取结局流程列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolEndingFlow>();
		}
		return configList;
	}

	public Nullable GetEndingSummary(int activityId)
	{
		Nullable config = ConfigSolarSchoolEndingSummaryByActivityId.GetConfig(activityId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 获取结局总结配置失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolSummaryItem> GetEndingSummaryItemList(int activityId)
	{
		IReadOnlyList<SolarSchoolSummaryItem> configList = ConfigSolarSchoolSummaryItemByActivityId.GetConfigList(activityId, true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)59, "[SolarSchool] 获取结局总结条目列表失败", new ReadOnlySpan<(string, object)>(("activityId", (object)activityId)));
			return Array.Empty<SolarSchoolSummaryItem>();
		}
		List<SolarSchoolSummaryItem> list = new List<SolarSchoolSummaryItem>(configList);
		list.Sort((SolarSchoolSummaryItem left, SolarSchoolSummaryItem right) =>
		{
			int num = left.Sort.CompareTo(right.Sort);
			return (num == 0) ? left.Id.CompareTo(right.Id) : num;
		});
		return list;
	}

	public Nullable GetScratchTicket(int gameplayId)
	{
		Nullable config = ConfigSolarSchoolScratchTicketCoByRoundId.GetConfig(gameplayId, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 读刮卡主配置失败", new ReadOnlySpan<(string, object)>(("gameplayId", (object)gameplayId)));
		}
		return config;
	}

	public IReadOnlyList<SolarSchoolScratchTicketRe>? GetScratchTicketRewardList(int roundId)
	{
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		IReadOnlyList<SolarSchoolScratchTicketRe> configList = ConfigSolarSchoolScratchTicketReAll.GetConfigList(true);
		if (configList == null)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)113, "[SolarSchool][ScratchTicket] 读刮卡奖励列表失败", new ReadOnlySpan<(string, object)>(("roundId", (object)roundId)));
			return null;
		}
		List<SolarSchoolScratchTicketRe> list = new List<SolarSchoolScratchTicketRe>();
		foreach (SolarSchoolScratchTicketRe item in configList)
		{
			SolarSchoolScratchTicketRe current = item;
			if (current.RoundId == roundId)
			{
				list.Add(current);
			}
		}
		return list;
	}

	public string? GetRewardIconPath(SolarSchoolReward reward)
	{
		//IL_0053: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		switch ((ESolarSchoolRewardType)reward.RewardType)
		{
		case ESolarSchoolRewardType.Item:
		{
			Nullable item = GetItem(reward.TargetId);
			if (!item.HasValue)
			{
				return null;
			}
			SolarSchoolItem valueOrDefault2 = item.GetValueOrDefault();
			return valueOrDefault2.Icon;
		}
		case ESolarSchoolRewardType.PlayerAttr:
		{
			Nullable attr = GetAttr(reward.TargetId);
			if (!attr.HasValue)
			{
				return null;
			}
			SolarSchoolAttr valueOrDefault = attr.GetValueOrDefault();
			return valueOrDefault.YellowIconSmall;
		}
		default:
			return null;
		}
	}

	public Nullable GetPrizeActivityById(int id)
	{
		Nullable config = ConfigPrizeActivityById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取一番赏活动配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public Nullable GetPrizeAwardsGroupById(int id)
	{
		Nullable config = ConfigPrizeAwardsGroupById.GetConfig(id, true);
		if (!config.HasValue)
		{
			Log.Instance.Error((ELogModule)355, (ELogAuthor)79, "[SolarSchool] 获取一番赏奖励组配置失败", new ReadOnlySpan<(string, object)>(("id", (object)id)));
		}
		return config;
	}

	public static SolarSchoolConfig GetOrCreateInstance()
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
		_Instance = new SolarSchoolConfig();
		return true;
	}

	public static void CreateStaticDefaultValue()
	{
	}

	public static void ResetStaticDefaultValue()
	{
		_Instance = null;
	}

	static SolarSchoolConfig()
	{
		StaticVariableRegister.RegisterAndExecute((Action)CreateStaticDefaultValue, (Action)ResetStaticDefaultValue);
	}
}

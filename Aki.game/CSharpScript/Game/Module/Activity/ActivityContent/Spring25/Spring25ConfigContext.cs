using System;
using System.Collections.Generic;
using Aki.Config;

namespace CSharpScript.Game.Module.Activity.ActivityContent.Spring25;

public class Spring25ConfigContext
{
	private readonly Spring25Model AttachedModel;

	private Dictionary<int, SpringSign>? SignCfgCacheInternal;

	private Dictionary<int, SpringReward>? TaskCfgCacheInternal;

	private Dictionary<int, SpringSign> SignCfgCache
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (SignCfgCacheInternal == null)
			{
				SignCfgCacheInternal = new Dictionary<int, SpringSign>();
				IReadOnlyList<SpringSign> configList = ConfigSpringSignAll.GetConfigList(true);
				if (configList != null)
				{
					int currentActivityId = AttachedModel.CurrentActivityId;
					foreach (SpringSign item in configList)
					{
						SpringSign current = item;
						if (currentActivityId == current.ActivityId)
						{
							SignCfgCacheInternal[current.Id] = current;
						}
					}
				}
			}
			return SignCfgCacheInternal;
		}
	}

	private Dictionary<int, SpringReward> TaskCfgCache
	{
		get
		{
			//IL_0033: Unknown result type (might be due to invalid IL or missing references)
			//IL_0038: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			if (TaskCfgCacheInternal == null)
			{
				TaskCfgCacheInternal = new Dictionary<int, SpringReward>();
				IReadOnlyList<SpringReward> configList = ConfigSpringRewardAll.GetConfigList(true);
				if (configList != null)
				{
					int currentActivityId = AttachedModel.CurrentActivityId;
					foreach (SpringReward item in configList)
					{
						SpringReward current = item;
						if (currentActivityId == current.ActivityId)
						{
							TaskCfgCacheInternal[current.Id] = current;
						}
					}
				}
			}
			return TaskCfgCacheInternal;
		}
	}

	public Dictionary<int, SpringReward> TaskCfgMap => TaskCfgCache;

	public Dictionary<int, SpringSign> SignCfgMap => SignCfgCache;

	public int TaskCount => TaskCfgMap.Count;

	public int SignCount => SignCfgCache.Count;

	public Spring25ConfigContext(Spring25Model model)
	{
		AttachedModel = model;
	}

	public void Dispose()
	{
		TaskCfgCacheInternal?.Clear();
		TaskCfgCacheInternal = null;
		SignCfgCacheInternal?.Clear();
		SignCfgCacheInternal = null;
	}

	private Nullable GetResourceCfgBySignId(int id)
	{
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		int num = (SignCfgCache.TryGetValue(id, out var value) ? value.ResourceTypeId : 0);
		IReadOnlyList<SpringResource> configList = ConfigSpringResourceByRoleType.GetConfigList(num, true);
		if (configList == null)
		{
			return null;
		}
		if (configList.Count <= 0)
		{
			return null;
		}
		return configList[0];
	}

	public Nullable StartChatCfgByGender(EPlayerGender gender)
	{
		if (gender == EPlayerGender.Male)
		{
			return ConfigSpringChatById.GetConfig(99, true);
		}
		return ConfigSpringChatById.GetConfig(100, true);
	}

	public Nullable GetChatConfigBySignId(int id, EPlayerGender gender)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0022: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource value = resourceCfgBySignId.Value;
		int[] array = value.DialogDataList();
		if (array.Length < 2)
		{
			return null;
		}
		int num = 0;
		num = ((gender != EPlayerGender.Male) ? array[1] : array[0]);
		return ConfigSpringChatById.GetConfig(num, true);
	}

	public string? GetLetterContentTextIdBySignId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource valueOrDefault = resourceCfgBySignId.GetValueOrDefault();
		return valueOrDefault.LetterContent;
	}

	public string? GetLetterTitleTextIdBySignId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource valueOrDefault = resourceCfgBySignId.GetValueOrDefault();
		return valueOrDefault.LetterTitle;
	}

	public string? GetLetterTabTextIdBySignId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource valueOrDefault = resourceCfgBySignId.GetValueOrDefault();
		return valueOrDefault.LetterTab;
	}

	public string? GetLetterIconBySignId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource valueOrDefault = resourceCfgBySignId.GetValueOrDefault();
		return valueOrDefault.MailIcon;
	}

	public string? GetRoleNameTextIdBySignId(int id)
	{
		//IL_0015: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Nullable resourceCfgBySignId = GetResourceCfgBySignId(id);
		if (!resourceCfgBySignId.HasValue)
		{
			return null;
		}
		SpringResource valueOrDefault = resourceCfgBySignId.GetValueOrDefault();
		return valueOrDefault.RoleName;
	}

	public ESpring25RoleType? GetResourceTypeBySignId(int id)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_001b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		Nullable config = ConfigSpringSignById.GetConfig(id, true);
		if (config.HasValue)
		{
			SpringSign val = config.GetValueOrDefault();
			_ = val.ResourceTypeId;
			if (true)
			{
				val = ConfigSpringSignById.GetConfig(id, true).Value;
				return (ESpring25RoleType)val.ResourceTypeId;
			}
		}
		return null;
	}

	public string? GetTaskNameTextIdByTaskId(int id)
	{
		TaskCfgCache.TryGetValue(id, out var value);
		return value.TaskTitle;
	}

	public int GetTaskThresholdByTaskId(int id)
	{
		TaskCfgCache.TryGetValue(id, out var value);
		return value.TaskThreshold;
	}
}

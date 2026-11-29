using System;
using Aki.Config;
using Aki.Protocol;

namespace CSharpScript.Game.Module.Activity.ActivityContent.DangoBrawl;

public class DangoBrawlTaskData
{
	public int ConfigId;

	private EActivityTaskState StatusInternal = EActivityTaskState.Active;

	public int Current;

	public int Target = 1;

	public int Id
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlReward valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public int ActivityId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlReward valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.ActivityId;
		}
	}

	public int TabId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlReward valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.TabId;
		}
	}

	public int ConditionGroup
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlReward valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.ConditionGroup;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0014: Unknown result type (might be due to invalid IL or missing references)
			//IL_0019: Unknown result type (might be due to invalid IL or missing references)
			Nullable config = GetConfig();
			if (!config.HasValue)
			{
				return 0;
			}
			DangoBrawlReward valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.DropId;
		}
	}

	public EActivityTaskState Status => StatusInternal;

	public DangoBrawlTaskData(int configId)
	{
		ConfigId = configId;
	}

	private Nullable GetConfig()
	{
		return DangoBrawlConfig.Instance.GetRewardConfigById(ConfigId);
	}

	public void UpdateData(ConditionTask data)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		if (TaskStateResolver.ConditionState.TryGetValue(data.Status, out var value))
		{
			StatusInternal = value;
		}
		Current = data.Current;
		Target = data.Target;
	}

	public void UpdateState(EActivityTaskState state)
	{
		StatusInternal = state;
	}
}

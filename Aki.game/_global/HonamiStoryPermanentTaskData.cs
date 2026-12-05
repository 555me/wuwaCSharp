using System;
using Aki.Config;
using Aki.Protocol;

public class HonamiStoryPermanentTaskData
{
	public int ConfigId;

	private EActivityTaskState StatusInternal = EActivityTaskState.Active;

	public int Current;

	public int Target = 1;

	public int Id
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryResidentTask value = GetConfig().Value;
			return value.Id;
		}
	}

	public int DropId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryResidentTask value = GetConfig().Value;
			return value.DropId;
		}
	}

	public int JumpId
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryResidentTask value = GetConfig().Value;
			return value.JumpId;
		}
	}

	public EActivityTaskState Status => StatusInternal;

	public string TaskName
	{
		get
		{
			//IL_0009: Unknown result type (might be due to invalid IL or missing references)
			//IL_000e: Unknown result type (might be due to invalid IL or missing references)
			HonamiStoryResidentTask value = GetConfig().Value;
			return value.RewardName;
		}
	}

	public HonamiStoryPermanentTaskData(int configId)
	{
		ConfigId = configId;
	}

	private Nullable GetConfig()
	{
		return HonamiStoryConfig.Instance.GetHonamiStoryPermanentTaskConfig(ConfigId);
	}

	public void UpdateData(ConditionTask data)
	{
		//IL_0007: Unknown result type (might be due to invalid IL or missing references)
		StatusInternal = TaskStateResolver.TaskState[(ActivityTaskState)data.Status];
		Current = data.Current;
		Target = data.Target;
	}

	public void UpdateState(EActivityTaskState state)
	{
		StatusInternal = state;
	}
}

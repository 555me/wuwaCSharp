using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

public class FloroRanchMilestoneData
{
	private readonly FloroRanchReward Config;

	private bool IsReceiveInternal;

	private bool IsFinishedInterval;

	public List<TItem> RewardList = new List<TItem>();

	public bool IsReceive
	{
		get
		{
			return IsReceiveInternal;
		}
		set
		{
			IsReceiveInternal = value;
		}
	}

	public bool IsFinished
	{
		get
		{
			return IsFinishedInterval;
		}
		set
		{
			IsFinishedInterval = value;
		}
	}

	public bool IsReceivable
	{
		get
		{
			if (IsFinishedInterval)
			{
				return !IsReceiveInternal;
			}
			return false;
		}
	}

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchReward config = Config;
			return config.Id;
		}
	}

	public int Goal
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchReward config = Config;
			return config.NeedNum;
		}
	}

	public FloroRanchMilestoneData(FloroRanchReward config)
	{
		//IL_0012: Unknown result type (might be due to invalid IL or missing references)
		//IL_0013: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(config.DropId);
	}
}

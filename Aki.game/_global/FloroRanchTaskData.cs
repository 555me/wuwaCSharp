using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

public class FloroRanchTaskData
{
	public delegate void TReceive(int taskId);

	private readonly FloroRanchTask Config;

	public EActivityTaskState Status = EActivityTaskState.Active;

	private bool IsUnLockInternal = true;

	public int Current;

	public int Target;

	public List<TItem> RewardList = new List<TItem>();

	public TReceive? ReceiveDelegate;

	public bool IsUnLock => IsUnLockInternal;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTask config = Config;
			return config.Id;
		}
	}

	public bool IsLimitTime
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTask config = Config;
			return config.LimitTime;
		}
	}

	public EFloroRanchTaskTabType TabType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTask config = Config;
			return (EFloroRanchTaskTabType)config.PageType;
		}
	}

	public string TaskName
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTask config = Config;
			return config.RewardName;
		}
	}

	public int JumpId
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			FloroRanchTask config = Config;
			return config.JumpId;
		}
	}

	public FloroRanchTaskData(FloroRanchTask config)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(config.DropId);
	}

	public void UpdateUnLockState(bool isUnLock)
	{
		IsUnLockInternal = isUnLock;
	}
}

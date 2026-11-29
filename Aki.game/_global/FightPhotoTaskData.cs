using System.Collections.Generic;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

public class FightPhotoTaskData
{
	private readonly PhotoFightReward Config;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public List<TItem> RewardList = new List<TItem>();

	public bool IsFinished => Status == EActivityTaskState.FinishedAndClaimed;

	public bool IsUnclaimed => Status == EActivityTaskState.FinishedAndUnclaimed;

	public bool IsDoing => Status == EActivityTaskState.Active;

	public int Id
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PhotoFightReward config = Config;
			return config.Id;
		}
	}

	public int TabType
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PhotoFightReward config = Config;
			return config.TabId;
		}
	}

	public string TaskName
	{
		get
		{
			//IL_0001: Unknown result type (might be due to invalid IL or missing references)
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			PhotoFightReward config = Config;
			return config.Title;
		}
	}

	public FightPhotoTaskData(PhotoFightReward config)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		Config = config;
		RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(config.RewardId);
	}
}

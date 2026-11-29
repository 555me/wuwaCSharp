using System;
using System.Collections.Generic;
using Aki.Config;
using Aki.Protocol;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.FeiXue;

public class FeiXuePreheatTaskData
{
	public Nullable Config;

	public FeiXuePreheatInfo? Data;

	public EFeiXuePreheatTaskState Status;

	public List<TItem> RewardList = new List<TItem>();

	public int Current;

	public int Target = 1;

	public bool IsLock => Status == EFeiXuePreheatTaskState.Lock;

	public bool IsDoing => Status == EFeiXuePreheatTaskState.UnLock;

	public bool IsUnclaimed => Status == EFeiXuePreheatTaskState.Claimable;

	public bool IsFinished => Status == EFeiXuePreheatTaskState.Finished;

	public int Id => Data.Id;

	public string QuestName
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			FeiXuePreheat value = Config.Value;
			return value.QuestName;
		}
	}

	public long UnlockTime => MathUtils.Instance.LongToBigInt(Data.QuestUnlockTime);

	public string QuestDesc
	{
		get
		{
			//IL_0006: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Unknown result type (might be due to invalid IL or missing references)
			FeiXuePreheat value = Config.Value;
			return value.QuestDesc;
		}
	}

	public FeiXuePreheatTaskData(FeiXuePreheatInfo taskData)
	{
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		Data = taskData;
		Status = (EFeiXuePreheatTaskState)taskData.State;
		Current = ((taskData.State >= 2) ? 1 : 0);
		Config = ConfigFeiXuePreheatById.GetConfig(taskData.Id, true);
		RewardConfig instance = RewardConfig.Instance;
		FeiXuePreheat value = Config.Value;
		RewardList = new List<TItem>(instance.GetDropPackagePreviewItemList(value.DropId));
	}

	public void UpdateTaskData(FeiXuePreheatInfo taskData)
	{
		Data = taskData;
		Status = (EFeiXuePreheatTaskState)taskData.State;
		Current = ((taskData.State >= 2) ? 1 : 0);
	}
}

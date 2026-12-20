using System;
using Aki.Config;
using CSharpScript.Game.Module.Reward;

namespace CSharpScript.Game.Module.Activity.ActivityContent.MotorParkour;

public class MotorParkourTaskData
{
	private MotorParkourReward Config;

	public TItem[] RewardList = Array.Empty<TItem>();

	private int LevelInternal;

	public EActivityTaskState Status = EActivityTaskState.Active;

	public bool IsRunning => Status == EActivityTaskState.Active;

	public bool IsFinished => Status == EActivityTaskState.FinishedAndUnclaimed;

	public bool IsReceived => Status == EActivityTaskState.FinishedAndClaimed;

	public int LevelId
	{
		get
		{
			return LevelInternal;
		}
		set
		{
			LevelInternal = value;
		}
	}

	public int RecordId => Config.RecordId;

	public string Desc => Config.Desc;

	public MotorParkourTaskData(int id)
	{
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		Nullable motorParkourTaskById = MotorParkourConfig.Instance.GetMotorParkourTaskById(id);
		if (!motorParkourTaskById.HasValue)
		{
			Log.Instance.Error((ELogModule)316, (ELogAuthor)72, "摩托跑酷任务不存在", new ReadOnlySpan<(string, object)>(("id", (object)id)));
			return;
		}
		Config = motorParkourTaskById.Value;
		RewardList = RewardConfig.Instance.GetDropPackagePreviewItemList(Config.DropId).ToArray();
	}
}

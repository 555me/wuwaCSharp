using Aki.Protocol;

namespace Aki.Game.Module.Activity.ActivityContent.MechaSync;

public class MechaSyncResultViewData
{
	public int LevelId;

	public int Score;

	public long CostTime;

	public bool IsNewBestScore;

	public EMechaSyncSettleReason SettleReason;

	public int NextLevelId => MechaSyncUtil.GetNextLevelId(LevelId);

	public string NextLevelNameKey => MechaSyncUtil.GetLevelNameKey(NextLevelId);

	public static MechaSyncResultViewData Build(MechaSyncSettleNotify? notify, EMechaSyncSettleReason settleReason = EMechaSyncSettleReason.Normal)
	{
		return new MechaSyncResultViewData
		{
			LevelId = ((notify != null) ? notify.LevelId : 0),
			Score = ((notify != null) ? notify.Score : 0),
			CostTime = ((notify != null) ? notify.CostTime : 0),
			IsNewBestScore = (notify != null && notify.IsNewBestScore),
			SettleReason = settleReason
		};
	}
}

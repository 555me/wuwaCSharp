using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IDollGrabInfiniteScoreReward
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteScoreReward Instance;

	public virtual int TargetScore => Instance.TargetScore;

	public virtual int RewardId => Instance.RewardId;

	public static IDollGrabInfiniteScoreReward Create(Aki.UniverseEditor.Interface.Fbs.Component.IDollGrabInfiniteScoreReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDollGrabInfiniteScoreReward
		{
			Instance = instance.Value
		};
	}
}

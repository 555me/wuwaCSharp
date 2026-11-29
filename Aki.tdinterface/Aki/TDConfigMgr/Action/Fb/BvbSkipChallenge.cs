using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class BvbSkipChallenge : ActionParams
{
	private IBvbSkipChallenge Instance;

	public virtual int ChallengeId => Instance.ChallengeId;

	public static BvbSkipChallenge Create(IBvbSkipChallenge? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new BvbSkipChallenge
		{
			Instance = instance.Value
		};
	}
}

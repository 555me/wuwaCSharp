using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RogueReceiveReward : ActionParams
{
	private IRogueReceiveReward Instance;

	public virtual ERogueRewardReceiveType? RogueRewardReceiveType
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ERogueRewardReceiveType)Instance.RogueRewardReceiveType;
		}
	}

	public static RogueReceiveReward Create(IRogueReceiveReward? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RogueReceiveReward
		{
			Instance = instance.Value
		};
	}
}

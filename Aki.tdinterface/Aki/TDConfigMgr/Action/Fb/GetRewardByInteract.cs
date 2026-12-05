using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class GetRewardByInteract : ActionParams
{
	private IGetRewardByInteract Instance;

	public static GetRewardByInteract Create(IGetRewardByInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new GetRewardByInteract
		{
			Instance = instance.Value
		};
	}
}

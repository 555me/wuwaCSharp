using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FinishTalk : ActionParams
{
	private IFinishTalk Instance;

	public static FinishTalk Create(IFinishTalk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FinishTalk
		{
			Instance = instance.Value
		};
	}
}

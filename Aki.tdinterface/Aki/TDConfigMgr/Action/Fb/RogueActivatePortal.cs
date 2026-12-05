using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RogueActivatePortal : ActionParams
{
	private IRogueActivatePortal Instance;

	public static RogueActivatePortal Create(IRogueActivatePortal? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RogueActivatePortal
		{
			Instance = instance.Value
		};
	}
}

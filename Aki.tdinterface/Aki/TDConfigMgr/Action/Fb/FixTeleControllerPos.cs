using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class FixTeleControllerPos : ActionParams
{
	private IFixTeleControllerPos Instance;

	public static FixTeleControllerPos Create(IFixTeleControllerPos? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new FixTeleControllerPos
		{
			Instance = instance.Value
		};
	}
}

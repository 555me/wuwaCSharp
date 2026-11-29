using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ActivateResetPoint : ActionParams
{
	private IActivateResetPoint Instance;

	public static ActivateResetPoint Create(IActivateResetPoint? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ActivateResetPoint
		{
			Instance = instance.Value
		};
	}
}

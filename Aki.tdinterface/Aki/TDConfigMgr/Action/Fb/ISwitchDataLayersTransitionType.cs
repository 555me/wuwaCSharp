using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwitchDataLayersTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwitchDataLayersTransitionType Instance;

	public virtual ESwitchDataLayersTransitionType Type => (ESwitchDataLayersTransitionType)Instance.Type;

	public static ISwitchDataLayersTransitionType Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwitchDataLayersTransitionType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwitchDataLayersTransitionType
		{
			Instance = instance.Value
		};
	}
}

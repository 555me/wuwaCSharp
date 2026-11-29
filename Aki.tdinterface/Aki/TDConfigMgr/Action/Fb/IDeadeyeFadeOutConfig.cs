using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IDeadeyeFadeOutConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeFadeOutConfig Instance;

	public virtual float TransitionTime => Instance.TransitionTime;

	public static IDeadeyeFadeOutConfig Create(Aki.UniverseEditor.Interface.Fbs.Action.IDeadeyeFadeOutConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IDeadeyeFadeOutConfig
		{
			Instance = instance.Value
		};
	}
}

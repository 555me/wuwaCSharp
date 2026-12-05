using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISubScreenTransition
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenTransition Instance;

	public virtual float TransitionDuration => Instance.TransitionDuration;

	public virtual string TransitionCurve => Instance.TransitionCurve;

	public static ISubScreenTransition Create(Aki.UniverseEditor.Interface.Fbs.Action.ISubScreenTransition? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISubScreenTransition
		{
			Instance = instance.Value
		};
	}
}

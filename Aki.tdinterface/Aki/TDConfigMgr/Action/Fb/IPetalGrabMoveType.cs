using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPetalGrabMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabMoveType Instance;

	public virtual EPetalGrabMoveType Type => (EPetalGrabMoveType)Instance.Type;

	public static IPetalGrabMoveType Create(Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabMoveType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalGrabMoveType
		{
			Instance = instance.Value
		};
	}
}

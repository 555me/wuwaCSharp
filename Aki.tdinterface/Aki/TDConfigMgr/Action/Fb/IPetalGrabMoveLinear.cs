using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPetalGrabMoveLinear : IPetalGrabMoveType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabMoveLinear Instance;

	public override EPetalGrabMoveType Type => (EPetalGrabMoveType)Instance.Type;

	public virtual int StartHalfWidth => Instance.StartHalfWidth;

	public virtual int EndHalfWidth => Instance.EndHalfWidth;

	public static IPetalGrabMoveLinear Create(Aki.UniverseEditor.Interface.Fbs.Action.IPetalGrabMoveLinear? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPetalGrabMoveLinear
		{
			Instance = instance.Value
		};
	}
}

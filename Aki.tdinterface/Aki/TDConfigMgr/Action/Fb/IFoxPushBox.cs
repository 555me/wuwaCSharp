using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFoxPushBox : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFoxPushBox Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public virtual int CollisionRadius => Instance.CollisionRadius;

	public virtual int SplineEntityId => Instance.SplineEntityId;

	public virtual string? SendEntityEventOnSplineFinish => Instance.SendEntityEventOnSplineFinish;

	public static IFoxPushBox Create(Aki.UniverseEditor.Interface.Fbs.Action.IFoxPushBox? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoxPushBox
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IHookLockInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IHookLockInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IHookLockInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IHookLockInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IHookLockInteract
		{
			Instance = instance.Value
		};
	}
}

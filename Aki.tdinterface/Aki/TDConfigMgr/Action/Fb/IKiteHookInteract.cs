using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IKiteHookInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IKiteHookInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int EntityId => Instance.EntityId;

	public static IKiteHookInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IKiteHookInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IKiteHookInteract
		{
			Instance = instance.Value
		};
	}
}

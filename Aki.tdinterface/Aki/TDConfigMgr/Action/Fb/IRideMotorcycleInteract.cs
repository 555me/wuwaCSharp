using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IRideMotorcycleInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IRideMotorcycleInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public virtual int MotorcycleEntityId => Instance.MotorcycleEntityId;

	public static IRideMotorcycleInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IRideMotorcycleInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IRideMotorcycleInteract
		{
			Instance = instance.Value
		};
	}
}

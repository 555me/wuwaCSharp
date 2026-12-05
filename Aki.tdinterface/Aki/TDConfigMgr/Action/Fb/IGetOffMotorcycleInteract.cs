using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGetOffMotorcycleInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGetOffMotorcycleInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGetOffMotorcycleInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.IGetOffMotorcycleInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGetOffMotorcycleInteract
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISoar2 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISoar2 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ISoar2 Create(Aki.UniverseEditor.Interface.Fbs.Action.ISoar2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISoar2
		{
			Instance = instance.Value
		};
	}
}

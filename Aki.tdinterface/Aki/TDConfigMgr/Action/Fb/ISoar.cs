using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISoar : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISoar Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ISoar Create(Aki.UniverseEditor.Interface.Fbs.Action.ISoar? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISoar
		{
			Instance = instance.Value
		};
	}
}

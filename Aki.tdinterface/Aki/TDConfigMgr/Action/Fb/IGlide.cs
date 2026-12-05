using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGlide : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGlide Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGlide Create(Aki.UniverseEditor.Interface.Fbs.Action.IGlide? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGlide
		{
			Instance = instance.Value
		};
	}
}

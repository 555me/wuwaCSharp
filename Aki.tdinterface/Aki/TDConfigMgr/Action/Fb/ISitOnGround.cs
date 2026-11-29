using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISitOnGround : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISitOnGround Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ISitOnGround Create(Aki.UniverseEditor.Interface.Fbs.Action.ISitOnGround? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISitOnGround
		{
			Instance = instance.Value
		};
	}
}

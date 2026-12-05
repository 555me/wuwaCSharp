using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFaithJump : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFaithJump Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IFaithJump Create(Aki.UniverseEditor.Interface.Fbs.Action.IFaithJump? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFaithJump
		{
			Instance = instance.Value
		};
	}
}

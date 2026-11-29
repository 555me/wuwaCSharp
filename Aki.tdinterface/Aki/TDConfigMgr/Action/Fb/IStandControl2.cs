using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStandControl2 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStandControl2 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IStandControl2 Create(Aki.UniverseEditor.Interface.Fbs.Action.IStandControl2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStandControl2
		{
			Instance = instance.Value
		};
	}
}

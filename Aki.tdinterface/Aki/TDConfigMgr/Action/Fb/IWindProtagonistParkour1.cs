using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWindProtagonistParkour1 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour1 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IWindProtagonistParkour1 Create(Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour1? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindProtagonistParkour1
		{
			Instance = instance.Value
		};
	}
}

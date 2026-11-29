using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWindProtagonistParkour2 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour2 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IWindProtagonistParkour2 Create(Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour2? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindProtagonistParkour2
		{
			Instance = instance.Value
		};
	}
}

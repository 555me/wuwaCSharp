using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWindProtagonistParkour3 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour3 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IWindProtagonistParkour3 Create(Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour3? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindProtagonistParkour3
		{
			Instance = instance.Value
		};
	}
}

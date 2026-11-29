using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWindProtagonistParkour5 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour5 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IWindProtagonistParkour5 Create(Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour5? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindProtagonistParkour5
		{
			Instance = instance.Value
		};
	}
}

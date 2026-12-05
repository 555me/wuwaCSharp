using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IWindProtagonistParkour4 : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour4 Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IWindProtagonistParkour4 Create(Aki.UniverseEditor.Interface.Fbs.Action.IWindProtagonistParkour4? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IWindProtagonistParkour4
		{
			Instance = instance.Value
		};
	}
}

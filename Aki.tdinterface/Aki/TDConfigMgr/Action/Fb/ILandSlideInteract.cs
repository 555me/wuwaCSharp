using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILandSlideInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILandSlideInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ILandSlideInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.ILandSlideInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILandSlideInteract
		{
			Instance = instance.Value
		};
	}
}

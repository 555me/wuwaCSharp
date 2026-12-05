using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ILandSlideEndInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ILandSlideEndInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ILandSlideEndInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.ILandSlideEndInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ILandSlideEndInteract
		{
			Instance = instance.Value
		};
	}
}

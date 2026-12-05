using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISunPalaceInteract : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISunPalaceInteract Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ISunPalaceInteract Create(Aki.UniverseEditor.Interface.Fbs.Action.ISunPalaceInteract? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISunPalaceInteract
		{
			Instance = instance.Value
		};
	}
}

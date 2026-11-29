using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGetUp : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGetUp Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IGetUp Create(Aki.UniverseEditor.Interface.Fbs.Action.IGetUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGetUp
		{
			Instance = instance.Value
		};
	}
}

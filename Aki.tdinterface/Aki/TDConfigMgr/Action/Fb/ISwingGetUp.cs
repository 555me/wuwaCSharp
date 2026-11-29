using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ISwingGetUp : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ISwingGetUp Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static ISwingGetUp Create(Aki.UniverseEditor.Interface.Fbs.Action.ISwingGetUp? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ISwingGetUp
		{
			Instance = instance.Value
		};
	}
}

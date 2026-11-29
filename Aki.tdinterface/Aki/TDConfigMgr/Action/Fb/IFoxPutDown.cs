using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IFoxPutDown : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IFoxPutDown Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IFoxPutDown Create(Aki.UniverseEditor.Interface.Fbs.Action.IFoxPutDown? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IFoxPutDown
		{
			Instance = instance.Value
		};
	}
}

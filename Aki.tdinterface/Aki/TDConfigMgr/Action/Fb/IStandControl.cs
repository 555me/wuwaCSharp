using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IStandControl : ILeisureInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IStandControl Instance;

	public override ELeisureInteract Type => (ELeisureInteract)Instance.Type;

	public static IStandControl Create(Aki.UniverseEditor.Interface.Fbs.Action.IStandControl? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IStandControl
		{
			Instance = instance.Value
		};
	}
}

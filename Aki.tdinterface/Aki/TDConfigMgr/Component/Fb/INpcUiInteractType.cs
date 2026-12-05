using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class INpcUiInteractType
{
	private Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractType Instance;

	public virtual ENpcUiInteractType Type => (ENpcUiInteractType)Instance.Type;

	public static INpcUiInteractType Create(Aki.UniverseEditor.Interface.Fbs.Component.INpcUiInteractType? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new INpcUiInteractType
		{
			Instance = instance.Value
		};
	}
}

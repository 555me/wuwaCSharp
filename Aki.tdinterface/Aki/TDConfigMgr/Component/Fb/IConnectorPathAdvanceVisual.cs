using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IConnectorPathAdvanceVisual
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceVisual Instance;

	public virtual EConnectorPathAdvanceVisualType Type => (EConnectorPathAdvanceVisualType)Instance.Type;

	public static IConnectorPathAdvanceVisual Create(Aki.UniverseEditor.Interface.Fbs.Component.IConnectorPathAdvanceVisual? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IConnectorPathAdvanceVisual
		{
			Instance = instance.Value
		};
	}
}

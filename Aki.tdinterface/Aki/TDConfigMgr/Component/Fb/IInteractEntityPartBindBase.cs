using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IInteractEntityPartBindBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartBindBase Instance;

	public virtual EInteractEntityPartBindType Type => (EInteractEntityPartBindType)Instance.Type;

	public static IInteractEntityPartBindBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IInteractEntityPartBindBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IInteractEntityPartBindBase
		{
			Instance = instance.Value
		};
	}
}

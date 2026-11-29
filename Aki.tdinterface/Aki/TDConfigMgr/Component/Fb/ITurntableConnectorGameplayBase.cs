using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class ITurntableConnectorGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorGameplayBase Instance;

	public virtual ETurntableConnectorGameplayType Type => (ETurntableConnectorGameplayType)Instance.Type;

	public static ITurntableConnectorGameplayBase Create(Aki.UniverseEditor.Interface.Fbs.Component.ITurntableConnectorGameplayBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITurntableConnectorGameplayBase
		{
			Instance = instance.Value
		};
	}
}

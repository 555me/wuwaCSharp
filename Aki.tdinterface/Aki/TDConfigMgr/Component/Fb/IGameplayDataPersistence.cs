using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGameplayDataPersistence
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGameplayDataPersistence Instance;

	public virtual EDataPersistenceGameplayType Type => (EDataPersistenceGameplayType)Instance.Type;

	public static IGameplayDataPersistence Create(Aki.UniverseEditor.Interface.Fbs.Component.IGameplayDataPersistence? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGameplayDataPersistence
		{
			Instance = instance.Value
		};
	}
}

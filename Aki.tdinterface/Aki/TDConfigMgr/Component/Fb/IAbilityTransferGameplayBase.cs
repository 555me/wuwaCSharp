using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAbilityTransferGameplayBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferGameplayBase Instance;

	public virtual EAbilityTransferGameplay Type => (EAbilityTransferGameplay)Instance.Type;

	public static IAbilityTransferGameplayBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferGameplayBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAbilityTransferGameplayBase
		{
			Instance = instance.Value
		};
	}
}

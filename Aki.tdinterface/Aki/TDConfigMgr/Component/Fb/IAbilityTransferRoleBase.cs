using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAbilityTransferRoleBase
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferRoleBase Instance;

	public virtual EAbilityTransferRole Type => (EAbilityTransferRole)Instance.Type;

	public static IAbilityTransferRoleBase Create(Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferRoleBase? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAbilityTransferRoleBase
		{
			Instance = instance.Value
		};
	}
}

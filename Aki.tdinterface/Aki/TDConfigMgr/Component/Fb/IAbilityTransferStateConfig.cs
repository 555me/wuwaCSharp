using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IAbilityTransferStateConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferStateConfig Instance;

	private Aki.TDConfigMgr.Component.IAbilityTransferRoleBase _RoleCache;

	private bool _RoleInited;

	public virtual string EntityState => Instance.EntityState;

	public virtual Aki.TDConfigMgr.Component.IAbilityTransferRoleBase Role
	{
		get
		{
			if (_RoleInited)
			{
				return _RoleCache;
			}
			_RoleInited = true;
			_RoleCache = ComponentReadHelper.ReadIAbilityTransferStateConfig_Role(Instance);
			return _RoleCache;
		}
	}

	public static IAbilityTransferStateConfig Create(Aki.UniverseEditor.Interface.Fbs.Component.IAbilityTransferStateConfig? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IAbilityTransferStateConfig
		{
			Instance = instance.Value
		};
	}
}

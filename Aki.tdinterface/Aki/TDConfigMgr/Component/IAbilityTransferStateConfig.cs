using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAbilityTransferStateConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IAbilityTransferStateConfig? FbInstance;

	protected IAbilityTransferStateConfig_SetValue? PocoInterface;

	public virtual string EntityState
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityState;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.EntityState;
		}
		set
		{
			GetOrCreatePoco().EntityState = value;
		}
	}

	public virtual IAbilityTransferRoleBase Role
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Role;
			}
			return PocoInterface?.Role;
		}
		set
		{
			GetOrCreatePoco().Role = value;
		}
	}

	private IAbilityTransferStateConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAbilityTransferStateConfig_SetValue());
	}

	public static IAbilityTransferStateConfig Create(Aki.TDConfigMgr.Component.Fb.IAbilityTransferStateConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAbilityTransferStateConfig
		{
			FbInstance = instance
		};
	}

	public static IAbilityTransferStateConfig CreateFromSetValue(IAbilityTransferStateConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAbilityTransferStateConfig
		{
			PocoInterface = value
		};
	}

	public IAbilityTransferStateConfig_SetValue ToSetValue()
	{
		return new IAbilityTransferStateConfig_SetValue
		{
			EntityState = EntityState,
			Role = Role
		};
	}
}

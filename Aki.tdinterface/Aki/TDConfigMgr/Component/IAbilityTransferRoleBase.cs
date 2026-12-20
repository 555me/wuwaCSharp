using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IAbilityTransferRoleBase
{
	protected Aki.TDConfigMgr.Component.Fb.IAbilityTransferRoleBase? FbInstance;

	protected IAbilityTransferRoleBase_SetValue? PocoInterface;

	public virtual EAbilityTransferRole Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAbilityTransferRole.Producer;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IAbilityTransferRoleBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("已绑定FbInstance，不允许set");
		}
		return PocoInterface ?? (PocoInterface = new IAbilityTransferRoleBase_SetValue());
	}

	public static IAbilityTransferRoleBase Create(Aki.TDConfigMgr.Component.Fb.IAbilityTransferRoleBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IAbilityTransferRoleBase
		{
			FbInstance = instance
		};
	}

	public static IAbilityTransferRoleBase CreateFromSetValue(IAbilityTransferRoleBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IAbilityTransferRoleBase
		{
			PocoInterface = value
		};
	}

	public IAbilityTransferRoleBase_SetValue ToSetValue()
	{
		return new IAbilityTransferRoleBase_SetValue
		{
			Type = Type
		};
	}
}

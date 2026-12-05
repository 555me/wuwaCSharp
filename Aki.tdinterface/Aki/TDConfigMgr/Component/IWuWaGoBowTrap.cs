using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWuWaGoBowTrap : IWuWaGoEntityBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IWuWaGoBowTrap? FbInstance;

	protected new IWuWaGoBowTrap_SetValue? PocoInterface;

	public override EWuWaGoEntityType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWuWaGoEntityType.LevelCenter;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWuWaGoBowTrap_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWuWaGoBowTrap 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWuWaGoBowTrap_SetValue());
	}

	public static IWuWaGoBowTrap Create(Aki.TDConfigMgr.Component.Fb.IWuWaGoBowTrap? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWuWaGoBowTrap
		{
			FbInstance = instance
		};
	}

	public static IWuWaGoBowTrap CreateFromSetValue(IWuWaGoBowTrap_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWuWaGoBowTrap
		{
			PocoInterface = value
		};
	}

	public new IWuWaGoBowTrap_SetValue ToSetValue()
	{
		return new IWuWaGoBowTrap_SetValue
		{
			Type = Type
		};
	}
}

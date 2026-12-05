using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SimpleCombatComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SimpleCombatComponent? FbInstance;

	protected new SimpleCombatComponent_SetValue? PocoInterface;

	public override bool? Disabled
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Disabled;
			}
			return PocoInterface?.Disabled;
		}
		set
		{
			GetOrCreatePoco().Disabled = value;
		}
	}

	public override bool? EdIsLocked
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdIsLocked;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdIsLocked = value;
		}
	}

	public virtual int Id
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Id;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Id;
		}
		set
		{
			GetOrCreatePoco().Id = value;
		}
	}

	private SimpleCombatComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SimpleCombatComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SimpleCombatComponent_SetValue());
	}

	public static SimpleCombatComponent Create(Aki.TDConfigMgr.Component.Fb.SimpleCombatComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SimpleCombatComponent
		{
			FbInstance = instance
		};
	}

	public static SimpleCombatComponent CreateFromSetValue(SimpleCombatComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SimpleCombatComponent
		{
			PocoInterface = value
		};
	}

	public new SimpleCombatComponent_SetValue ToSetValue()
	{
		return new SimpleCombatComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Id = Id
		};
	}
}

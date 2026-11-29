using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CombatComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CombatComponent? FbInstance;

	protected new CombatComponent_SetValue? PocoInterface;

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

	private CombatComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CombatComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CombatComponent_SetValue());
	}

	public static CombatComponent Create(Aki.TDConfigMgr.Component.Fb.CombatComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CombatComponent
		{
			FbInstance = instance
		};
	}

	public static CombatComponent CreateFromSetValue(CombatComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CombatComponent
		{
			PocoInterface = value
		};
	}

	public new CombatComponent_SetValue ToSetValue()
	{
		return new CombatComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}

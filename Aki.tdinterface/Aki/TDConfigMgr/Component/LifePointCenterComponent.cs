using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class LifePointCenterComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.LifePointCenterComponent? FbInstance;

	protected new LifePointCenterComponent_SetValue? PocoInterface;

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

	private LifePointCenterComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("LifePointCenterComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new LifePointCenterComponent_SetValue());
	}

	public static LifePointCenterComponent Create(Aki.TDConfigMgr.Component.Fb.LifePointCenterComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new LifePointCenterComponent
		{
			FbInstance = instance
		};
	}

	public static LifePointCenterComponent CreateFromSetValue(LifePointCenterComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new LifePointCenterComponent
		{
			PocoInterface = value
		};
	}

	public new LifePointCenterComponent_SetValue ToSetValue()
	{
		return new LifePointCenterComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}

using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class AdviseItemComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.AdviseItemComponent? FbInstance;

	protected new AdviseItemComponent_SetValue? PocoInterface;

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

	private AdviseItemComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("AdviseItemComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new AdviseItemComponent_SetValue());
	}

	public static AdviseItemComponent Create(Aki.TDConfigMgr.Component.Fb.AdviseItemComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new AdviseItemComponent
		{
			FbInstance = instance
		};
	}

	public static AdviseItemComponent CreateFromSetValue(AdviseItemComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new AdviseItemComponent
		{
			PocoInterface = value
		};
	}

	public new AdviseItemComponent_SetValue ToSetValue()
	{
		return new AdviseItemComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}

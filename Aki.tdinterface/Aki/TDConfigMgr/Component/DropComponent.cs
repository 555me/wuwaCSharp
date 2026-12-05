using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DropComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DropComponent? FbInstance;

	protected new DropComponent_SetValue? PocoInterface;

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

	private DropComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DropComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DropComponent_SetValue());
	}

	public static DropComponent Create(Aki.TDConfigMgr.Component.Fb.DropComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DropComponent
		{
			FbInstance = instance
		};
	}

	public static DropComponent CreateFromSetValue(DropComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DropComponent
		{
			PocoInterface = value
		};
	}

	public new DropComponent_SetValue ToSetValue()
	{
		return new DropComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked
		};
	}
}

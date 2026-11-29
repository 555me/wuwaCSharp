using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class TurntableControlComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.TurntableControlComponent? FbInstance;

	protected new TurntableControlComponent_SetValue? PocoInterface;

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

	public virtual ITurntableControlType Config
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Config;
			}
			return PocoInterface?.Config;
		}
		set
		{
			GetOrCreatePoco().Config = value;
		}
	}

	private TurntableControlComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TurntableControlComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TurntableControlComponent_SetValue());
	}

	public static TurntableControlComponent Create(Aki.TDConfigMgr.Component.Fb.TurntableControlComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TurntableControlComponent
		{
			FbInstance = instance
		};
	}

	public static TurntableControlComponent CreateFromSetValue(TurntableControlComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TurntableControlComponent
		{
			PocoInterface = value
		};
	}

	public new TurntableControlComponent_SetValue ToSetValue()
	{
		return new TurntableControlComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			Config = Config
		};
	}
}

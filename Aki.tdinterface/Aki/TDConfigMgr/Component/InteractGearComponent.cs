using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class InteractGearComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.InteractGearComponent? FbInstance;

	protected new InteractGearComponent_SetValue? PocoInterface;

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

	public virtual float NormalPrepareTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NormalPrepareTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.NormalPrepareTime;
		}
		set
		{
			GetOrCreatePoco().NormalPrepareTime = value;
		}
	}

	public virtual float ActivePrepareTime
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ActivePrepareTime;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ActivePrepareTime;
		}
		set
		{
			GetOrCreatePoco().ActivePrepareTime = value;
		}
	}

	private InteractGearComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("InteractGearComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new InteractGearComponent_SetValue());
	}

	public static InteractGearComponent Create(Aki.TDConfigMgr.Component.Fb.InteractGearComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new InteractGearComponent
		{
			FbInstance = instance
		};
	}

	public static InteractGearComponent CreateFromSetValue(InteractGearComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new InteractGearComponent
		{
			PocoInterface = value
		};
	}

	public new InteractGearComponent_SetValue ToSetValue()
	{
		return new InteractGearComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			NormalPrepareTime = NormalPrepareTime,
			ActivePrepareTime = ActivePrepareTime
		};
	}
}

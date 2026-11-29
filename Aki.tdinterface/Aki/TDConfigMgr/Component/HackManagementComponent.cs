using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class HackManagementComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.HackManagementComponent? FbInstance;

	protected new HackManagementComponent_SetValue? PocoInterface;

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

	public virtual int MaxHackingCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxHackingCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.MaxHackingCount;
		}
		set
		{
			GetOrCreatePoco().MaxHackingCount = value;
		}
	}

	public virtual float ValidDistance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ValidDistance;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.ValidDistance;
		}
		set
		{
			GetOrCreatePoco().ValidDistance = value;
		}
	}

	private HackManagementComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("HackManagementComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new HackManagementComponent_SetValue());
	}

	public static HackManagementComponent Create(Aki.TDConfigMgr.Component.Fb.HackManagementComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new HackManagementComponent
		{
			FbInstance = instance
		};
	}

	public static HackManagementComponent CreateFromSetValue(HackManagementComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new HackManagementComponent
		{
			PocoInterface = value
		};
	}

	public new HackManagementComponent_SetValue ToSetValue()
	{
		return new HackManagementComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			MaxHackingCount = MaxHackingCount,
			ValidDistance = ValidDistance
		};
	}
}

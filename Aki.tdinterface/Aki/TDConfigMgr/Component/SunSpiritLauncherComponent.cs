using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class SunSpiritLauncherComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.SunSpiritLauncherComponent? FbInstance;

	protected new SunSpiritLauncherComponent_SetValue? PocoInterface;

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

	public virtual int AreaId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.AreaId;
		}
		set
		{
			GetOrCreatePoco().AreaId = value;
		}
	}

	public virtual int NeedsCount
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NeedsCount;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.NeedsCount;
		}
		set
		{
			GetOrCreatePoco().NeedsCount = value;
		}
	}

	public virtual int SunSpiritGearId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SunSpiritGearId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SunSpiritGearId;
		}
		set
		{
			GetOrCreatePoco().SunSpiritGearId = value;
		}
	}

	private SunSpiritLauncherComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("SunSpiritLauncherComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new SunSpiritLauncherComponent_SetValue());
	}

	public static SunSpiritLauncherComponent Create(Aki.TDConfigMgr.Component.Fb.SunSpiritLauncherComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new SunSpiritLauncherComponent
		{
			FbInstance = instance
		};
	}

	public static SunSpiritLauncherComponent CreateFromSetValue(SunSpiritLauncherComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new SunSpiritLauncherComponent
		{
			PocoInterface = value
		};
	}

	public new SunSpiritLauncherComponent_SetValue ToSetValue()
	{
		return new SunSpiritLauncherComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AreaId = AreaId,
			NeedsCount = NeedsCount,
			SunSpiritGearId = SunSpiritGearId
		};
	}
}

using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CombinedVisibleGroupComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CombinedVisibleGroupComponent? FbInstance;

	protected new CombinedVisibleGroupComponent_SetValue? PocoInterface;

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

	public virtual List<int> AreaIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.AreaIds;
			}
			return PocoInterface?.AreaIds;
		}
		set
		{
			GetOrCreatePoco().AreaIds = value;
		}
	}

	public virtual bool IncludeSubArea
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IncludeSubArea;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IncludeSubArea;
		}
		set
		{
			GetOrCreatePoco().IncludeSubArea = value;
		}
	}

	public virtual List<int> EntityIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EntityIds;
			}
			return PocoInterface?.EntityIds;
		}
		set
		{
			GetOrCreatePoco().EntityIds = value;
		}
	}

	private CombinedVisibleGroupComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CombinedVisibleGroupComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CombinedVisibleGroupComponent_SetValue());
	}

	public static CombinedVisibleGroupComponent Create(Aki.TDConfigMgr.Component.Fb.CombinedVisibleGroupComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CombinedVisibleGroupComponent
		{
			FbInstance = instance
		};
	}

	public static CombinedVisibleGroupComponent CreateFromSetValue(CombinedVisibleGroupComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CombinedVisibleGroupComponent
		{
			PocoInterface = value
		};
	}

	public new CombinedVisibleGroupComponent_SetValue ToSetValue()
	{
		return new CombinedVisibleGroupComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			AreaIds = AreaIds,
			IncludeSubArea = IncludeSubArea,
			EntityIds = EntityIds
		};
	}
}

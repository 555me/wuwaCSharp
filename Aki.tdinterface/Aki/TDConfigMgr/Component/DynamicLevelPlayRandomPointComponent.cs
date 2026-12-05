using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class DynamicLevelPlayRandomPointComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.DynamicLevelPlayRandomPointComponent? FbInstance;

	protected new DynamicLevelPlayRandomPointComponent_SetValue? PocoInterface;

	private IDynamicLevelPlayDarkTide _DynamicLevelPlayCache;

	private bool _DynamicLevelPlayInited;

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

	public virtual IDynamicLevelPlayDarkTide DynamicLevelPlay
	{
		get
		{
			if (_DynamicLevelPlayInited)
			{
				return _DynamicLevelPlayCache;
			}
			_DynamicLevelPlayInited = true;
			if (FbInstance != null)
			{
				_DynamicLevelPlayCache = IDynamicLevelPlayDarkTide.Create(FbInstance.DynamicLevelPlay);
			}
			else
			{
				_DynamicLevelPlayCache = PocoInterface?.DynamicLevelPlay;
			}
			return _DynamicLevelPlayCache;
		}
		set
		{
			GetOrCreatePoco().DynamicLevelPlay = value;
			_DynamicLevelPlayInited = false;
		}
	}

	private DynamicLevelPlayRandomPointComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("DynamicLevelPlayRandomPointComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new DynamicLevelPlayRandomPointComponent_SetValue());
	}

	public static DynamicLevelPlayRandomPointComponent Create(Aki.TDConfigMgr.Component.Fb.DynamicLevelPlayRandomPointComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new DynamicLevelPlayRandomPointComponent
		{
			FbInstance = instance
		};
	}

	public static DynamicLevelPlayRandomPointComponent CreateFromSetValue(DynamicLevelPlayRandomPointComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new DynamicLevelPlayRandomPointComponent
		{
			PocoInterface = value
		};
	}

	public new DynamicLevelPlayRandomPointComponent_SetValue ToSetValue()
	{
		return new DynamicLevelPlayRandomPointComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			DynamicLevelPlay = DynamicLevelPlay
		};
	}
}

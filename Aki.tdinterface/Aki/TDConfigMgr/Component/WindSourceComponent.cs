using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class WindSourceComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.WindSourceComponent? FbInstance;

	protected new WindSourceComponent_SetValue? PocoInterface;

	private IWindDirectional _WindSourceCache;

	private bool _WindSourceInited;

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

	public virtual IWindDirectional WindSource
	{
		get
		{
			if (_WindSourceInited)
			{
				return _WindSourceCache;
			}
			_WindSourceInited = true;
			if (FbInstance != null)
			{
				_WindSourceCache = IWindDirectional.Create(FbInstance.WindSource);
			}
			else
			{
				_WindSourceCache = PocoInterface?.WindSource;
			}
			return _WindSourceCache;
		}
		set
		{
			GetOrCreatePoco().WindSource = value;
			_WindSourceInited = false;
		}
	}

	private WindSourceComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("WindSourceComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new WindSourceComponent_SetValue());
	}

	public static WindSourceComponent Create(Aki.TDConfigMgr.Component.Fb.WindSourceComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new WindSourceComponent
		{
			FbInstance = instance
		};
	}

	public static WindSourceComponent CreateFromSetValue(WindSourceComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new WindSourceComponent
		{
			PocoInterface = value
		};
	}

	public new WindSourceComponent_SetValue ToSetValue()
	{
		return new WindSourceComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			WindSource = WindSource
		};
	}
}

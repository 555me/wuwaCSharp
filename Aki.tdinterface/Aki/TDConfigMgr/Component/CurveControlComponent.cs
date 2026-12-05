using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class CurveControlComponent : IComponentBase
{
	protected new Aki.TDConfigMgr.Component.Fb.CurveControlComponent? FbInstance;

	protected new CurveControlComponent_SetValue? PocoInterface;

	private IChargeSlashControl _CurveControlConfigCache;

	private bool _CurveControlConfigInited;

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

	public virtual IChargeSlashControl? CurveControlConfig
	{
		get
		{
			if (_CurveControlConfigInited)
			{
				return _CurveControlConfigCache;
			}
			_CurveControlConfigInited = true;
			if (FbInstance != null)
			{
				_CurveControlConfigCache = IChargeSlashControl.Create(FbInstance.CurveControlConfig);
			}
			else
			{
				_CurveControlConfigCache = PocoInterface?.CurveControlConfig;
			}
			return _CurveControlConfigCache;
		}
		set
		{
			GetOrCreatePoco().CurveControlConfig = value;
			_CurveControlConfigInited = false;
		}
	}

	private CurveControlComponent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("CurveControlComponent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new CurveControlComponent_SetValue());
	}

	public static CurveControlComponent Create(Aki.TDConfigMgr.Component.Fb.CurveControlComponent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new CurveControlComponent
		{
			FbInstance = instance
		};
	}

	public static CurveControlComponent CreateFromSetValue(CurveControlComponent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new CurveControlComponent
		{
			PocoInterface = value
		};
	}

	public new CurveControlComponent_SetValue ToSetValue()
	{
		return new CurveControlComponent_SetValue
		{
			Disabled = Disabled,
			EdIsLocked = EdIsLocked,
			CurveControlConfig = CurveControlConfig
		};
	}
}

using System;
using Aki.TDConfigMgr.Action;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IEntityScanFunction
{
	protected Aki.TDConfigMgr.Component.Fb.IEntityScanFunction? FbInstance;

	protected IEntityScanFunction_SetValue? PocoInterface;

	private IScanTraceEffect _TraceEffectCache;

	private bool _TraceEffectInited;

	public virtual int ScanId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ScanId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.ScanId;
		}
		set
		{
			GetOrCreatePoco().ScanId = value;
		}
	}

	public virtual bool IsConcealed
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsConcealed;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsConcealed;
		}
		set
		{
			GetOrCreatePoco().IsConcealed = value;
		}
	}

	public virtual IScanTraceEffect? TraceEffect
	{
		get
		{
			if (_TraceEffectInited)
			{
				return _TraceEffectCache;
			}
			_TraceEffectInited = true;
			if (FbInstance != null)
			{
				_TraceEffectCache = IScanTraceEffect.Create(FbInstance.TraceEffect);
			}
			else
			{
				_TraceEffectCache = PocoInterface?.TraceEffect;
			}
			return _TraceEffectCache;
		}
		set
		{
			GetOrCreatePoco().TraceEffect = value;
			_TraceEffectInited = false;
		}
	}

	public virtual ESpecificScanType? SpecificScanType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SpecificScanType;
			}
			return PocoInterface?.SpecificScanType;
		}
		set
		{
			GetOrCreatePoco().SpecificScanType = value;
		}
	}

	private IEntityScanFunction_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IEntityScanFunction 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IEntityScanFunction_SetValue());
	}

	public static IEntityScanFunction Create(Aki.TDConfigMgr.Component.Fb.IEntityScanFunction? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IEntityScanFunction
		{
			FbInstance = instance
		};
	}

	public static IEntityScanFunction CreateFromSetValue(IEntityScanFunction_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IEntityScanFunction
		{
			PocoInterface = value
		};
	}

	public IEntityScanFunction_SetValue ToSetValue()
	{
		return new IEntityScanFunction_SetValue
		{
			ScanId = ScanId,
			IsConcealed = IsConcealed,
			TraceEffect = TraceEffect,
			SpecificScanType = SpecificScanType
		};
	}
}

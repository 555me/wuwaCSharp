using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IOnMoveWithSplineEndAttachTiming : IAttachTiming
{
	protected new Aki.TDConfigMgr.Component.Fb.IOnMoveWithSplineEndAttachTiming? FbInstance;

	protected new IOnMoveWithSplineEndAttachTiming_SetValue? PocoInterface;

	public override EAttachTimingType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAttachTimingType.Default;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual int SplineEntityId
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SplineEntityId;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.SplineEntityId;
		}
		set
		{
			GetOrCreatePoco().SplineEntityId = value;
		}
	}

	private IOnMoveWithSplineEndAttachTiming_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnMoveWithSplineEndAttachTiming 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnMoveWithSplineEndAttachTiming_SetValue());
	}

	public static IOnMoveWithSplineEndAttachTiming Create(Aki.TDConfigMgr.Component.Fb.IOnMoveWithSplineEndAttachTiming? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnMoveWithSplineEndAttachTiming
		{
			FbInstance = instance
		};
	}

	public static IOnMoveWithSplineEndAttachTiming CreateFromSetValue(IOnMoveWithSplineEndAttachTiming_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnMoveWithSplineEndAttachTiming
		{
			PocoInterface = value
		};
	}

	public new IOnMoveWithSplineEndAttachTiming_SetValue ToSetValue()
	{
		return new IOnMoveWithSplineEndAttachTiming_SetValue
		{
			Type = Type,
			SplineEntityId = SplineEntityId
		};
	}
}

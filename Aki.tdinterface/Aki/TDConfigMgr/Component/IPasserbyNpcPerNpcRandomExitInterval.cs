using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPasserbyNpcPerNpcRandomExitInterval : IPasserbyNpcExitIntervalBase
{
	protected new Aki.TDConfigMgr.Component.Fb.IPasserbyNpcPerNpcRandomExitInterval? FbInstance;

	protected new IPasserbyNpcPerNpcRandomExitInterval_SetValue? PocoInterface;

	private IPasserbyNpcNearSplineStartFirstExitOrder _MoveOrderCache;

	private bool _MoveOrderInited;

	public override EPasserbyNpcExitIntervalType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EPasserbyNpcExitIntervalType.PerNpcRandom;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual IPasserbyNpcNearSplineStartFirstExitOrder MoveOrder
	{
		get
		{
			if (_MoveOrderInited)
			{
				return _MoveOrderCache;
			}
			_MoveOrderInited = true;
			if (FbInstance != null)
			{
				_MoveOrderCache = IPasserbyNpcNearSplineStartFirstExitOrder.Create(FbInstance.MoveOrder);
			}
			else
			{
				_MoveOrderCache = PocoInterface?.MoveOrder;
			}
			return _MoveOrderCache;
		}
		set
		{
			GetOrCreatePoco().MoveOrder = value;
			_MoveOrderInited = false;
		}
	}

	public virtual float MaxInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MaxInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MaxInterval;
		}
		set
		{
			GetOrCreatePoco().MaxInterval = value;
		}
	}

	public virtual float MinInterval
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MinInterval;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.MinInterval;
		}
		set
		{
			GetOrCreatePoco().MinInterval = value;
		}
	}

	private IPasserbyNpcPerNpcRandomExitInterval_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPasserbyNpcPerNpcRandomExitInterval 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPasserbyNpcPerNpcRandomExitInterval_SetValue());
	}

	public static IPasserbyNpcPerNpcRandomExitInterval Create(Aki.TDConfigMgr.Component.Fb.IPasserbyNpcPerNpcRandomExitInterval? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPasserbyNpcPerNpcRandomExitInterval
		{
			FbInstance = instance
		};
	}

	public static IPasserbyNpcPerNpcRandomExitInterval CreateFromSetValue(IPasserbyNpcPerNpcRandomExitInterval_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPasserbyNpcPerNpcRandomExitInterval
		{
			PocoInterface = value
		};
	}

	public new IPasserbyNpcPerNpcRandomExitInterval_SetValue ToSetValue()
	{
		return new IPasserbyNpcPerNpcRandomExitInterval_SetValue
		{
			Type = Type,
			MoveOrder = MoveOrder,
			MaxInterval = MaxInterval,
			MinInterval = MinInterval
		};
	}
}

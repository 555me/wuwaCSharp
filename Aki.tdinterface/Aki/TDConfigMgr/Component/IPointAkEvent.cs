using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IPointAkEvent : IAkEventTypeConfig
{
	protected new Aki.TDConfigMgr.Component.Fb.IPointAkEvent? FbInstance;

	protected new IPointAkEvent_SetValue? PocoInterface;

	public override EAkEventType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EAkEventType.Point;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual List<int>? PointIds
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PointIds;
			}
			return PocoInterface?.PointIds;
		}
		set
		{
			GetOrCreatePoco().PointIds = value;
		}
	}

	public virtual bool? UseListenerCone
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.UseListenerCone;
			}
			return PocoInterface?.UseListenerCone;
		}
		set
		{
			GetOrCreatePoco().UseListenerCone = value;
		}
	}

	public virtual bool? EnableOcclusion
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.EnableOcclusion;
			}
			return PocoInterface?.EnableOcclusion;
		}
		set
		{
			GetOrCreatePoco().EnableOcclusion = value;
		}
	}

	private IPointAkEvent_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPointAkEvent 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPointAkEvent_SetValue());
	}

	public static IPointAkEvent Create(Aki.TDConfigMgr.Component.Fb.IPointAkEvent? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPointAkEvent
		{
			FbInstance = instance
		};
	}

	public static IPointAkEvent CreateFromSetValue(IPointAkEvent_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPointAkEvent
		{
			PocoInterface = value
		};
	}

	public new IPointAkEvent_SetValue ToSetValue()
	{
		return new IPointAkEvent_SetValue
		{
			Type = Type,
			PointIds = PointIds,
			UseListenerCone = UseListenerCone,
			EnableOcclusion = EnableOcclusion
		};
	}
}

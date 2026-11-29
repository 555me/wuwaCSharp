using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWaySplinePointType
{
	protected Aki.TDConfigMgr.Component.Fb.IWaySplinePointType? FbInstance;

	protected IWaySplinePointType_SetValue? PocoInterface;

	public virtual EWaySplinePointType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EWaySplinePointType.Common;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IWaySplinePointType_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaySplinePointType 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaySplinePointType_SetValue());
	}

	public static IWaySplinePointType Create(Aki.TDConfigMgr.Component.Fb.IWaySplinePointType? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaySplinePointType
		{
			FbInstance = instance
		};
	}

	public static IWaySplinePointType CreateFromSetValue(IWaySplinePointType_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaySplinePointType
		{
			PocoInterface = value
		};
	}

	public IWaySplinePointType_SetValue ToSetValue()
	{
		return new IWaySplinePointType_SetValue
		{
			Type = Type
		};
	}
}

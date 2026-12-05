using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IWaySplineCommonPoint : IWaySplinePointType
{
	protected new Aki.TDConfigMgr.Component.Fb.IWaySplineCommonPoint? FbInstance;

	protected new IWaySplineCommonPoint_SetValue? PocoInterface;

	public override EWaySplinePointType Type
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

	private IWaySplineCommonPoint_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IWaySplineCommonPoint 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IWaySplineCommonPoint_SetValue());
	}

	public static IWaySplineCommonPoint Create(Aki.TDConfigMgr.Component.Fb.IWaySplineCommonPoint? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IWaySplineCommonPoint
		{
			FbInstance = instance
		};
	}

	public static IWaySplineCommonPoint CreateFromSetValue(IWaySplineCommonPoint_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IWaySplineCommonPoint
		{
			PocoInterface = value
		};
	}

	public new IWaySplineCommonPoint_SetValue ToSetValue()
	{
		return new IWaySplineCommonPoint_SetValue
		{
			Type = Type
		};
	}
}

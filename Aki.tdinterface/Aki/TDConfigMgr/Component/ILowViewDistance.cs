using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ILowViewDistance : IViewDistanceMode
{
	protected new Aki.TDConfigMgr.Component.Fb.ILowViewDistance? FbInstance;

	protected new ILowViewDistance_SetValue? PocoInterface;

	public override EViewDistanceType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EViewDistanceType.Low;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ILowViewDistance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ILowViewDistance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ILowViewDistance_SetValue());
	}

	public static ILowViewDistance Create(Aki.TDConfigMgr.Component.Fb.ILowViewDistance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ILowViewDistance
		{
			FbInstance = instance
		};
	}

	public static ILowViewDistance CreateFromSetValue(ILowViewDistance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ILowViewDistance
		{
			PocoInterface = value
		};
	}

	public new ILowViewDistance_SetValue ToSetValue()
	{
		return new ILowViewDistance_SetValue
		{
			Type = Type
		};
	}
}

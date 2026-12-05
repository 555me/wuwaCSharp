using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class ICustomViewDistance : IViewDistanceMode
{
	protected new Aki.TDConfigMgr.Component.Fb.ICustomViewDistance? FbInstance;

	protected new ICustomViewDistance_SetValue? PocoInterface;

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

	public virtual int Distance
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Distance;
			}
			if (PocoInterface == null)
			{
				return 0;
			}
			return PocoInterface.Distance;
		}
		set
		{
			GetOrCreatePoco().Distance = value;
		}
	}

	private ICustomViewDistance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ICustomViewDistance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ICustomViewDistance_SetValue());
	}

	public static ICustomViewDistance Create(Aki.TDConfigMgr.Component.Fb.ICustomViewDistance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ICustomViewDistance
		{
			FbInstance = instance
		};
	}

	public static ICustomViewDistance CreateFromSetValue(ICustomViewDistance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ICustomViewDistance
		{
			PocoInterface = value
		};
	}

	public new ICustomViewDistance_SetValue ToSetValue()
	{
		return new ICustomViewDistance_SetValue
		{
			Type = Type,
			Distance = Distance
		};
	}
}

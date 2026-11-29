using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IMidViewDistance : IViewDistanceMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IMidViewDistance? FbInstance;

	protected new IMidViewDistance_SetValue? PocoInterface;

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

	private IMidViewDistance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMidViewDistance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMidViewDistance_SetValue());
	}

	public static IMidViewDistance Create(Aki.TDConfigMgr.Component.Fb.IMidViewDistance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMidViewDistance
		{
			FbInstance = instance
		};
	}

	public static IMidViewDistance CreateFromSetValue(IMidViewDistance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMidViewDistance
		{
			PocoInterface = value
		};
	}

	public new IMidViewDistance_SetValue ToSetValue()
	{
		return new IMidViewDistance_SetValue
		{
			Type = Type
		};
	}
}

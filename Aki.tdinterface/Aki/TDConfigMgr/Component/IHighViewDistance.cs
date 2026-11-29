using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IHighViewDistance : IViewDistanceMode
{
	protected new Aki.TDConfigMgr.Component.Fb.IHighViewDistance? FbInstance;

	protected new IHighViewDistance_SetValue? PocoInterface;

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

	private IHighViewDistance_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IHighViewDistance 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IHighViewDistance_SetValue());
	}

	public static IHighViewDistance Create(Aki.TDConfigMgr.Component.Fb.IHighViewDistance? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IHighViewDistance
		{
			FbInstance = instance
		};
	}

	public static IHighViewDistance CreateFromSetValue(IHighViewDistance_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IHighViewDistance
		{
			PocoInterface = value
		};
	}

	public new IHighViewDistance_SetValue ToSetValue()
	{
		return new IHighViewDistance_SetValue
		{
			Type = Type
		};
	}
}

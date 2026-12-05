using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IViewDistanceMode
{
	protected Aki.TDConfigMgr.Component.Fb.IViewDistanceMode? FbInstance;

	protected IViewDistanceMode_SetValue? PocoInterface;

	public virtual EViewDistanceType Type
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

	private IViewDistanceMode_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IViewDistanceMode 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IViewDistanceMode_SetValue());
	}

	public static IViewDistanceMode Create(Aki.TDConfigMgr.Component.Fb.IViewDistanceMode? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IViewDistanceMode
		{
			FbInstance = instance
		};
	}

	public static IViewDistanceMode CreateFromSetValue(IViewDistanceMode_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IViewDistanceMode
		{
			PocoInterface = value
		};
	}

	public IViewDistanceMode_SetValue ToSetValue()
	{
		return new IViewDistanceMode_SetValue
		{
			Type = Type
		};
	}
}

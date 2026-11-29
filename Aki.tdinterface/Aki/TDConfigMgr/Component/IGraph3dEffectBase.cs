using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IGraph3dEffectBase
{
	protected Aki.TDConfigMgr.Component.Fb.IGraph3dEffectBase? FbInstance;

	protected IGraph3dEffectBase_SetValue? PocoInterface;

	public virtual EGraph3dEffectType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGraph3dEffectType.FireBoxFish;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGraph3dEffectBase_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGraph3dEffectBase 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGraph3dEffectBase_SetValue());
	}

	public static IGraph3dEffectBase Create(Aki.TDConfigMgr.Component.Fb.IGraph3dEffectBase? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGraph3dEffectBase
		{
			FbInstance = instance
		};
	}

	public static IGraph3dEffectBase CreateFromSetValue(IGraph3dEffectBase_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGraph3dEffectBase
		{
			PocoInterface = value
		};
	}

	public IGraph3dEffectBase_SetValue ToSetValue()
	{
		return new IGraph3dEffectBase_SetValue
		{
			Type = Type
		};
	}
}

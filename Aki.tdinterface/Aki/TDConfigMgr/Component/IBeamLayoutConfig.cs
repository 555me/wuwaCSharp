using System;
using Aki.TDConfigMgr.Component.Fb;

namespace Aki.TDConfigMgr.Component;

public class IBeamLayoutConfig
{
	protected Aki.TDConfigMgr.Component.Fb.IBeamLayoutConfig? FbInstance;

	protected IBeamLayoutConfig_SetValue? PocoInterface;

	public virtual EBeamLayoutType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EBeamLayoutType.BeamWall;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IBeamLayoutConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IBeamLayoutConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IBeamLayoutConfig_SetValue());
	}

	public static IBeamLayoutConfig Create(Aki.TDConfigMgr.Component.Fb.IBeamLayoutConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IBeamLayoutConfig
		{
			FbInstance = instance
		};
	}

	public static IBeamLayoutConfig CreateFromSetValue(IBeamLayoutConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IBeamLayoutConfig
		{
			PocoInterface = value
		};
	}

	public IBeamLayoutConfig_SetValue ToSetValue()
	{
		return new IBeamLayoutConfig_SetValue
		{
			Type = Type
		};
	}
}

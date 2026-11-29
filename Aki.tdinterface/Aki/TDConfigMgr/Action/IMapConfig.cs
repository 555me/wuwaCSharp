using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMapConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IMapConfig? FbInstance;

	protected IMapConfig_SetValue? PocoInterface;

	public virtual bool ExpandAreaTerminal
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ExpandAreaTerminal;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.ExpandAreaTerminal;
		}
		set
		{
			GetOrCreatePoco().ExpandAreaTerminal = value;
		}
	}

	private IMapConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMapConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMapConfig_SetValue());
	}

	public static IMapConfig Create(Aki.TDConfigMgr.Action.Fb.IMapConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMapConfig
		{
			FbInstance = instance
		};
	}

	public static IMapConfig CreateFromSetValue(IMapConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMapConfig
		{
			PocoInterface = value
		};
	}

	public IMapConfig_SetValue ToSetValue()
	{
		return new IMapConfig_SetValue
		{
			ExpandAreaTerminal = ExpandAreaTerminal
		};
	}
}

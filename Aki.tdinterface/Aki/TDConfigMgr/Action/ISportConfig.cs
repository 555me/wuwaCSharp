using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ISportConfig
{
	protected Aki.TDConfigMgr.Action.Fb.ISportConfig? FbInstance;

	protected ISportConfig_SetValue? PocoInterface;

	public virtual ESportStateType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESportStateType.Slide;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private ISportConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ISportConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ISportConfig_SetValue());
	}

	public static ISportConfig Create(Aki.TDConfigMgr.Action.Fb.ISportConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ISportConfig
		{
			FbInstance = instance
		};
	}

	public static ISportConfig CreateFromSetValue(ISportConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ISportConfig
		{
			PocoInterface = value
		};
	}

	public ISportConfig_SetValue ToSetValue()
	{
		return new ISportConfig_SetValue
		{
			Type = Type
		};
	}
}

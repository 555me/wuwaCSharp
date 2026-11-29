using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IPetalFlyConfig : ISportConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IPetalFlyConfig? FbInstance;

	protected new IPetalFlyConfig_SetValue? PocoInterface;

	public override ESportStateType Type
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

	private IPetalFlyConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IPetalFlyConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IPetalFlyConfig_SetValue());
	}

	public static IPetalFlyConfig Create(Aki.TDConfigMgr.Action.Fb.IPetalFlyConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IPetalFlyConfig
		{
			FbInstance = instance
		};
	}

	public static IPetalFlyConfig CreateFromSetValue(IPetalFlyConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IPetalFlyConfig
		{
			PocoInterface = value
		};
	}

	public new IPetalFlyConfig_SetValue ToSetValue()
	{
		return new IPetalFlyConfig_SetValue
		{
			Type = Type
		};
	}
}

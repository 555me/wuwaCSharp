using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGamepadShakeConfig
{
	protected Aki.TDConfigMgr.Action.Fb.IGamepadShakeConfig? FbInstance;

	protected IGamepadShakeConfig_SetValue? PocoInterface;

	public virtual EGamepadShakeType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return EGamepadShakeType.Onetime;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	private IGamepadShakeConfig_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGamepadShakeConfig 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGamepadShakeConfig_SetValue());
	}

	public static IGamepadShakeConfig Create(Aki.TDConfigMgr.Action.Fb.IGamepadShakeConfig? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGamepadShakeConfig
		{
			FbInstance = instance
		};
	}

	public static IGamepadShakeConfig CreateFromSetValue(IGamepadShakeConfig_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGamepadShakeConfig
		{
			PocoInterface = value
		};
	}

	public IGamepadShakeConfig_SetValue ToSetValue()
	{
		return new IGamepadShakeConfig_SetValue
		{
			Type = Type
		};
	}
}

using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IGamepadShakeOptions
{
	protected Aki.TDConfigMgr.Action.Fb.IGamepadShakeOptions? FbInstance;

	protected IGamepadShakeOptions_SetValue? PocoInterface;

	public virtual string KuroForceFeedbackEffect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KuroForceFeedbackEffect;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.KuroForceFeedbackEffect;
		}
		set
		{
			GetOrCreatePoco().KuroForceFeedbackEffect = value;
		}
	}

	public virtual IGamepadShakeConfig GamepadShakeConfig
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GamepadShakeConfig;
			}
			return PocoInterface?.GamepadShakeConfig;
		}
		set
		{
			GetOrCreatePoco().GamepadShakeConfig = value;
		}
	}

	private IGamepadShakeOptions_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IGamepadShakeOptions 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IGamepadShakeOptions_SetValue());
	}

	public static IGamepadShakeOptions Create(Aki.TDConfigMgr.Action.Fb.IGamepadShakeOptions? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IGamepadShakeOptions
		{
			FbInstance = instance
		};
	}

	public static IGamepadShakeOptions CreateFromSetValue(IGamepadShakeOptions_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IGamepadShakeOptions
		{
			PocoInterface = value
		};
	}

	public IGamepadShakeOptions_SetValue ToSetValue()
	{
		return new IGamepadShakeOptions_SetValue
		{
			KuroForceFeedbackEffect = KuroForceFeedbackEffect,
			GamepadShakeConfig = GamepadShakeConfig
		};
	}
}

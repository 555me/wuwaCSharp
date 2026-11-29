using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class TriggerGamepadShake : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.TriggerGamepadShake? FbInstance;

	protected TriggerGamepadShake_SetValue? PocoInterface;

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

	private TriggerGamepadShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("TriggerGamepadShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new TriggerGamepadShake_SetValue());
	}

	public static TriggerGamepadShake Create(Aki.TDConfigMgr.Action.Fb.TriggerGamepadShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new TriggerGamepadShake
		{
			FbInstance = instance
		};
	}

	public static TriggerGamepadShake CreateFromSetValue(TriggerGamepadShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new TriggerGamepadShake
		{
			PocoInterface = value
		};
	}

	public TriggerGamepadShake_SetValue ToSetValue()
	{
		return new TriggerGamepadShake_SetValue
		{
			KuroForceFeedbackEffect = KuroForceFeedbackEffect,
			GamepadShakeConfig = GamepadShakeConfig
		};
	}
}

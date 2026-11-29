using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IContinualGamepadShake : IGamepadShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IContinualGamepadShake? FbInstance;

	protected new IContinualGamepadShake_SetValue? PocoInterface;

	public override EGamepadShakeType Type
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

	public virtual bool? IsIgnoreTimeDilation
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsIgnoreTimeDilation;
			}
			return PocoInterface?.IsIgnoreTimeDilation;
		}
		set
		{
			GetOrCreatePoco().IsIgnoreTimeDilation = value;
		}
	}

	public virtual float Duration
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Duration;
			}
			if (PocoInterface == null)
			{
				return 0f;
			}
			return PocoInterface.Duration;
		}
		set
		{
			GetOrCreatePoco().Duration = value;
		}
	}

	public virtual bool IsLoop
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsLoop;
			}
			if (PocoInterface == null)
			{
				return false;
			}
			return PocoInterface.IsLoop;
		}
		set
		{
			GetOrCreatePoco().IsLoop = value;
		}
	}

	public virtual string? GamepadShakeTag
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GamepadShakeTag;
			}
			return PocoInterface?.GamepadShakeTag;
		}
		set
		{
			GetOrCreatePoco().GamepadShakeTag = value;
		}
	}

	private IContinualGamepadShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IContinualGamepadShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IContinualGamepadShake_SetValue());
	}

	public static IContinualGamepadShake Create(Aki.TDConfigMgr.Action.Fb.IContinualGamepadShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IContinualGamepadShake
		{
			FbInstance = instance
		};
	}

	public static IContinualGamepadShake CreateFromSetValue(IContinualGamepadShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IContinualGamepadShake
		{
			PocoInterface = value
		};
	}

	public new IContinualGamepadShake_SetValue ToSetValue()
	{
		return new IContinualGamepadShake_SetValue
		{
			Type = Type,
			IsIgnoreTimeDilation = IsIgnoreTimeDilation,
			Duration = Duration,
			IsLoop = IsLoop,
			GamepadShakeTag = GamepadShakeTag
		};
	}
}

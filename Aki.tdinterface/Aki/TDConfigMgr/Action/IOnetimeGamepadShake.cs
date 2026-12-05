using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IOnetimeGamepadShake : IGamepadShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IOnetimeGamepadShake? FbInstance;

	protected new IOnetimeGamepadShake_SetValue? PocoInterface;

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

	private IOnetimeGamepadShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IOnetimeGamepadShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IOnetimeGamepadShake_SetValue());
	}

	public static IOnetimeGamepadShake Create(Aki.TDConfigMgr.Action.Fb.IOnetimeGamepadShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IOnetimeGamepadShake
		{
			FbInstance = instance
		};
	}

	public static IOnetimeGamepadShake CreateFromSetValue(IOnetimeGamepadShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IOnetimeGamepadShake
		{
			PocoInterface = value
		};
	}

	public new IOnetimeGamepadShake_SetValue ToSetValue()
	{
		return new IOnetimeGamepadShake_SetValue
		{
			Type = Type,
			IsIgnoreTimeDilation = IsIgnoreTimeDilation,
			GamepadShakeTag = GamepadShakeTag
		};
	}
}

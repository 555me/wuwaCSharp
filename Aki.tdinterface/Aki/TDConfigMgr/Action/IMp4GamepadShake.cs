using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class IMp4GamepadShake : IGamepadShakeConfig
{
	protected new Aki.TDConfigMgr.Action.Fb.IMp4GamepadShake? FbInstance;

	protected new IMp4GamepadShake_SetValue? PocoInterface;

	private IMp4GamepadShakeFadeInConfig _FadeInConfigCache;

	private bool _FadeInConfigInited;

	private IMp4GamepadShakeFadeOutConfig _FadeOutConfigCache;

	private bool _FadeOutConfigInited;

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

	public virtual IMp4GamepadShakeFadeInConfig? FadeInConfig
	{
		get
		{
			if (_FadeInConfigInited)
			{
				return _FadeInConfigCache;
			}
			_FadeInConfigInited = true;
			if (FbInstance != null)
			{
				_FadeInConfigCache = IMp4GamepadShakeFadeInConfig.Create(FbInstance.FadeInConfig);
			}
			else
			{
				_FadeInConfigCache = PocoInterface?.FadeInConfig;
			}
			return _FadeInConfigCache;
		}
		set
		{
			GetOrCreatePoco().FadeInConfig = value;
			_FadeInConfigInited = false;
		}
	}

	public virtual IMp4GamepadShakeFadeOutConfig? FadeOutConfig
	{
		get
		{
			if (_FadeOutConfigInited)
			{
				return _FadeOutConfigCache;
			}
			_FadeOutConfigInited = true;
			if (FbInstance != null)
			{
				_FadeOutConfigCache = IMp4GamepadShakeFadeOutConfig.Create(FbInstance.FadeOutConfig);
			}
			else
			{
				_FadeOutConfigCache = PocoInterface?.FadeOutConfig;
			}
			return _FadeOutConfigCache;
		}
		set
		{
			GetOrCreatePoco().FadeOutConfig = value;
			_FadeOutConfigInited = false;
		}
	}

	public virtual float? ShakeScale
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ShakeScale;
			}
			return PocoInterface?.ShakeScale;
		}
		set
		{
			GetOrCreatePoco().ShakeScale = value;
		}
	}

	private IMp4GamepadShake_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("IMp4GamepadShake 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new IMp4GamepadShake_SetValue());
	}

	public static IMp4GamepadShake Create(Aki.TDConfigMgr.Action.Fb.IMp4GamepadShake? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new IMp4GamepadShake
		{
			FbInstance = instance
		};
	}

	public static IMp4GamepadShake CreateFromSetValue(IMp4GamepadShake_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new IMp4GamepadShake
		{
			PocoInterface = value
		};
	}

	public new IMp4GamepadShake_SetValue ToSetValue()
	{
		return new IMp4GamepadShake_SetValue
		{
			Type = Type,
			FadeInConfig = FadeInConfig,
			FadeOutConfig = FadeOutConfig,
			ShakeScale = ShakeScale
		};
	}
}

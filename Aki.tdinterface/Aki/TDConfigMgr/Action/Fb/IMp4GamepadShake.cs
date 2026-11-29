using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IMp4GamepadShake : IGamepadShakeConfig
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShake Instance;

	private IMp4GamepadShakeFadeInConfig? _FadeInConfigCache;

	private bool _FadeInConfigInited;

	private IMp4GamepadShakeFadeOutConfig? _FadeOutConfigCache;

	private bool _FadeOutConfigInited;

	public override EGamepadShakeType Type => (EGamepadShakeType)Instance.Type;

	public virtual IMp4GamepadShakeFadeInConfig? FadeInConfig
	{
		get
		{
			if (_FadeInConfigInited)
			{
				return _FadeInConfigCache;
			}
			_FadeInConfigInited = true;
			_FadeInConfigCache = IMp4GamepadShakeFadeInConfig.Create(Instance.FadeInConfig);
			return _FadeInConfigCache;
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
			_FadeOutConfigCache = IMp4GamepadShakeFadeOutConfig.Create(Instance.FadeOutConfig);
			return _FadeOutConfigCache;
		}
	}

	public virtual float? ShakeScale
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ShakeScale;
		}
	}

	public static IMp4GamepadShake Create(Aki.UniverseEditor.Interface.Fbs.Action.IMp4GamepadShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IMp4GamepadShake
		{
			Instance = instance.Value
		};
	}
}

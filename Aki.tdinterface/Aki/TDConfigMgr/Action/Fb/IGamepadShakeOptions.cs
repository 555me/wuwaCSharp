using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IGamepadShakeOptions
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeOptions Instance;

	private Aki.TDConfigMgr.Action.IGamepadShakeConfig _GamepadShakeConfigCache;

	private bool _GamepadShakeConfigInited;

	public virtual string KuroForceFeedbackEffect => Instance.KuroForceFeedbackEffect;

	public virtual Aki.TDConfigMgr.Action.IGamepadShakeConfig GamepadShakeConfig
	{
		get
		{
			if (_GamepadShakeConfigInited)
			{
				return _GamepadShakeConfigCache;
			}
			_GamepadShakeConfigInited = true;
			_GamepadShakeConfigCache = ActionReadHelper.ReadIGamepadShakeOptions_GamepadShakeConfig(Instance);
			return _GamepadShakeConfigCache;
		}
	}

	public static IGamepadShakeOptions Create(Aki.UniverseEditor.Interface.Fbs.Action.IGamepadShakeOptions? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGamepadShakeOptions
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TriggerGamepadShake : ActionParams
{
	private ITriggerGamepadShake Instance;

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
			_GamepadShakeConfigCache = ActionReadHelper.ReadTriggerGamepadShake_GamepadShakeConfig(Instance);
			return _GamepadShakeConfigCache;
		}
	}

	public static TriggerGamepadShake Create(ITriggerGamepadShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerGamepadShake
		{
			Instance = instance.Value
		};
	}
}

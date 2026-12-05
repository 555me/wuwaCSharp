using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class TriggerCameraShake : ActionParams
{
	private ITriggerCameraShake Instance;

	private Aki.TDConfigMgr.Action.ICameraShakeConfig _CameraShakeConfigCache;

	private bool _CameraShakeConfigInited;

	public virtual Aki.TDConfigMgr.Action.ICameraShakeConfig CameraShakeConfig
	{
		get
		{
			if (_CameraShakeConfigInited)
			{
				return _CameraShakeConfigCache;
			}
			_CameraShakeConfigInited = true;
			_CameraShakeConfigCache = ActionReadHelper.ReadTriggerCameraShake_CameraShakeConfig(Instance);
			return _CameraShakeConfigCache;
		}
	}

	public virtual string CameraShakeBp => Instance.CameraShakeBp;

	public static TriggerCameraShake Create(ITriggerCameraShake? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new TriggerCameraShake
		{
			Instance = instance.Value
		};
	}
}

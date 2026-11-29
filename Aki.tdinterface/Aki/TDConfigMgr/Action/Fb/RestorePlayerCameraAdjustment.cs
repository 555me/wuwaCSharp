using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class RestorePlayerCameraAdjustment : ActionParams
{
	private IRestorePlayerCameraAdjustment Instance;

	private IResetFocusConfig? _ResetFocusCache;

	private bool _ResetFocusInited;

	public virtual IResetFocusConfig? ResetFocus
	{
		get
		{
			if (_ResetFocusInited)
			{
				return _ResetFocusCache;
			}
			_ResetFocusInited = true;
			_ResetFocusCache = IResetFocusConfig.Create(Instance.ResetFocus);
			return _ResetFocusCache;
		}
	}

	public virtual string? SubScreenKey => Instance.SubScreenKey;

	public static RestorePlayerCameraAdjustment Create(IRestorePlayerCameraAdjustment? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new RestorePlayerCameraAdjustment
		{
			Instance = instance.Value
		};
	}
}

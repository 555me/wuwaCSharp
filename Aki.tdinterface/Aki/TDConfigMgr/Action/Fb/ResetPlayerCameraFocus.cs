using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ResetPlayerCameraFocus : ActionParams
{
	private IResetPlayerCameraFocus Instance;

	private Aki.TDConfigMgr.Action.IResetPlayerFocusType _ResetTypeCache;

	private bool _ResetTypeInited;

	public virtual Aki.TDConfigMgr.Action.IResetPlayerFocusType ResetType
	{
		get
		{
			if (_ResetTypeInited)
			{
				return _ResetTypeCache;
			}
			_ResetTypeInited = true;
			_ResetTypeCache = ActionReadHelper.ReadResetPlayerCameraFocus_ResetType(Instance);
			return _ResetTypeCache;
		}
	}

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual bool? CannotInterrupt
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.CannotInterrupt;
		}
	}

	public virtual float? Duration
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Duration;
		}
	}

	public static ResetPlayerCameraFocus Create(IResetPlayerCameraFocus? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ResetPlayerCameraFocus
		{
			Instance = instance.Value
		};
	}
}

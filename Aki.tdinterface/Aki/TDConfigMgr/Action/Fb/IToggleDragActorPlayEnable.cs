using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IToggleDragActorPlayEnable : IToggleDragActorPlayType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayEnable Instance;

	private IFixedCameraConfig? _CameraConfigCache;

	private bool _CameraConfigInited;

	public override EToggleDragActorPlayType Type => (EToggleDragActorPlayType)Instance.Type;

	public virtual IFixedCameraConfig CameraConfig
	{
		get
		{
			if (_CameraConfigInited)
			{
				return _CameraConfigCache;
			}
			_CameraConfigInited = true;
			_CameraConfigCache = IFixedCameraConfig.Create(Instance.CameraConfig);
			return _CameraConfigCache;
		}
	}

	public virtual string? TidMainText => Instance.TidMainText;

	public virtual string? TidSubText => Instance.TidSubText;

	public virtual string? TidHintText => Instance.TidHintText;

	public virtual bool? KeepDialog
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.KeepDialog;
		}
	}

	public virtual bool? DisableExit
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.DisableExit;
		}
	}

	public virtual string? EdTidMainText => null;

	public virtual string? EdTidSubText => null;

	public virtual string? EdTidHintText => null;

	public static IToggleDragActorPlayEnable Create(Aki.UniverseEditor.Interface.Fbs.Action.IToggleDragActorPlayEnable? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IToggleDragActorPlayEnable
		{
			Instance = instance.Value
		};
	}
}

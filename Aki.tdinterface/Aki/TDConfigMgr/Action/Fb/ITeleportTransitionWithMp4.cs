using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITeleportTransitionWithMp4 : ITeleportTransitionType
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithMp4 Instance;

	private IMp4BackgroundColor? _BackgroundColorCache;

	private bool _BackgroundColorInited;

	public override ETeleportTransitionType Type => (ETeleportTransitionType)Instance.Type;

	public virtual string Mp4Path => Instance.Mp4Path;

	public virtual bool? IsFadeInScreenAfterTeleport
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsFadeInScreenAfterTeleport;
		}
	}

	public virtual bool? ReplayWhenReLogin
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.ReplayWhenReLogin;
		}
	}

	public virtual IMp4BackgroundColor? BackgroundColor
	{
		get
		{
			if (_BackgroundColorInited)
			{
				return _BackgroundColorCache;
			}
			_BackgroundColorInited = true;
			_BackgroundColorCache = IMp4BackgroundColor.Create(Instance.BackgroundColor);
			return _BackgroundColorCache;
		}
	}

	public virtual EAfterTeleportScreenColor? AfterTeleportScreenColor
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (EAfterTeleportScreenColor)Instance.AfterTeleportScreenColor;
		}
	}

	public static ITeleportTransitionWithMp4 Create(Aki.UniverseEditor.Interface.Fbs.Action.ITeleportTransitionWithMp4? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITeleportTransitionWithMp4
		{
			Instance = instance.Value
		};
	}
}

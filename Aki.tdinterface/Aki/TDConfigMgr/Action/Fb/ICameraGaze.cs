using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ICameraGaze
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ICameraGaze Instance;

	public virtual float FadeInTime => Instance.FadeInTime;

	public virtual float StayTime => Instance.StayTime;

	public virtual float? FadeOutTime
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.FadeOutTime;
		}
	}

	public virtual bool? LockCamera
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.LockCamera;
		}
	}

	public virtual int LockPriority => Instance.LockPriority;

	public virtual bool? GazeInHook
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.GazeInHook;
		}
	}

	public static ICameraGaze Create(Aki.UniverseEditor.Interface.Fbs.Action.ICameraGaze? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ICameraGaze
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Component;

namespace Aki.TDConfigMgr.Component.Fb;

public class IGazePerformance
{
	private Aki.UniverseEditor.Interface.Fbs.Component.IGazePerformance Instance;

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

	public static IGazePerformance Create(Aki.UniverseEditor.Interface.Fbs.Component.IGazePerformance? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IGazePerformance
		{
			Instance = instance.Value
		};
	}
}

using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayWalkingOverlayMontage : ActionParams
{
	private IPlayWalkingOverlayMontage Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual int OverlapMontageId => Instance.OverlapMontageId;

	public virtual float? LoopDuration
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.LoopDuration;
		}
	}

	public virtual int? RepeatTimes
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.RepeatTimes;
		}
	}

	public static PlayWalkingOverlayMontage Create(IPlayWalkingOverlayMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayWalkingOverlayMontage
		{
			Instance = instance.Value
		};
	}
}

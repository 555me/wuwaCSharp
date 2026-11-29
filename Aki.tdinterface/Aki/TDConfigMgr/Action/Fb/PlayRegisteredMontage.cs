using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayRegisteredMontage : ActionParams
{
	private IPlayRegisteredMontage Instance;

	public virtual int EntityId => Instance.EntityId;

	public virtual int MontageId => Instance.MontageId;

	public virtual bool? IsOverlayMontage
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsOverlayMontage;
		}
	}

	public virtual bool? IsAbpMontage
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.IsAbpMontage;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.FaceExpressionId;
		}
	}

	public virtual float? LoopDuration
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.RepeatTimes;
		}
	}

	public virtual bool? KeepMontageWhenEnd
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.KeepMontageWhenEnd;
		}
	}

	public virtual bool? KeepMontageAfterFlow
	{
		get
		{
			if ((Instance.NullMask & 0x40) == 0)
			{
				return null;
			}
			return Instance.KeepMontageAfterFlow;
		}
	}

	public static PlayRegisteredMontage Create(IPlayRegisteredMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayRegisteredMontage
		{
			Instance = instance.Value
		};
	}
}

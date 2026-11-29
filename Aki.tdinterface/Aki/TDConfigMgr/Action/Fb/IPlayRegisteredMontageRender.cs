using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayRegisteredMontageRender
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayRegisteredMontageRender Instance;

	private IMontageId? _MontageIdCache;

	private bool _MontageIdInited;

	public virtual int EntityId => Instance.EntityId;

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

	public virtual IMontageId MontageId
	{
		get
		{
			if (_MontageIdInited)
			{
				return _MontageIdCache;
			}
			_MontageIdInited = true;
			_MontageIdCache = IMontageId.Create(Instance.MontageId);
			return _MontageIdCache;
		}
	}

	public virtual int? FaceExpressionId
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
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
			if ((Instance.NullMask & 4) == 0)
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
			if ((Instance.NullMask & 8) == 0)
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
			if ((Instance.NullMask & 0x10) == 0)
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
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.KeepMontageAfterFlow;
		}
	}

	public static IPlayRegisteredMontageRender Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayRegisteredMontageRender? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayRegisteredMontageRender
		{
			Instance = instance.Value
		};
	}
}

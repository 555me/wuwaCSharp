using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class IPlayWalkingOverlayRenderMontage
{
	private Aki.UniverseEditor.Interface.Fbs.Action.IPlayWalkingOverlayRenderMontage Instance;

	private IMontageId? _OverlapMontageIdCache;

	private bool _OverlapMontageIdInited;

	public virtual int EntityId => Instance.EntityId;

	public virtual IMontageId OverlapMontageId
	{
		get
		{
			if (_OverlapMontageIdInited)
			{
				return _OverlapMontageIdCache;
			}
			_OverlapMontageIdInited = true;
			_OverlapMontageIdCache = IMontageId.Create(Instance.OverlapMontageId);
			return _OverlapMontageIdCache;
		}
	}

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

	public static IPlayWalkingOverlayRenderMontage Create(Aki.UniverseEditor.Interface.Fbs.Action.IPlayWalkingOverlayRenderMontage? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new IPlayWalkingOverlayRenderMontage
		{
			Instance = instance.Value
		};
	}
}

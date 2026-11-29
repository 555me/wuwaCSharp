using Aki.UniverseEditor.Interface.Fbs.Quest;

namespace Aki.TDConfigMgr.Quest.Fb;

public class ITrackTarget
{
	private Aki.UniverseEditor.Interface.Fbs.Quest.ITrackTarget Instance;

	private Aki.TDConfigMgr.Quest.ITrackType _TrackTypeCache;

	private bool _TrackTypeInited;

	private IZaxisViewRange? _ZaxisViewRangeCache;

	private bool _ZaxisViewRangeInited;

	private ITrackEffectAutoChange? _EffectOptionCache;

	private bool _EffectOptionInited;

	public virtual Aki.TDConfigMgr.Quest.ITrackType TrackType
	{
		get
		{
			if (_TrackTypeInited)
			{
				return _TrackTypeCache;
			}
			_TrackTypeInited = true;
			_TrackTypeCache = QuestReadHelper.ReadITrackTarget_TrackType(Instance);
			return _TrackTypeCache;
		}
	}

	public virtual ETrackViewMode? TrackViewMode
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return (ETrackViewMode)Instance.TrackViewMode;
		}
	}

	public virtual float? Range
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.Range;
		}
	}

	public virtual float? ViewRange
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.ViewRange;
		}
	}

	public virtual IZaxisViewRange? ZaxisViewRange
	{
		get
		{
			if (_ZaxisViewRangeInited)
			{
				return _ZaxisViewRangeCache;
			}
			_ZaxisViewRangeInited = true;
			_ZaxisViewRangeCache = IZaxisViewRange.Create(Instance.ZaxisViewRange);
			return _ZaxisViewRangeCache;
		}
	}

	public virtual ETrackEffect? Effect
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return (ETrackEffect)Instance.Effect;
		}
	}

	public virtual ITrackEffectAutoChange? EffectOption
	{
		get
		{
			if (_EffectOptionInited)
			{
				return _EffectOptionCache;
			}
			_EffectOptionInited = true;
			_EffectOptionCache = ITrackEffectAutoChange.Create(Instance.EffectOption);
			return _EffectOptionCache;
		}
	}

	public static ITrackTarget Create(Aki.UniverseEditor.Interface.Fbs.Quest.ITrackTarget? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITrackTarget
		{
			Instance = instance.Value
		};
	}
}

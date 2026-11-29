using System;
using Aki.TDConfigMgr.Quest.Fb;

namespace Aki.TDConfigMgr.Quest;

public class ITrackTarget
{
	protected Aki.TDConfigMgr.Quest.Fb.ITrackTarget? FbInstance;

	protected ITrackTarget_SetValue? PocoInterface;

	private IZaxisViewRange _ZaxisViewRangeCache;

	private bool _ZaxisViewRangeInited;

	private ITrackEffectAutoChange _EffectOptionCache;

	private bool _EffectOptionInited;

	public virtual ITrackType TrackType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackType;
			}
			return PocoInterface?.TrackType;
		}
		set
		{
			GetOrCreatePoco().TrackType = value;
		}
	}

	public virtual ETrackViewMode? TrackViewMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TrackViewMode;
			}
			return PocoInterface?.TrackViewMode;
		}
		set
		{
			GetOrCreatePoco().TrackViewMode = value;
		}
	}

	public virtual float? Range
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Range;
			}
			return PocoInterface?.Range;
		}
		set
		{
			GetOrCreatePoco().Range = value;
		}
	}

	public virtual float? ViewRange
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ViewRange;
			}
			return PocoInterface?.ViewRange;
		}
		set
		{
			GetOrCreatePoco().ViewRange = value;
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
			if (FbInstance != null)
			{
				_ZaxisViewRangeCache = IZaxisViewRange.Create(FbInstance.ZaxisViewRange);
			}
			else
			{
				_ZaxisViewRangeCache = PocoInterface?.ZaxisViewRange;
			}
			return _ZaxisViewRangeCache;
		}
		set
		{
			GetOrCreatePoco().ZaxisViewRange = value;
			_ZaxisViewRangeInited = false;
		}
	}

	public virtual ETrackEffect? Effect
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Effect;
			}
			return PocoInterface?.Effect;
		}
		set
		{
			GetOrCreatePoco().Effect = value;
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
			if (FbInstance != null)
			{
				_EffectOptionCache = ITrackEffectAutoChange.Create(FbInstance.EffectOption);
			}
			else
			{
				_EffectOptionCache = PocoInterface?.EffectOption;
			}
			return _EffectOptionCache;
		}
		set
		{
			GetOrCreatePoco().EffectOption = value;
			_EffectOptionInited = false;
		}
	}

	private ITrackTarget_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITrackTarget 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITrackTarget_SetValue());
	}

	public static ITrackTarget Create(Aki.TDConfigMgr.Quest.Fb.ITrackTarget? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITrackTarget
		{
			FbInstance = instance
		};
	}

	public static ITrackTarget CreateFromSetValue(ITrackTarget_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITrackTarget
		{
			PocoInterface = value
		};
	}

	public ITrackTarget_SetValue ToSetValue()
	{
		return new ITrackTarget_SetValue
		{
			TrackType = TrackType,
			TrackViewMode = TrackViewMode,
			Range = Range,
			ViewRange = ViewRange,
			ZaxisViewRange = ZaxisViewRange,
			Effect = Effect,
			EffectOption = EffectOption
		};
	}
}

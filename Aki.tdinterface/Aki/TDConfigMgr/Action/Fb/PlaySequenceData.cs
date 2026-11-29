using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlaySequenceData : ActionParams
{
	private IPlaySequenceData Instance;

	private List<ISequenceFrameEvent>? _FrameEventsCache;

	private bool _FrameEventsInited;

	private SetBlendAnim? _SeqBlendAnimCache;

	private bool _SeqBlendAnimInited;

	public virtual string Path => Instance.Path;

	public virtual bool? ResetCamera
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.ResetCamera;
		}
	}

	public virtual bool? KeepCamera
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.KeepCamera;
		}
	}

	public virtual bool? PreLoadRenderAssets
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return Instance.PreLoadRenderAssets;
		}
	}

	public virtual List<ISequenceFrameEvent>? FrameEvents
	{
		get
		{
			if (_FrameEventsInited)
			{
				return _FrameEventsCache;
			}
			_FrameEventsInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int frameEventsLength = Instance.FrameEventsLength;
			_FrameEventsCache = new List<ISequenceFrameEvent>(frameEventsLength);
			for (int i = 0; i < frameEventsLength; i++)
			{
				_FrameEventsCache.Add(ISequenceFrameEvent.Create(Instance.FrameEvents(i)));
			}
			return _FrameEventsCache;
		}
	}

	public virtual bool? SaveFinalPos
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.SaveFinalPos;
		}
	}

	public virtual SetBlendAnim? SeqBlendAnim
	{
		get
		{
			if (_SeqBlendAnimInited)
			{
				return _SeqBlendAnimCache;
			}
			_SeqBlendAnimInited = true;
			_SeqBlendAnimCache = SetBlendAnim.Create(Instance.SeqBlendAnim);
			return _SeqBlendAnimCache;
		}
	}

	public static PlaySequenceData Create(IPlaySequenceData? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlaySequenceData
		{
			Instance = instance.Value
		};
	}
}

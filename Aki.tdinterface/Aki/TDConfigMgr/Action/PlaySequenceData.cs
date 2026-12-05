using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlaySequenceData : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlaySequenceData? FbInstance;

	protected PlaySequenceData_SetValue? PocoInterface;

	private List<ISequenceFrameEvent>? _FrameEventsCache;

	private bool _FrameEventsInited;

	private SetBlendAnim _SeqBlendAnimCache;

	private bool _SeqBlendAnimInited;

	public virtual string Path
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Path;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.Path;
		}
		set
		{
			GetOrCreatePoco().Path = value;
		}
	}

	public virtual bool? ResetCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.ResetCamera;
			}
			return PocoInterface?.ResetCamera;
		}
		set
		{
			GetOrCreatePoco().ResetCamera = value;
		}
	}

	public virtual bool? KeepCamera
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepCamera;
			}
			return PocoInterface?.KeepCamera;
		}
		set
		{
			GetOrCreatePoco().KeepCamera = value;
		}
	}

	public virtual bool? PreLoadRenderAssets
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PreLoadRenderAssets;
			}
			return PocoInterface?.PreLoadRenderAssets;
		}
		set
		{
			GetOrCreatePoco().PreLoadRenderAssets = value;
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
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ISequenceFrameEvent> frameEvents = FbInstance.FrameEvents;
				if (frameEvents != null)
				{
					_FrameEventsCache = new List<ISequenceFrameEvent>(frameEvents.Count);
					for (int i = 0; i < frameEvents.Count; i++)
					{
						_FrameEventsCache.Add(ISequenceFrameEvent.Create(frameEvents[i]));
					}
				}
			}
			else
			{
				_FrameEventsCache = PocoInterface?.FrameEvents;
			}
			return _FrameEventsCache;
		}
		set
		{
			GetOrCreatePoco().FrameEvents = value;
			_FrameEventsInited = false;
		}
	}

	public virtual bool? SaveFinalPos
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SaveFinalPos;
			}
			return PocoInterface?.SaveFinalPos;
		}
		set
		{
			GetOrCreatePoco().SaveFinalPos = value;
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
			if (FbInstance != null)
			{
				_SeqBlendAnimCache = SetBlendAnim.Create(FbInstance.SeqBlendAnim);
			}
			else
			{
				_SeqBlendAnimCache = PocoInterface?.SeqBlendAnim;
			}
			return _SeqBlendAnimCache;
		}
		set
		{
			GetOrCreatePoco().SeqBlendAnim = value;
			_SeqBlendAnimInited = false;
		}
	}

	private PlaySequenceData_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlaySequenceData 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlaySequenceData_SetValue());
	}

	public static PlaySequenceData Create(Aki.TDConfigMgr.Action.Fb.PlaySequenceData? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlaySequenceData
		{
			FbInstance = instance
		};
	}

	public static PlaySequenceData CreateFromSetValue(PlaySequenceData_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlaySequenceData
		{
			PocoInterface = value
		};
	}

	public PlaySequenceData_SetValue ToSetValue()
	{
		return new PlaySequenceData_SetValue
		{
			Path = Path,
			ResetCamera = ResetCamera,
			KeepCamera = KeepCamera,
			PreLoadRenderAssets = PreLoadRenderAssets,
			FrameEvents = FrameEvents,
			SaveFinalPos = SaveFinalPos,
			SeqBlendAnim = SeqBlendAnim
		};
	}
}

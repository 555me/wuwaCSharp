using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ShowTalk : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.ShowTalk? FbInstance;

	protected ShowTalk_SetValue? PocoInterface;

	private IShowTalkOutline _TalkOutlineCache;

	private bool _TalkOutlineInited;

	private List<IShowTalkFrameEvent>? _TalkFrameEventsCache;

	private bool _TalkFrameEventsInited;

	private List<List<int>>? _TalkSequenceCache;

	private bool _TalkSequenceInited;

	private Dictionary<int, List<ITalkSequenceTransition>>? _SequenceTransitionsCache;

	private bool _SequenceTransitionsInited;

	private SetBlendAnim _SeqBlendAnimCache;

	private bool _SeqBlendAnimInited;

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

	public virtual List<ITalkItem> TalkItems
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.TalkItems;
			}
			return PocoInterface?.TalkItems;
		}
		set
		{
			GetOrCreatePoco().TalkItems = value;
		}
	}

	public virtual IShowTalkOutline? TalkOutline
	{
		get
		{
			if (_TalkOutlineInited)
			{
				return _TalkOutlineCache;
			}
			_TalkOutlineInited = true;
			if (FbInstance != null)
			{
				_TalkOutlineCache = IShowTalkOutline.Create(FbInstance.TalkOutline);
			}
			else
			{
				_TalkOutlineCache = PocoInterface?.TalkOutline;
			}
			return _TalkOutlineCache;
		}
		set
		{
			GetOrCreatePoco().TalkOutline = value;
			_TalkOutlineInited = false;
		}
	}

	public virtual string? SequenceDataAsset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SequenceDataAsset;
			}
			return PocoInterface?.SequenceDataAsset;
		}
		set
		{
			GetOrCreatePoco().SequenceDataAsset = value;
		}
	}

	public virtual List<IShowTalkFrameEvent>? TalkFrameEvents
	{
		get
		{
			if (_TalkFrameEventsInited)
			{
				return _TalkFrameEventsCache;
			}
			_TalkFrameEventsInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IShowTalkFrameEvent> talkFrameEvents = FbInstance.TalkFrameEvents;
				if (talkFrameEvents != null)
				{
					_TalkFrameEventsCache = new List<IShowTalkFrameEvent>(talkFrameEvents.Count);
					for (int i = 0; i < talkFrameEvents.Count; i++)
					{
						_TalkFrameEventsCache.Add(IShowTalkFrameEvent.Create(talkFrameEvents[i]));
					}
				}
			}
			else
			{
				_TalkFrameEventsCache = PocoInterface?.TalkFrameEvents;
			}
			return _TalkFrameEventsCache;
		}
		set
		{
			GetOrCreatePoco().TalkFrameEvents = value;
			_TalkFrameEventsInited = false;
		}
	}

	public virtual List<List<int>>? TalkSequence
	{
		get
		{
			if (_TalkSequenceInited)
			{
				return _TalkSequenceCache;
			}
			_TalkSequenceInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.IShowTalk_TalkSequenceRow> talkSequence = FbInstance.TalkSequence;
				if (talkSequence != null)
				{
					_TalkSequenceCache = new List<List<int>>(talkSequence.Count);
					for (int i = 0; i < talkSequence.Count; i++)
					{
						List<int> items = talkSequence[i].Items;
						List<int> list = new List<int>(items.Count);
						foreach (int item in items)
						{
							list.Add(item);
						}
						_TalkSequenceCache.Add(list);
					}
				}
			}
			else
			{
				_TalkSequenceCache = PocoInterface?.TalkSequence;
			}
			return _TalkSequenceCache;
		}
		set
		{
			GetOrCreatePoco().TalkSequence = value;
			_TalkSequenceInited = false;
		}
	}

	public virtual List<string>? SequenceNames
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.SequenceNames;
			}
			return PocoInterface?.SequenceNames;
		}
		set
		{
			GetOrCreatePoco().SequenceNames = value;
		}
	}

	public virtual Dictionary<int, List<ITalkSequenceTransition>>? SequenceTransitions
	{
		get
		{
			if (_SequenceTransitionsInited)
			{
				return _SequenceTransitionsCache;
			}
			_SequenceTransitionsInited = true;
			if (FbInstance != null)
			{
				Dictionary<int, List<Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition>> sequenceTransitions = FbInstance.SequenceTransitions;
				if (sequenceTransitions != null)
				{
					_SequenceTransitionsCache = new Dictionary<int, List<ITalkSequenceTransition>>();
					foreach (KeyValuePair<int, List<Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition>> item in sequenceTransitions)
					{
						List<ITalkSequenceTransition> list = new List<ITalkSequenceTransition>();
						foreach (Aki.TDConfigMgr.Action.Fb.ITalkSequenceTransition item2 in item.Value)
						{
							list.Add(ITalkSequenceTransition.Create(item2));
						}
						_SequenceTransitionsCache[item.Key] = list;
					}
				}
			}
			else if (PocoInterface != null)
			{
				_SequenceTransitionsCache = PocoInterface?.SequenceTransitions;
			}
			return _SequenceTransitionsCache;
		}
		set
		{
			GetOrCreatePoco().SequenceTransitions = value;
			_SequenceTransitionsInited = false;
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

	public virtual string? EdSequencePath
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdSequencePath;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdSequencePath = value;
		}
	}

	public virtual IPlotConfig? EdPlotConfig
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPlotConfig;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPlotConfig = value;
		}
	}

	public virtual string? EdPreSeqSavePath
	{
		get
		{
			if (PocoInterface != null)
			{
				return PocoInterface.EdPreSeqSavePath;
			}
			return null;
		}
		set
		{
			GetOrCreatePoco().EdPreSeqSavePath = value;
		}
	}

	private ShowTalk_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ShowTalk 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ShowTalk_SetValue());
	}

	public static ShowTalk Create(Aki.TDConfigMgr.Action.Fb.ShowTalk? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ShowTalk
		{
			FbInstance = instance
		};
	}

	public static ShowTalk CreateFromSetValue(ShowTalk_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ShowTalk
		{
			PocoInterface = value
		};
	}

	public ShowTalk_SetValue ToSetValue()
	{
		return new ShowTalk_SetValue
		{
			ResetCamera = ResetCamera,
			TalkItems = TalkItems,
			TalkOutline = TalkOutline,
			SequenceDataAsset = SequenceDataAsset,
			TalkFrameEvents = TalkFrameEvents,
			TalkSequence = TalkSequence,
			SequenceNames = SequenceNames,
			SequenceTransitions = SequenceTransitions,
			SaveFinalPos = SaveFinalPos,
			SeqBlendAnim = SeqBlendAnim,
			EdSequencePath = EdSequencePath,
			EdPlotConfig = EdPlotConfig,
			EdPreSeqSavePath = EdPreSeqSavePath
		};
	}
}

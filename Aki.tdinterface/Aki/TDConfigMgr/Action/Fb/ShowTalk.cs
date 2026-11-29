using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ShowTalk : ActionParams
{
	private IShowTalk Instance;

	private List<Aki.TDConfigMgr.Action.ITalkItem> _TalkItemsCache;

	private bool _TalkItemsInited;

	private IShowTalkOutline? _TalkOutlineCache;

	private bool _TalkOutlineInited;

	private List<IShowTalkFrameEvent>? _TalkFrameEventsCache;

	private bool _TalkFrameEventsInited;

	private List<IShowTalk_TalkSequenceRow>? _TalkSequenceCache;

	private bool _TalkSequenceInited;

	private List<string>? _SequenceNamesCache;

	private bool _SequenceNamesInited;

	private Dictionary<int, List<ITalkSequenceTransition>>? _SequenceTransitionsCache;

	private bool _SequenceTransitionsInited;

	private SetBlendAnim? _SeqBlendAnimCache;

	private bool _SeqBlendAnimInited;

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

	public virtual List<Aki.TDConfigMgr.Action.ITalkItem> TalkItems
	{
		get
		{
			if (_TalkItemsInited)
			{
				return _TalkItemsCache;
			}
			_TalkItemsInited = true;
			_TalkItemsCache = ActionReadHelper.ReadShowTalk_TalkItems(Instance);
			return _TalkItemsCache;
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
			_TalkOutlineCache = IShowTalkOutline.Create(Instance.TalkOutline);
			return _TalkOutlineCache;
		}
	}

	public virtual string? SequenceDataAsset => Instance.SequenceDataAsset;

	public virtual List<IShowTalkFrameEvent>? TalkFrameEvents
	{
		get
		{
			if (_TalkFrameEventsInited)
			{
				return _TalkFrameEventsCache;
			}
			_TalkFrameEventsInited = true;
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			int talkFrameEventsLength = Instance.TalkFrameEventsLength;
			_TalkFrameEventsCache = new List<IShowTalkFrameEvent>(talkFrameEventsLength);
			for (int i = 0; i < talkFrameEventsLength; i++)
			{
				_TalkFrameEventsCache.Add(IShowTalkFrameEvent.Create(Instance.TalkFrameEvents(i)));
			}
			return _TalkFrameEventsCache;
		}
	}

	public virtual List<IShowTalk_TalkSequenceRow>? TalkSequence
	{
		get
		{
			if (_TalkSequenceInited)
			{
				return _TalkSequenceCache;
			}
			_TalkSequenceInited = true;
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			int talkSequenceLength = Instance.TalkSequenceLength;
			_TalkSequenceCache = new List<IShowTalk_TalkSequenceRow>(talkSequenceLength);
			for (int i = 0; i < talkSequenceLength; i++)
			{
				_TalkSequenceCache.Add(IShowTalk_TalkSequenceRow.Create(Instance.TalkSequence(i)));
			}
			return _TalkSequenceCache;
		}
	}

	public virtual List<string>? SequenceNames
	{
		get
		{
			if (_SequenceNamesInited)
			{
				return _SequenceNamesCache;
			}
			_SequenceNamesInited = true;
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			int sequenceNamesLength = Instance.SequenceNamesLength;
			_SequenceNamesCache = new List<string>(sequenceNamesLength);
			for (int i = 0; i < sequenceNamesLength; i++)
			{
				_SequenceNamesCache.Add(Instance.SequenceNames(i));
			}
			return _SequenceNamesCache;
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
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			_SequenceTransitionsCache = new Dictionary<int, List<ITalkSequenceTransition>>();
			int sequenceTransitionsLength = Instance.SequenceTransitionsLength;
			for (int i = 0; i < sequenceTransitionsLength; i++)
			{
				Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_ITalkSequenceTransitions? record_Int_ITalkSequenceTransitions = Instance.SequenceTransitions(i);
				if (record_Int_ITalkSequenceTransitions.HasValue)
				{
					Aki.UniverseEditor.Interface.Fbs.Action.Record_Int_ITalkSequenceTransitions value = record_Int_ITalkSequenceTransitions.Value;
					int key = value.Key;
					List<ITalkSequenceTransition> list = new List<ITalkSequenceTransition>(value.ValuesLength);
					for (int j = 0; j < value.ValuesLength; j++)
					{
						list.Add(ITalkSequenceTransition.Create(value.Values(j)));
					}
					_SequenceTransitionsCache[key] = list;
				}
			}
			return _SequenceTransitionsCache;
		}
	}

	public virtual bool? SaveFinalPos
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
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

	public virtual string? EdSequencePath => null;

	public virtual Aki.TDConfigMgr.Action.IPlotConfig? EdPlotConfig => null;

	public virtual string? EdPreSeqSavePath => null;

	public static ShowTalk Create(IShowTalk? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ShowTalk
		{
			Instance = instance.Value
		};
	}
}

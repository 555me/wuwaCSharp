using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class PlayLevelSequence : ActionParams
{
	private IPlayLevelSequence Instance;

	private ILoopRange? _LoopRangeCache;

	private bool _LoopRangeInited;

	private Aki.TDConfigMgr.Action.ILevelSequenceTransitionType _IntroCache;

	private bool _IntroInited;

	private Aki.TDConfigMgr.Action.ILevelSequenceTransitionType _OutroCache;

	private bool _OutroInited;

	private IEaseData? _RateEaseCache;

	private bool _RateEaseInited;

	private IFloatingSubtitleLanguageDiff? _PreprocessOperationCache;

	private bool _PreprocessOperationInited;

	public virtual string LevelSequencePath => Instance.LevelSequencePath;

	public virtual bool? IsEnableCenterOffset
	{
		get
		{
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			return Instance.IsEnableCenterOffset;
		}
	}

	public virtual bool? KeepUI
	{
		get
		{
			if ((Instance.NullMask & 2) == 0)
			{
				return null;
			}
			return Instance.KeepUI;
		}
	}

	public virtual string? Mark => Instance.Mark;

	public virtual TPlayMode? PlayMode
	{
		get
		{
			if ((Instance.NullMask & 4) == 0)
			{
				return null;
			}
			return (TPlayMode)Instance.PlayMode;
		}
	}

	public virtual ILoopRange? LoopRange
	{
		get
		{
			if (_LoopRangeInited)
			{
				return _LoopRangeCache;
			}
			_LoopRangeInited = true;
			_LoopRangeCache = ILoopRange.Create(Instance.LoopRange);
			return _LoopRangeCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ILevelSequenceTransitionType Intro
	{
		get
		{
			if (_IntroInited)
			{
				return _IntroCache;
			}
			_IntroInited = true;
			_IntroCache = ActionReadHelper.ReadPlayLevelSequence_Intro(Instance);
			return _IntroCache;
		}
	}

	public virtual Aki.TDConfigMgr.Action.ILevelSequenceTransitionType Outro
	{
		get
		{
			if (_OutroInited)
			{
				return _OutroCache;
			}
			_OutroInited = true;
			_OutroCache = ActionReadHelper.ReadPlayLevelSequence_Outro(Instance);
			return _OutroCache;
		}
	}

	public virtual float? Rate
	{
		get
		{
			if ((Instance.NullMask & 8) == 0)
			{
				return null;
			}
			return Instance.Rate;
		}
	}

	public virtual IEaseData? RateEase
	{
		get
		{
			if (_RateEaseInited)
			{
				return _RateEaseCache;
			}
			_RateEaseInited = true;
			_RateEaseCache = IEaseData.Create(Instance.RateEase);
			return _RateEaseCache;
		}
	}

	public virtual bool? IsPlayOnTeleport
	{
		get
		{
			if ((Instance.NullMask & 0x10) == 0)
			{
				return null;
			}
			return Instance.IsPlayOnTeleport;
		}
	}

	public virtual bool? IsCarryCharacter
	{
		get
		{
			if ((Instance.NullMask & 0x20) == 0)
			{
				return null;
			}
			return Instance.IsCarryCharacter;
		}
	}

	public virtual IFloatingSubtitleLanguageDiff? PreprocessOperation
	{
		get
		{
			if (_PreprocessOperationInited)
			{
				return _PreprocessOperationCache;
			}
			_PreprocessOperationInited = true;
			_PreprocessOperationCache = IFloatingSubtitleLanguageDiff.Create(Instance.PreprocessOperation);
			return _PreprocessOperationCache;
		}
	}

	public static PlayLevelSequence Create(IPlayLevelSequence? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new PlayLevelSequence
		{
			Instance = instance.Value
		};
	}
}

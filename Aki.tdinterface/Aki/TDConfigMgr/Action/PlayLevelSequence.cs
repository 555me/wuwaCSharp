using System;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class PlayLevelSequence : ActionParams
{
	protected new Aki.TDConfigMgr.Action.Fb.PlayLevelSequence? FbInstance;

	protected PlayLevelSequence_SetValue? PocoInterface;

	private ILoopRange _LoopRangeCache;

	private bool _LoopRangeInited;

	private IEaseData _RateEaseCache;

	private bool _RateEaseInited;

	private IFloatingSubtitleLanguageDiff _PreprocessOperationCache;

	private bool _PreprocessOperationInited;

	public virtual string LevelSequencePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.LevelSequencePath;
			}
			if (PocoInterface == null)
			{
				return null;
			}
			return PocoInterface.LevelSequencePath;
		}
		set
		{
			GetOrCreatePoco().LevelSequencePath = value;
		}
	}

	public virtual bool? IsEnableCenterOffset
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsEnableCenterOffset;
			}
			return PocoInterface?.IsEnableCenterOffset;
		}
		set
		{
			GetOrCreatePoco().IsEnableCenterOffset = value;
		}
	}

	public virtual bool? KeepUI
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.KeepUI;
			}
			return PocoInterface?.KeepUI;
		}
		set
		{
			GetOrCreatePoco().KeepUI = value;
		}
	}

	public virtual string? Mark
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Mark;
			}
			return PocoInterface?.Mark;
		}
		set
		{
			GetOrCreatePoco().Mark = value;
		}
	}

	public virtual TPlayMode? PlayMode
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.PlayMode;
			}
			return PocoInterface?.PlayMode;
		}
		set
		{
			GetOrCreatePoco().PlayMode = value;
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
			if (FbInstance != null)
			{
				_LoopRangeCache = ILoopRange.Create(FbInstance.LoopRange);
			}
			else
			{
				_LoopRangeCache = PocoInterface?.LoopRange;
			}
			return _LoopRangeCache;
		}
		set
		{
			GetOrCreatePoco().LoopRange = value;
			_LoopRangeInited = false;
		}
	}

	public virtual ILevelSequenceTransitionType? Intro
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Intro;
			}
			return PocoInterface?.Intro;
		}
		set
		{
			GetOrCreatePoco().Intro = value;
		}
	}

	public virtual ILevelSequenceTransitionType? Outro
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Outro;
			}
			return PocoInterface?.Outro;
		}
		set
		{
			GetOrCreatePoco().Outro = value;
		}
	}

	public virtual float? Rate
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Rate;
			}
			return PocoInterface?.Rate;
		}
		set
		{
			GetOrCreatePoco().Rate = value;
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
			if (FbInstance != null)
			{
				_RateEaseCache = IEaseData.Create(FbInstance.RateEase);
			}
			else
			{
				_RateEaseCache = PocoInterface?.RateEase;
			}
			return _RateEaseCache;
		}
		set
		{
			GetOrCreatePoco().RateEase = value;
			_RateEaseInited = false;
		}
	}

	public virtual bool? IsPlayOnTeleport
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsPlayOnTeleport;
			}
			return PocoInterface?.IsPlayOnTeleport;
		}
		set
		{
			GetOrCreatePoco().IsPlayOnTeleport = value;
		}
	}

	public virtual bool? IsCarryCharacter
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.IsCarryCharacter;
			}
			return PocoInterface?.IsCarryCharacter;
		}
		set
		{
			GetOrCreatePoco().IsCarryCharacter = value;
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
			if (FbInstance != null)
			{
				_PreprocessOperationCache = IFloatingSubtitleLanguageDiff.Create(FbInstance.PreprocessOperation);
			}
			else
			{
				_PreprocessOperationCache = PocoInterface?.PreprocessOperation;
			}
			return _PreprocessOperationCache;
		}
		set
		{
			GetOrCreatePoco().PreprocessOperation = value;
			_PreprocessOperationInited = false;
		}
	}

	private PlayLevelSequence_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("PlayLevelSequence 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new PlayLevelSequence_SetValue());
	}

	public static PlayLevelSequence Create(Aki.TDConfigMgr.Action.Fb.PlayLevelSequence? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new PlayLevelSequence
		{
			FbInstance = instance
		};
	}

	public static PlayLevelSequence CreateFromSetValue(PlayLevelSequence_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new PlayLevelSequence
		{
			PocoInterface = value
		};
	}

	public PlayLevelSequence_SetValue ToSetValue()
	{
		return new PlayLevelSequence_SetValue
		{
			LevelSequencePath = LevelSequencePath,
			IsEnableCenterOffset = IsEnableCenterOffset,
			KeepUI = KeepUI,
			Mark = Mark,
			PlayMode = PlayMode,
			LoopRange = LoopRange,
			Intro = Intro,
			Outro = Outro,
			Rate = Rate,
			RateEase = RateEase,
			IsPlayOnTeleport = IsPlayOnTeleport,
			IsCarryCharacter = IsCarryCharacter,
			PreprocessOperation = PreprocessOperation
		};
	}
}

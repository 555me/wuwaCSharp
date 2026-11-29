using System;
using System.Collections.Generic;
using Aki.TDConfigMgr.Action.Fb;

namespace Aki.TDConfigMgr.Action;

public class ITuningStand : IUiGame
{
	protected new Aki.TDConfigMgr.Action.Fb.ITuningStand? FbInstance;

	protected new ITuningStand_SetValue? PocoInterface;

	private List<ITuningStandBubbleConfig>? _BubbleConfigCache;

	private bool _BubbleConfigInited;

	private ITuningStandGridBoard _BoardConfigCache;

	private bool _BoardConfigInited;

	public override ESimpleGameplayType Type
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.Type;
			}
			if (PocoInterface == null)
			{
				return ESimpleGameplayType.Cipher;
			}
			return PocoInterface.Type;
		}
		set
		{
			GetOrCreatePoco().Type = value;
		}
	}

	public virtual ETuningStandVisualType VisualType
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.VisualType;
			}
			if (PocoInterface == null)
			{
				return ETuningStandVisualType.Tuning;
			}
			return PocoInterface.VisualType;
		}
		set
		{
			GetOrCreatePoco().VisualType = value;
		}
	}

	public virtual List<ITuningStandBubbleConfig>? BubbleConfig
	{
		get
		{
			if (_BubbleConfigInited)
			{
				return _BubbleConfigCache;
			}
			_BubbleConfigInited = true;
			if (FbInstance != null)
			{
				List<Aki.TDConfigMgr.Action.Fb.ITuningStandBubbleConfig> bubbleConfig = FbInstance.BubbleConfig;
				if (bubbleConfig != null)
				{
					_BubbleConfigCache = new List<ITuningStandBubbleConfig>(bubbleConfig.Count);
					for (int i = 0; i < bubbleConfig.Count; i++)
					{
						_BubbleConfigCache.Add(ITuningStandBubbleConfig.Create(bubbleConfig[i]));
					}
				}
			}
			else
			{
				_BubbleConfigCache = PocoInterface?.BubbleConfig;
			}
			return _BubbleConfigCache;
		}
		set
		{
			GetOrCreatePoco().BubbleConfig = value;
			_BubbleConfigInited = false;
		}
	}

	public virtual string? GuidancePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.GuidancePath;
			}
			return PocoInterface?.GuidancePath;
		}
		set
		{
			GetOrCreatePoco().GuidancePath = value;
		}
	}

	public virtual string? MusicScorePath
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.MusicScorePath;
			}
			return PocoInterface?.MusicScorePath;
		}
		set
		{
			GetOrCreatePoco().MusicScorePath = value;
		}
	}

	public virtual string? NoteSequence
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.NoteSequence;
			}
			return PocoInterface?.NoteSequence;
		}
		set
		{
			GetOrCreatePoco().NoteSequence = value;
		}
	}

	public virtual string? CompleteMusic
	{
		get
		{
			if (FbInstance != null)
			{
				return FbInstance.CompleteMusic;
			}
			return PocoInterface?.CompleteMusic;
		}
		set
		{
			GetOrCreatePoco().CompleteMusic = value;
		}
	}

	public virtual ITuningStandGridBoard BoardConfig
	{
		get
		{
			if (_BoardConfigInited)
			{
				return _BoardConfigCache;
			}
			_BoardConfigInited = true;
			if (FbInstance != null)
			{
				_BoardConfigCache = ITuningStandGridBoard.Create(FbInstance.BoardConfig);
			}
			else
			{
				_BoardConfigCache = PocoInterface?.BoardConfig;
			}
			return _BoardConfigCache;
		}
		set
		{
			GetOrCreatePoco().BoardConfig = value;
			_BoardConfigInited = false;
		}
	}

	private ITuningStand_SetValue GetOrCreatePoco()
	{
		if (FbInstance != null)
		{
			throw new InvalidOperationException("ITuningStand 已绑定 FbInstance（Fb-backed 只读），不允许 set 写入 PocoInterface");
		}
		return PocoInterface ?? (PocoInterface = new ITuningStand_SetValue());
	}

	public static ITuningStand Create(Aki.TDConfigMgr.Action.Fb.ITuningStand? instance)
	{
		if (instance == null)
		{
			return null;
		}
		return new ITuningStand
		{
			FbInstance = instance
		};
	}

	public static ITuningStand CreateFromSetValue(ITuningStand_SetValue? value)
	{
		if (value == null)
		{
			return null;
		}
		return new ITuningStand
		{
			PocoInterface = value
		};
	}

	public new ITuningStand_SetValue ToSetValue()
	{
		return new ITuningStand_SetValue
		{
			Type = Type,
			VisualType = VisualType,
			BubbleConfig = BubbleConfig,
			GuidancePath = GuidancePath,
			MusicScorePath = MusicScorePath,
			NoteSequence = NoteSequence,
			CompleteMusic = CompleteMusic,
			BoardConfig = BoardConfig
		};
	}
}

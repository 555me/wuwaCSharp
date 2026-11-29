using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.TDConfigMgr.Action.Fb;

public class ITuningStand : IUiGame
{
	private Aki.UniverseEditor.Interface.Fbs.Action.ITuningStand Instance;

	private List<ITuningStandBubbleConfig>? _BubbleConfigCache;

	private bool _BubbleConfigInited;

	private ITuningStandGridBoard? _BoardConfigCache;

	private bool _BoardConfigInited;

	public override ESimpleGameplayType Type => (ESimpleGameplayType)Instance.Type;

	public virtual ETuningStandVisualType VisualType => (ETuningStandVisualType)Instance.VisualType;

	public virtual List<ITuningStandBubbleConfig>? BubbleConfig
	{
		get
		{
			if (_BubbleConfigInited)
			{
				return _BubbleConfigCache;
			}
			_BubbleConfigInited = true;
			if ((Instance.NullMask & 1) == 0)
			{
				return null;
			}
			int bubbleConfigLength = Instance.BubbleConfigLength;
			_BubbleConfigCache = new List<ITuningStandBubbleConfig>(bubbleConfigLength);
			for (int i = 0; i < bubbleConfigLength; i++)
			{
				_BubbleConfigCache.Add(ITuningStandBubbleConfig.Create(Instance.BubbleConfig(i)));
			}
			return _BubbleConfigCache;
		}
	}

	public virtual string? GuidancePath => Instance.GuidancePath;

	public virtual string? MusicScorePath => Instance.MusicScorePath;

	public virtual string? NoteSequence => Instance.NoteSequence;

	public virtual string? CompleteMusic => Instance.CompleteMusic;

	public virtual ITuningStandGridBoard BoardConfig
	{
		get
		{
			if (_BoardConfigInited)
			{
				return _BoardConfigCache;
			}
			_BoardConfigInited = true;
			_BoardConfigCache = ITuningStandGridBoard.Create(Instance.BoardConfig);
			return _BoardConfigCache;
		}
	}

	public static ITuningStand Create(Aki.UniverseEditor.Interface.Fbs.Action.ITuningStand? instance)
	{
		if (!instance.HasValue)
		{
			return null;
		}
		return new ITuningStand
		{
			Instance = instance.Value
		};
	}
}

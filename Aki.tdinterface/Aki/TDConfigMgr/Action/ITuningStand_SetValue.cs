using System.Collections.Generic;

namespace Aki.TDConfigMgr.Action;

public class ITuningStand_SetValue
{
	public ESimpleGameplayType Type;

	public ETuningStandVisualType VisualType;

	public List<ITuningStandBubbleConfig>? BubbleConfig;

	public string? GuidancePath;

	public string? MusicScorePath;

	public string? NoteSequence;

	public string? CompleteMusic;

	public ITuningStandGridBoard BoardConfig;
}

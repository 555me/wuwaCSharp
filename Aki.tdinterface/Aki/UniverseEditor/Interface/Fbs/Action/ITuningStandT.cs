using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITuningStandT
{
	public ESimpleGameplayType Type { get; set; }

	public ETuningStandVisualType VisualType { get; set; }

	public List<ITuningStandBubbleConfigT> BubbleConfig { get; set; }

	public string GuidancePath { get; set; }

	public string MusicScorePath { get; set; }

	public string NoteSequence { get; set; }

	public string CompleteMusic { get; set; }

	public ITuningStandGridBoardT BoardConfig { get; set; }

	public byte NullMask { get; set; }

	public ITuningStandT()
	{
		Type = ESimpleGameplayType.Cipher;
		VisualType = ETuningStandVisualType.Tuning;
		BubbleConfig = null;
		GuidancePath = null;
		MusicScorePath = null;
		NoteSequence = null;
		CompleteMusic = null;
		BoardConfig = null;
		NullMask = 0;
	}
}

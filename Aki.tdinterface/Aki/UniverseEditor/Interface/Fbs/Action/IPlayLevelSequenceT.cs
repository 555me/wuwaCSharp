namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPlayLevelSequenceT
{
	public string LevelSequencePath { get; set; }

	public bool IsEnableCenterOffset { get; set; }

	public bool KeepUI { get; set; }

	public string Mark { get; set; }

	public TPlayMode PlayMode { get; set; }

	public ILoopRangeT LoopRange { get; set; }

	public TLevelSequenceTransitionUnion Intro { get; set; }

	public TLevelSequenceTransitionUnion Outro { get; set; }

	public float Rate { get; set; }

	public IEaseDataT RateEase { get; set; }

	public bool IsPlayOnTeleport { get; set; }

	public bool IsCarryCharacter { get; set; }

	public IFloatingSubtitleLanguageDiffT PreprocessOperation { get; set; }

	public byte NullMask { get; set; }

	public IPlayLevelSequenceT()
	{
		LevelSequencePath = null;
		IsEnableCenterOffset = false;
		KeepUI = false;
		Mark = null;
		PlayMode = TPlayMode.direct;
		LoopRange = null;
		Intro = null;
		Outro = null;
		Rate = 0f;
		RateEase = null;
		IsPlayOnTeleport = false;
		IsCarryCharacter = false;
		PreprocessOperation = null;
		NullMask = 0;
	}
}

namespace Aki.TDConfigMgr.Action;

public class PlayLevelSequence_SetValue
{
	public string LevelSequencePath;

	public bool? IsEnableCenterOffset;

	public bool? KeepUI;

	public string? Mark;

	public TPlayMode? PlayMode;

	public ILoopRange? LoopRange;

	public ILevelSequenceTransitionType? Intro;

	public ILevelSequenceTransitionType? Outro;

	public float? Rate;

	public IEaseData? RateEase;

	public bool? IsPlayOnTeleport;

	public bool? IsCarryCharacter;

	public IFloatingSubtitleLanguageDiff? PreprocessOperation;
}

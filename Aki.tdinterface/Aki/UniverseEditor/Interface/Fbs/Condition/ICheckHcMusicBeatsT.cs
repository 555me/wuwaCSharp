namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckHcMusicBeatsT
{
	public EMusicEventType Type { get; set; }

	public string BeatType { get; set; }

	public ICheckHcMusicBeatsT()
	{
		Type = EMusicEventType.HcMusicBattle;
		BeatType = null;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckFlForestMusicBeatsT
{
	public EMusicEventType Type { get; set; }

	public string BeatType { get; set; }

	public ICheckFlForestMusicBeatsT()
	{
		Type = EMusicEventType.HcMusicBattle;
		BeatType = null;
	}
}

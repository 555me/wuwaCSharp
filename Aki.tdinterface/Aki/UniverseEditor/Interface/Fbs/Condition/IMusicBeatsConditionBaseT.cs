namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IMusicBeatsConditionBaseT
{
	public EMusicEventType Type { get; set; }

	public IMusicBeatsConditionBaseT()
	{
		Type = EMusicEventType.HcMusicBattle;
	}
}

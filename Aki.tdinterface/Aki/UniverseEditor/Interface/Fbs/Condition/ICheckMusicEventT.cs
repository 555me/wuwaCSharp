namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckMusicEventT
{
	public ECondition Type { get; set; }

	public TMusicConditionUnion MusicEvent { get; set; }

	public ICheckMusicEventT()
	{
		Type = ECondition.CompareVar;
		MusicEvent = null;
	}
}

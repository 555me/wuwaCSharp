namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckRogueStateT
{
	public ECheckSystemStateType Type { get; set; }

	public TRogueStateTypeUnion Config { get; set; }

	public ICheckRogueStateT()
	{
		Type = ECheckSystemStateType.TrackMoonBuilding;
		Config = null;
	}
}

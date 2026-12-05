namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IStalkingGamePlayConfigT
{
	public ESpecialGamePlayConfigType Type { get; set; }

	public IStalkingGamePlayConfigT()
	{
		Type = ESpecialGamePlayConfigType.Stalking;
	}
}

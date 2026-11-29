namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFreezeOnSightGamePlayConfigT
{
	public ESpecialGamePlayConfigType Type { get; set; }

	public IFreezeOnSightGamePlayConfigT()
	{
		Type = ESpecialGamePlayConfigType.Stalking;
	}
}

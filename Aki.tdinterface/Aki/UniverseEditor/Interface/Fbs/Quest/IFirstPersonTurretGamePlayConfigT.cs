namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IFirstPersonTurretGamePlayConfigT
{
	public ESpecialGamePlayConfigType Type { get; set; }

	public IFirstPersonTurretGamePlayConfigT()
	{
		Type = ESpecialGamePlayConfigType.Stalking;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ISpecialGamePlayConfigT
{
	public ESpecialGamePlayConfigType Type { get; set; }

	public ISpecialGamePlayConfigT()
	{
		Type = ESpecialGamePlayConfigType.Stalking;
	}
}

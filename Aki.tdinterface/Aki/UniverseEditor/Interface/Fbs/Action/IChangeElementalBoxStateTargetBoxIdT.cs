namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeElementalBoxStateTargetBoxIdT
{
	public EChangeElementalBoxStateTargetType Type { get; set; }

	public int TargetBoxId { get; set; }

	public IChangeElementalBoxStateTargetBoxIdT()
	{
		Type = EChangeElementalBoxStateTargetType.Player;
		TargetBoxId = 0;
	}
}

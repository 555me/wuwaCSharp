namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeElementalBoxStatePlayerTargetT
{
	public EChangeElementalBoxStateTargetType Type { get; set; }

	public IChangeElementalBoxStatePlayerTargetT()
	{
		Type = EChangeElementalBoxStateTargetType.Player;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeElementalBoxStateTargetT
{
	public EChangeElementalBoxStateTargetType Type { get; set; }

	public IChangeElementalBoxStateTargetT()
	{
		Type = EChangeElementalBoxStateTargetType.Player;
	}
}

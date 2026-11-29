namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITargetLevelEntityT
{
	public ETargetType Type { get; set; }

	public int Id { get; set; }

	public ITargetLevelEntityT()
	{
		Type = ETargetType.Player;
		Id = 0;
	}
}

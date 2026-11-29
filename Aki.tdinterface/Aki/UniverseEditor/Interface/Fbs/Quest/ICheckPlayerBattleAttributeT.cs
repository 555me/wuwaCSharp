namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ICheckPlayerBattleAttributeT
{
	public ETargetBattleAttribute Type { get; set; }

	public IHealthAttributeToTargetT Option { get; set; }

	public ICheckPlayerBattleAttributeT()
	{
		Type = ETargetBattleAttribute.Player;
		Option = null;
	}
}

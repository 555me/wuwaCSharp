namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class ITargetBattleAttributeT
{
	public ETargetBattleAttribute Type { get; set; }

	public ITargetBattleAttributeT()
	{
		Type = ETargetBattleAttribute.Player;
	}
}

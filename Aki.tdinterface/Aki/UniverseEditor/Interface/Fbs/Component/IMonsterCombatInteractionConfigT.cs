namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterCombatInteractionConfigT
{
	public EMonsterCombatInteractionType Type { get; set; }

	public IMonsterCombatInteractionConfigT()
	{
		Type = EMonsterCombatInteractionType.WaterBoxStagnation;
	}
}

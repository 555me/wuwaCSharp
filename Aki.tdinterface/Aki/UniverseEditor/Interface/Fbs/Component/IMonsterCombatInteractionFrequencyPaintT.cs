namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterCombatInteractionFrequencyPaintT
{
	public EMonsterCombatInteractionType Type { get; set; }

	public int FrequencyPaintTableId { get; set; }

	public IMonsterCombatInteractionFrequencyPaintT()
	{
		Type = EMonsterCombatInteractionType.WaterBoxStagnation;
		FrequencyPaintTableId = 0;
	}
}

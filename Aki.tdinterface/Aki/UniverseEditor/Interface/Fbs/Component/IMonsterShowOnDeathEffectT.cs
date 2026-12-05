namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IMonsterShowOnDeathEffectT
{
	public EMonsterShowOnDeathType Type { get; set; }

	public int EffectId { get; set; }

	public IMonsterShowOnDeathEffectT()
	{
		Type = EMonsterShowOnDeathType.Effect;
		EffectId = 0;
	}
}

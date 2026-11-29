namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IMonsterTagDeathEffectDataT
{
	public string Tag { get; set; }

	public IEffectConfigMonsterDeathT EffectConfig { get; set; }

	public IMonsterTagDeathEffectDataT()
	{
		Tag = null;
		EffectConfig = null;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Entity;

public class IEffectConfigMonsterDeathT
{
	public EEffectConfigType Type { get; set; }

	public string ParticleEffect { get; set; }

	public string MaterialEffect { get; set; }

	public EMonsterDeathEffectEndRule EndRule { get; set; }

	public byte NullMask { get; set; }

	public IEffectConfigMonsterDeathT()
	{
		Type = EEffectConfigType.Death;
		ParticleEffect = null;
		MaterialEffect = null;
		EndRule = EMonsterDeathEffectEndRule.Any;
		NullMask = 0;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFanEffectConfigT
{
	public string EffectPath { get; set; }

	public float DefaultEffectLength { get; set; }

	public string HitEffectPath { get; set; }

	public IFanEffectConfigT()
	{
		EffectPath = null;
		DefaultEffectLength = 0f;
		HitEffectPath = null;
	}
}

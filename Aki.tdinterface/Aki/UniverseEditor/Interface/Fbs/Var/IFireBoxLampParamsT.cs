namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFireBoxLampParamsT
{
	public EParamsPreset Type { get; set; }

	public float RangeRadius { get; set; }

	public IFireBoxLampParamsT()
	{
		Type = EParamsPreset.Decal;
		RangeRadius = 0f;
	}
}

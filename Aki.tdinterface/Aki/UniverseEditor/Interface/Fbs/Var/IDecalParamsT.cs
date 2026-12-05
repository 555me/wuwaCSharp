namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IDecalParamsT
{
	public EParamsPreset Type { get; set; }

	public float SpreadRadius { get; set; }

	public float SpreadTime { get; set; }

	public IDecalParamsT()
	{
		Type = EParamsPreset.Decal;
		SpreadRadius = 0f;
		SpreadTime = 0f;
	}
}

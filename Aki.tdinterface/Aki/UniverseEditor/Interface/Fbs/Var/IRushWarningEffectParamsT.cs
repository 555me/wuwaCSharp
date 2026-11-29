namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IRushWarningEffectParamsT
{
	public EParamsPreset Type { get; set; }

	public int Length { get; set; }

	public int Width { get; set; }

	public float Time { get; set; }

	public IRushWarningEffectParamsT()
	{
		Type = EParamsPreset.Decal;
		Length = 0;
		Width = 0;
		Time = 0f;
	}
}

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IParamsPresetT
{
	public EParamsPreset Type { get; set; }

	public IParamsPresetT()
	{
		Type = EParamsPreset.Decal;
	}
}

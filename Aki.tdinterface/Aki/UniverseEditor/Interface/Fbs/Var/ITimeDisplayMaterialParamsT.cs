namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ITimeDisplayMaterialParamsT
{
	public EParamsPreset Type { get; set; }

	public TTimeDisplayParamsUnion TimeDisplayParams { get; set; }

	public ITimeDisplayMaterialParamsT()
	{
		Type = EParamsPreset.Decal;
		TimeDisplayParams = null;
	}
}

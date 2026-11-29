namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IFishParamsT
{
	public EParamsPreset Type { get; set; }

	public TFishStateUnion State { get; set; }

	public IFishParamsT()
	{
		Type = EParamsPreset.Decal;
		State = null;
	}
}

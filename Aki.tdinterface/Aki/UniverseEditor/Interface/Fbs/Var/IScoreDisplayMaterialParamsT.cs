namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IScoreDisplayMaterialParamsT
{
	public EParamsPreset Type { get; set; }

	public IScoreDisplayParamsVarT ScoreDisplayParams { get; set; }

	public IScoreDisplayMaterialParamsT()
	{
		Type = EParamsPreset.Decal;
		ScoreDisplayParams = null;
	}
}

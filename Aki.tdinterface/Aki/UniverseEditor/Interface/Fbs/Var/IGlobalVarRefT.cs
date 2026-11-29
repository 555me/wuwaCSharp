namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IGlobalVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public string Keyword { get; set; }

	public IGlobalVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
		Keyword = null;
	}
}

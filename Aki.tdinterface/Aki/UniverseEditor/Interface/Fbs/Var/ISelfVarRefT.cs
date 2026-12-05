namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISelfVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public string Name { get; set; }

	public ISelfVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
		Name = null;
	}
}

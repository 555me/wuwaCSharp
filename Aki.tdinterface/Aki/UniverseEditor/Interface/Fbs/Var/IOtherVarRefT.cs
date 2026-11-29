namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IOtherVarRefT
{
	public EVar Type { get; set; }

	public EVarRefSource Source { get; set; }

	public ERefType RefType { get; set; }

	public int RefId { get; set; }

	public string Name { get; set; }

	public IOtherVarRefT()
	{
		Type = EVar.Boolean;
		Source = EVarRefSource.Constant;
		RefType = ERefType.Entity;
		RefId = 0;
		Name = null;
	}
}

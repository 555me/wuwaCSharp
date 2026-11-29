namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISystemVarBaseT
{
	public ESystemVarName Type { get; set; }

	public ISystemVarBaseT()
	{
		Type = ESystemVarName.CommonHotFixVar;
	}
}

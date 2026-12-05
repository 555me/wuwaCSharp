using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Gm;

public class ISetVarT
{
	public EGmCommand Type { get; set; }

	public EVarRefSource Source { get; set; }

	public string VarName { get; set; }

	public string VarValue { get; set; }

	public EVar VarTypeParam { get; set; }

	public ERefType TargetRefType { get; set; }

	public int TargetRefId { get; set; }

	public ISetVarT()
	{
		Type = EGmCommand.SkipToLevelPlayNode;
		Source = EVarRefSource.Constant;
		VarName = null;
		VarValue = null;
		VarTypeParam = EVar.Boolean;
		TargetRefType = ERefType.Entity;
		TargetRefId = 0;
	}
}

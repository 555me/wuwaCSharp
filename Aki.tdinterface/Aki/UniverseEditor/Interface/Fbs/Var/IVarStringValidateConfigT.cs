using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarStringValidateConfigT
{
	public EVar Type { get; set; }

	public List<string> ValidList { get; set; }

	public byte NullMask { get; set; }

	public IVarStringValidateConfigT()
	{
		Type = EVar.Boolean;
		ValidList = null;
		NullMask = 0;
	}
}

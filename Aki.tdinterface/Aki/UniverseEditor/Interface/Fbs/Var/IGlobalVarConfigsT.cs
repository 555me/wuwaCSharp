using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IGlobalVarConfigsT
{
	public List<IVarDefineT> Vars { get; set; }

	public IGlobalVarConfigsT()
	{
		Vars = null;
	}
}

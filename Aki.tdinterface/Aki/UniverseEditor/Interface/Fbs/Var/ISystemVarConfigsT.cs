using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class ISystemVarConfigsT
{
	public List<Record_ESystemModuleName_ISystemVarDefinesT> Vars { get; set; }

	public ISystemVarConfigsT()
	{
		Vars = null;
	}
}

using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class Record_ESystemModuleName_ISystemVarDefinesT
{
	public ESystemModuleName Key { get; set; }

	public List<ISystemVarDefineT> Values { get; set; }

	public Record_ESystemModuleName_ISystemVarDefinesT()
	{
		Key = ESystemModuleName.Common;
		Values = null;
	}
}

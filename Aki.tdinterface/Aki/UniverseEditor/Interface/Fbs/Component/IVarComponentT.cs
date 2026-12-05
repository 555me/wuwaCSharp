using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IVarComponentT
{
	public bool Disabled { get; set; }

	public List<IVarDefineT> Vars { get; set; }

	public byte NullMask { get; set; }

	public IVarComponentT()
	{
		Disabled = false;
		Vars = null;
		NullMask = 0;
	}
}

using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarIntValidateConfigT
{
	public EVar Type { get; set; }

	public List<int> ValidList { get; set; }

	public int MinValue { get; set; }

	public int MaxValue { get; set; }

	public byte NullMask { get; set; }

	public IVarIntValidateConfigT()
	{
		Type = EVar.Boolean;
		ValidList = null;
		MinValue = 0;
		MaxValue = 0;
		NullMask = 0;
	}
}

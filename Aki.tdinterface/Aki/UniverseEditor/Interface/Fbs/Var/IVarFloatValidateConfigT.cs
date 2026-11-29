using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public class IVarFloatValidateConfigT
{
	public EVar Type { get; set; }

	public List<float> ValidList { get; set; }

	public float MinValue { get; set; }

	public float MaxValue { get; set; }

	public byte NullMask { get; set; }

	public IVarFloatValidateConfigT()
	{
		Type = EVar.Boolean;
		ValidList = null;
		MinValue = 0f;
		MaxValue = 0f;
		NullMask = 0;
	}
}

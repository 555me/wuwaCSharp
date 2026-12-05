using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Action;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICalculateComponentT
{
	public bool Disabled { get; set; }

	public List<INumberVarT> Vars { get; set; }

	public List<IFunctionT> Functions { get; set; }

	public byte NullMask { get; set; }

	public ICalculateComponentT()
	{
		Disabled = false;
		Vars = null;
		Functions = null;
		NullMask = 0;
	}
}

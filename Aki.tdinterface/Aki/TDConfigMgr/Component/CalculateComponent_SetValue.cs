using System.Collections.Generic;
using Aki.TDConfigMgr.Action;

namespace Aki.TDConfigMgr.Component;

public class CalculateComponent_SetValue
{
	public bool? Disabled;

	public bool? EdIsLocked;

	public List<INumberVar> Vars;

	public List<IFunction> Functions;
}

using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICheckFlowLookAtT
{
	public EOverrideLookAtType Type { get; set; }

	public List<ICheckFlowLookAtConfigT> CheckFlowLookAtConfigs { get; set; }

	public ICheckFlowLookAtT()
	{
		Type = EOverrideLookAtType.CheckFlowLookAt;
		CheckFlowLookAtConfigs = null;
	}
}

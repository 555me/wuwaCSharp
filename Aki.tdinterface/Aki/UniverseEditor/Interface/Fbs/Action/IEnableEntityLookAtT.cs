using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEnableEntityLookAtT
{
	public string Key { get; set; }

	public TDefaultLookAtTypeUnion DefaultLookAtType { get; set; }

	public ICheckFlowLookAtT OverrideLookAtType { get; set; }

	public List<int> EntityIds { get; set; }

	public IEnableEntityLookAtT()
	{
		Key = null;
		DefaultLookAtType = null;
		OverrideLookAtType = null;
		EntityIds = null;
	}
}

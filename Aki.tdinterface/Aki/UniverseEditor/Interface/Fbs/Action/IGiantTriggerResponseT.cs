using System.Collections.Generic;
using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IGiantTriggerResponseT
{
	public List<TGiantResponseFunctionUnion> ResponseFunctions { get; set; }

	public IGiantTriggerResponseT()
	{
		ResponseFunctions = null;
	}
}

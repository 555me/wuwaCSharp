using System.Collections.Generic;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveSendScConfigT
{
	public ELiveScOperationType Type { get; set; }

	public List<ILiveScConfigT> ScList { get; set; }

	public ILiveSendScConfigT()
	{
		Type = ELiveScOperationType.Send;
		ScList = null;
	}
}

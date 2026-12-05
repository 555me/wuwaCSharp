using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbSendSystemEventT
{
	public TBvbEventDataUnion EventData { get; set; }

	public IBvbSendSystemEventT()
	{
		EventData = null;
	}
}

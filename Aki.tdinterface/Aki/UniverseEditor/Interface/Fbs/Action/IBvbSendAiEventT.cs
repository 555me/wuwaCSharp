using Aki.UniverseEditor.Interface.Fbs.Common;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IBvbSendAiEventT
{
	public TBvbEventDataUnion EventData { get; set; }

	public IBvbSendAiEventT()
	{
		EventData = null;
	}
}

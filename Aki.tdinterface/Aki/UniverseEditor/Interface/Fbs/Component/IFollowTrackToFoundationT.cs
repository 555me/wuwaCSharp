using Aki.UniverseEditor.Interface.Fbs.Var;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowTrackToFoundationT
{
	public EFollowTrackEndType Type { get; set; }

	public int FoundationId { get; set; }

	public IVectorInfoT FinalOffset { get; set; }

	public IFollowTrackToFoundationT()
	{
		Type = EFollowTrackEndType.ToStart;
		FoundationId = 0;
		FinalOffset = null;
	}
}

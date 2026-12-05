namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISlideRailStartT
{
	public int RailEntityId { get; set; }

	public string SlidePerformDaPath { get; set; }

	public ISlideRailFollowConfigT SlideRailFollowConfig { get; set; }

	public ISlideRailRTPCParamsT RTPCParams { get; set; }

	public ISlideRailStartT()
	{
		RailEntityId = 0;
		SlidePerformDaPath = null;
		SlideRailFollowConfig = null;
		RTPCParams = null;
	}
}

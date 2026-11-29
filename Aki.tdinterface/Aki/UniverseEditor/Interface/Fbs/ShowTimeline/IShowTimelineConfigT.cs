namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public class IShowTimelineConfigT
{
	public string Id { get; set; }

	public string Name { get; set; }

	public IShowTimelineTrackT Track { get; set; }

	public IShowTimelineConfigT()
	{
		Id = null;
		Name = null;
		Track = null;
	}
}

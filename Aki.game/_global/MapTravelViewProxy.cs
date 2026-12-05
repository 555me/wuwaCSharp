public class MapTravelViewProxy : IMapTravelViewProxy
{
	public IMapTravelSubViewInterface UiProxy { get; set; }

	public EMapTravelSubType Type { get; set; }

	public string SpineSkinName { get; set; }
}

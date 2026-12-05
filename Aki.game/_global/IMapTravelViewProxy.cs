public interface IMapTravelViewProxy
{
	IMapTravelSubViewInterface UiProxy { get; set; }

	EMapTravelSubType Type { get; set; }

	string SpineSkinName { get; set; }
}

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IHonamiStoryCustomLoadingT
{
	public ESpecialCustomLoadingType Type { get; set; }

	public int LoadingId { get; set; }

	public IHonamiStoryCustomLoadingT()
	{
		Type = ESpecialCustomLoadingType.HonamiStory;
		LoadingId = 0;
	}
}

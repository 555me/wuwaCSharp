namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ISpecialCustomLoadingOptionT
{
	public ESpecialCustomLoadingType Type { get; set; }

	public ISpecialCustomLoadingOptionT()
	{
		Type = ESpecialCustomLoadingType.HonamiStory;
	}
}

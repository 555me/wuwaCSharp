namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ICheckIsSpecialWeatherUnlockedT
{
	public ECondition Type { get; set; }

	public bool IsUnlocked { get; set; }

	public int SpecialWeather { get; set; }

	public ICheckIsSpecialWeatherUnlockedT()
	{
		Type = ECondition.CompareVar;
		IsUnlocked = false;
		SpecialWeather = 0;
	}
}

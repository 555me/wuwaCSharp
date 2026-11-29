namespace CSharpScript.Game.Module.Weather;

public class WeatherDefines
{
	public enum EWeatherType
	{
		None,
		Sunny,
		Cloudy,
		Rainy,
		ThunderRain,
		Snowy
	}

	public const int REFRESH_WEATHER_TIMER_INTERVAL = 1000;
}

using System;

namespace Aki.Game.Module.AberrantWeather;

public static class AberrantWeatherDefine
{
	public const int InvalidWeatherId = -1;

	public const string SeasonMpcParameter = "SeasonProgress_4.0";

	public const string SeasonAudioStateGroup = "game_scene_4_0_weather";

	public static string GetSeasonAudioState(int seasonId)
	{
		return seasonId switch
		{
			0 => "dry", 
			1 => "wet", 
			2 => "storm", 
			_ => throw new InvalidOperationException($"季节 {seasonId} 未绑定音频 State。"), 
		};
	}
}

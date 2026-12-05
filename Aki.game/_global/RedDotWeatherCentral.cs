using System;
using CSharpScript.Game.Common.Event;
using CSharpScript.Game.Module.Weather;

public class RedDotWeatherCentral : RedDotBase
{
	protected override ERedDotName? OnGetParentName()
	{
		return ERedDotName.FunctionMap;
	}

	protected override void AddCheckEvent()
	{
		EventSystem.Instance.Add(EEventName.OnWeatherCentralRedDotUpdate, (Action)EventCheck);
	}

	protected override void RemoveCheckEvent()
	{
		EventSystem.Instance.Remove(EEventName.OnWeatherCentralRedDotUpdate, (Action)EventCheck);
	}

	protected override bool OnCheck(int uId = 0)
	{
		return WeatherModel.Instance.HasAnyNewWeather();
	}
}

using System;
using Aki.Config;
using Aki.Protocol;

public sealed class DiceGameWeatherDataComponent : DiceGameEntityDataComponent
{
	internal int Current { get; private set; }

	internal override string GetIcon()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable weather = DiceGameConfig.Instance.GetWeather(ConfId);
		object obj;
		if (!weather.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
			obj = valueOrDefault.Icon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	internal override string GetEntryScoreIcon()
	{
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		Nullable weather = DiceGameConfig.Instance.GetWeather(ConfId);
		object obj;
		if (!weather.HasValue)
		{
			obj = null;
		}
		else
		{
			DiceGameWeather valueOrDefault = weather.GetValueOrDefault();
			obj = valueOrDefault.CollectIcon;
		}
		if (obj == null)
		{
			obj = string.Empty;
		}
		return (string)obj;
	}

	internal override void Refresh(DiceGameMatchUnit entityData)
	{
		base.Refresh(entityData);
		DiceGameWeatherUnitInfo weatherInfo = entityData.WeatherInfo;
		Current = ((weatherInfo != null) ? weatherInfo.Current : 0);
	}

	internal void UpdateCurrent(int current)
	{
		Current = current;
	}

	internal int GetWeatherId()
	{
		return ConfId;
	}

	protected override void OnEnd()
	{
		Current = 0;
		base.OnEnd();
	}
}

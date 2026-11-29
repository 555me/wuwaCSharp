using System;
using Aki.Config;

public class PhotoWeatherData
{
	public int WeatherId;

	private readonly Nullable Config;

	public bool IsDefault => !Config.HasValue;

	public int PhotoWeatherType
	{
		get
		{
			//IL_0011: Unknown result type (might be due to invalid IL or missing references)
			//IL_0016: Unknown result type (might be due to invalid IL or missing references)
			ref readonly Nullable config = ref Config;
			if (!config.HasValue)
			{
				return 0;
			}
			PhotoWeather valueOrDefault = config.GetValueOrDefault();
			return valueOrDefault.Id;
		}
	}

	public string Icon
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref readonly Nullable config = ref Config;
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhotoWeather valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Icon;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public string Name
	{
		get
		{
			//IL_0012: Unknown result type (might be due to invalid IL or missing references)
			//IL_0017: Unknown result type (might be due to invalid IL or missing references)
			ref readonly Nullable config = ref Config;
			object obj;
			if (!config.HasValue)
			{
				obj = null;
			}
			else
			{
				PhotoWeather valueOrDefault = config.GetValueOrDefault();
				obj = valueOrDefault.Name;
			}
			if (obj == null)
			{
				obj = "";
			}
			return (string)obj;
		}
	}

	public PhotoWeatherData()
	{
	}

	public PhotoWeatherData(int weatherId, PhotoWeather config)
	{
		//IL_000e: Unknown result type (might be due to invalid IL or missing references)
		WeatherId = weatherId;
		Config = config;
	}
}

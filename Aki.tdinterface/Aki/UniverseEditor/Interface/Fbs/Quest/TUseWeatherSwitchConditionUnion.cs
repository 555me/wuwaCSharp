using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class TUseWeatherSwitchConditionUnion
{
	public TUseWeatherSwitchCondition Type { get; set; }

	public object Value { get; set; }

	public TUseWeatherSwitchConditionUnion()
	{
		Type = TUseWeatherSwitchCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUseWeatherSwitchConditionAnyWeatherT AsIUseWeatherSwitchConditionAnyWeather()
	{
		return As<IUseWeatherSwitchConditionAnyWeatherT>();
	}

	public static TUseWeatherSwitchConditionUnion FromIUseWeatherSwitchConditionAnyWeather(IUseWeatherSwitchConditionAnyWeatherT _iuseweatherswitchconditionanyweather)
	{
		return new TUseWeatherSwitchConditionUnion
		{
			Type = TUseWeatherSwitchCondition.IUseWeatherSwitchConditionAnyWeather,
			Value = _iuseweatherswitchconditionanyweather
		};
	}

	public IUseWeatherSwitchConditionSpecifiedWeatherT AsIUseWeatherSwitchConditionSpecifiedWeather()
	{
		return As<IUseWeatherSwitchConditionSpecifiedWeatherT>();
	}

	public static TUseWeatherSwitchConditionUnion FromIUseWeatherSwitchConditionSpecifiedWeather(IUseWeatherSwitchConditionSpecifiedWeatherT _iuseweatherswitchconditionspecifiedweather)
	{
		return new TUseWeatherSwitchConditionUnion
		{
			Type = TUseWeatherSwitchCondition.IUseWeatherSwitchConditionSpecifiedWeather,
			Value = _iuseweatherswitchconditionspecifiedweather
		};
	}

	public static int Pack(FlatBufferBuilder builder, TUseWeatherSwitchConditionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TUseWeatherSwitchCondition.IUseWeatherSwitchConditionAnyWeather => IUseWeatherSwitchConditionAnyWeather.Pack(builder, _o.AsIUseWeatherSwitchConditionAnyWeather()).Value, 
			TUseWeatherSwitchCondition.IUseWeatherSwitchConditionSpecifiedWeather => IUseWeatherSwitchConditionSpecifiedWeather.Pack(builder, _o.AsIUseWeatherSwitchConditionSpecifiedWeather()).Value, 
			_ => 0, 
		};
	}
}

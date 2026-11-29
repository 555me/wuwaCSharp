using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public class IUseWeatherSwitchConditionBase_UnionUnion
{
	public IUseWeatherSwitchConditionBase_Union Type { get; set; }

	public object Value { get; set; }

	public IUseWeatherSwitchConditionBase_UnionUnion()
	{
		Type = IUseWeatherSwitchConditionBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IUseWeatherSwitchConditionBaseT AsIUseWeatherSwitchConditionBase()
	{
		return As<IUseWeatherSwitchConditionBaseT>();
	}

	public static IUseWeatherSwitchConditionBase_UnionUnion FromIUseWeatherSwitchConditionBase(IUseWeatherSwitchConditionBaseT _iuseweatherswitchconditionbase)
	{
		return new IUseWeatherSwitchConditionBase_UnionUnion
		{
			Type = IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionBase,
			Value = _iuseweatherswitchconditionbase
		};
	}

	public IUseWeatherSwitchConditionSpecifiedWeatherT AsIUseWeatherSwitchConditionSpecifiedWeather()
	{
		return As<IUseWeatherSwitchConditionSpecifiedWeatherT>();
	}

	public static IUseWeatherSwitchConditionBase_UnionUnion FromIUseWeatherSwitchConditionSpecifiedWeather(IUseWeatherSwitchConditionSpecifiedWeatherT _iuseweatherswitchconditionspecifiedweather)
	{
		return new IUseWeatherSwitchConditionBase_UnionUnion
		{
			Type = IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionSpecifiedWeather,
			Value = _iuseweatherswitchconditionspecifiedweather
		};
	}

	public IUseWeatherSwitchConditionAnyWeatherT AsIUseWeatherSwitchConditionAnyWeather()
	{
		return As<IUseWeatherSwitchConditionAnyWeatherT>();
	}

	public static IUseWeatherSwitchConditionBase_UnionUnion FromIUseWeatherSwitchConditionAnyWeather(IUseWeatherSwitchConditionAnyWeatherT _iuseweatherswitchconditionanyweather)
	{
		return new IUseWeatherSwitchConditionBase_UnionUnion
		{
			Type = IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionAnyWeather,
			Value = _iuseweatherswitchconditionanyweather
		};
	}

	public static int Pack(FlatBufferBuilder builder, IUseWeatherSwitchConditionBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionBase => IUseWeatherSwitchConditionBase.Pack(builder, _o.AsIUseWeatherSwitchConditionBase()).Value, 
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionSpecifiedWeather => IUseWeatherSwitchConditionSpecifiedWeather.Pack(builder, _o.AsIUseWeatherSwitchConditionSpecifiedWeather()).Value, 
			IUseWeatherSwitchConditionBase_Union.IUseWeatherSwitchConditionAnyWeather => IUseWeatherSwitchConditionAnyWeather.Pack(builder, _o.AsIUseWeatherSwitchConditionAnyWeather()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TVisibleConditionUnion
{
	public TVisibleCondition Type { get; set; }

	public object Value { get; set; }

	public TVisibleConditionUnion()
	{
		Type = TVisibleCondition.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IClockT AsIClock()
	{
		return As<IClockT>();
	}

	public static TVisibleConditionUnion FromIClock(IClockT _iclock)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.IClock,
			Value = _iclock
		};
	}

	public ICompareVarT AsICompareVar()
	{
		return As<ICompareVarT>();
	}

	public static TVisibleConditionUnion FromICompareVar(ICompareVarT _icomparevar)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.ICompareVar,
			Value = _icomparevar
		};
	}

	public IPreChildQuestT AsIPreChildQuest()
	{
		return As<IPreChildQuestT>();
	}

	public static TVisibleConditionUnion FromIPreChildQuest(IPreChildQuestT _iprechildquest)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.IPreChildQuest,
			Value = _iprechildquest
		};
	}

	public IPreQuestT AsIPreQuest()
	{
		return As<IPreQuestT>();
	}

	public static TVisibleConditionUnion FromIPreQuest(IPreQuestT _iprequest)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.IPreQuest,
			Value = _iprequest
		};
	}

	public ISeasonAndWeatherT AsISeasonAndWeather()
	{
		return As<ISeasonAndWeatherT>();
	}

	public static TVisibleConditionUnion FromISeasonAndWeather(ISeasonAndWeatherT _iseasonandweather)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.ISeasonAndWeather,
			Value = _iseasonandweather
		};
	}

	public ITargetEntityInvisibleT AsITargetEntityInvisible()
	{
		return As<ITargetEntityInvisibleT>();
	}

	public static TVisibleConditionUnion FromITargetEntityInvisible(ITargetEntityInvisibleT _itargetentityinvisible)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.ITargetEntityInvisible,
			Value = _itargetentityinvisible
		};
	}

	public ITimePeriodT AsITimePeriod()
	{
		return As<ITimePeriodT>();
	}

	public static TVisibleConditionUnion FromITimePeriod(ITimePeriodT _itimeperiod)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.ITimePeriod,
			Value = _itimeperiod
		};
	}

	public IWeatherT AsIWeather()
	{
		return As<IWeatherT>();
	}

	public static TVisibleConditionUnion FromIWeather(IWeatherT _iweather)
	{
		return new TVisibleConditionUnion
		{
			Type = TVisibleCondition.IWeather,
			Value = _iweather
		};
	}

	public static int Pack(FlatBufferBuilder builder, TVisibleConditionUnion _o)
	{
		//IL_0038: Unknown result type (might be due to invalid IL or missing references)
		//IL_004a: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TVisibleCondition.IClock => IClock.Pack(builder, _o.AsIClock()).Value, 
			TVisibleCondition.ICompareVar => ICompareVar.Pack(builder, _o.AsICompareVar()).Value, 
			TVisibleCondition.IPreChildQuest => IPreChildQuest.Pack(builder, _o.AsIPreChildQuest()).Value, 
			TVisibleCondition.IPreQuest => IPreQuest.Pack(builder, _o.AsIPreQuest()).Value, 
			TVisibleCondition.ISeasonAndWeather => ISeasonAndWeather.Pack(builder, _o.AsISeasonAndWeather()).Value, 
			TVisibleCondition.ITargetEntityInvisible => ITargetEntityInvisible.Pack(builder, _o.AsITargetEntityInvisible()).Value, 
			TVisibleCondition.ITimePeriod => ITimePeriod.Pack(builder, _o.AsITimePeriod()).Value, 
			TVisibleCondition.IWeather => IWeather.Pack(builder, _o.AsIWeather()).Value, 
			_ => 0, 
		};
	}
}

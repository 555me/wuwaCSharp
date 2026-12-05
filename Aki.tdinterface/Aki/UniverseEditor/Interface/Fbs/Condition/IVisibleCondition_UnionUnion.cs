using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IVisibleCondition_UnionUnion
{
	public IVisibleCondition_Union Type { get; set; }

	public object Value { get; set; }

	public IVisibleCondition_UnionUnion()
	{
		Type = IVisibleCondition_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IVisibleConditionT AsIVisibleCondition()
	{
		return As<IVisibleConditionT>();
	}

	public static IVisibleCondition_UnionUnion FromIVisibleCondition(IVisibleConditionT _ivisiblecondition)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.IVisibleCondition,
			Value = _ivisiblecondition
		};
	}

	public IWeatherT AsIWeather()
	{
		return As<IWeatherT>();
	}

	public static IVisibleCondition_UnionUnion FromIWeather(IWeatherT _iweather)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.IWeather,
			Value = _iweather
		};
	}

	public ITimePeriodT AsITimePeriod()
	{
		return As<ITimePeriodT>();
	}

	public static IVisibleCondition_UnionUnion FromITimePeriod(ITimePeriodT _itimeperiod)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.ITimePeriod,
			Value = _itimeperiod
		};
	}

	public IPreQuestT AsIPreQuest()
	{
		return As<IPreQuestT>();
	}

	public static IVisibleCondition_UnionUnion FromIPreQuest(IPreQuestT _iprequest)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.IPreQuest,
			Value = _iprequest
		};
	}

	public IPreChildQuestT AsIPreChildQuest()
	{
		return As<IPreChildQuestT>();
	}

	public static IVisibleCondition_UnionUnion FromIPreChildQuest(IPreChildQuestT _iprechildquest)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.IPreChildQuest,
			Value = _iprechildquest
		};
	}

	public IClockT AsIClock()
	{
		return As<IClockT>();
	}

	public static IVisibleCondition_UnionUnion FromIClock(IClockT _iclock)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.IClock,
			Value = _iclock
		};
	}

	public ICompareVarT AsICompareVar()
	{
		return As<ICompareVarT>();
	}

	public static IVisibleCondition_UnionUnion FromICompareVar(ICompareVarT _icomparevar)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.ICompareVar,
			Value = _icomparevar
		};
	}

	public ITargetEntityInvisibleT AsITargetEntityInvisible()
	{
		return As<ITargetEntityInvisibleT>();
	}

	public static IVisibleCondition_UnionUnion FromITargetEntityInvisible(ITargetEntityInvisibleT _itargetentityinvisible)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.ITargetEntityInvisible,
			Value = _itargetentityinvisible
		};
	}

	public ISeasonAndWeatherT AsISeasonAndWeather()
	{
		return As<ISeasonAndWeatherT>();
	}

	public static IVisibleCondition_UnionUnion FromISeasonAndWeather(ISeasonAndWeatherT _iseasonandweather)
	{
		return new IVisibleCondition_UnionUnion
		{
			Type = IVisibleCondition_Union.ISeasonAndWeather,
			Value = _iseasonandweather
		};
	}

	public static int Pack(FlatBufferBuilder builder, IVisibleCondition_UnionUnion _o)
	{
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0096: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cc: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IVisibleCondition_Union.IVisibleCondition => IVisibleCondition.Pack(builder, _o.AsIVisibleCondition()).Value, 
			IVisibleCondition_Union.IWeather => IWeather.Pack(builder, _o.AsIWeather()).Value, 
			IVisibleCondition_Union.ITimePeriod => ITimePeriod.Pack(builder, _o.AsITimePeriod()).Value, 
			IVisibleCondition_Union.IPreQuest => IPreQuest.Pack(builder, _o.AsIPreQuest()).Value, 
			IVisibleCondition_Union.IPreChildQuest => IPreChildQuest.Pack(builder, _o.AsIPreChildQuest()).Value, 
			IVisibleCondition_Union.IClock => IClock.Pack(builder, _o.AsIClock()).Value, 
			IVisibleCondition_Union.ICompareVar => ICompareVar.Pack(builder, _o.AsICompareVar()).Value, 
			IVisibleCondition_Union.ITargetEntityInvisible => ITargetEntityInvisible.Pack(builder, _o.AsITargetEntityInvisible()).Value, 
			IVisibleCondition_Union.ISeasonAndWeather => ISeasonAndWeather.Pack(builder, _o.AsISeasonAndWeather()).Value, 
			_ => 0, 
		};
	}
}

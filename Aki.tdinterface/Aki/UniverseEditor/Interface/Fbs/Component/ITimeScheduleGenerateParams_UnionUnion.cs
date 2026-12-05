using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleGenerateParams_UnionUnion
{
	public ITimeScheduleGenerateParams_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeScheduleGenerateParams_UnionUnion()
	{
		Type = ITimeScheduleGenerateParams_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeScheduleGenerateParamsT AsITimeScheduleGenerateParams()
	{
		return As<ITimeScheduleGenerateParamsT>();
	}

	public static ITimeScheduleGenerateParams_UnionUnion FromITimeScheduleGenerateParams(ITimeScheduleGenerateParamsT _itimeschedulegenerateparams)
	{
		return new ITimeScheduleGenerateParams_UnionUnion
		{
			Type = ITimeScheduleGenerateParams_Union.ITimeScheduleGenerateParams,
			Value = _itimeschedulegenerateparams
		};
	}

	public ITimeScheduleFixedIntervalRefreshT AsITimeScheduleFixedIntervalRefresh()
	{
		return As<ITimeScheduleFixedIntervalRefreshT>();
	}

	public static ITimeScheduleGenerateParams_UnionUnion FromITimeScheduleFixedIntervalRefresh(ITimeScheduleFixedIntervalRefreshT _itimeschedulefixedintervalrefresh)
	{
		return new ITimeScheduleGenerateParams_UnionUnion
		{
			Type = ITimeScheduleGenerateParams_Union.ITimeScheduleFixedIntervalRefresh,
			Value = _itimeschedulefixedintervalrefresh
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeScheduleGenerateParams_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeScheduleGenerateParams_Union.ITimeScheduleGenerateParams => ITimeScheduleGenerateParams.Pack(builder, _o.AsITimeScheduleGenerateParams()).Value, 
			ITimeScheduleGenerateParams_Union.ITimeScheduleFixedIntervalRefresh => ITimeScheduleFixedIntervalRefresh.Pack(builder, _o.AsITimeScheduleFixedIntervalRefresh()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ITimeScheduleNpcSource_UnionUnion
{
	public ITimeScheduleNpcSource_Union Type { get; set; }

	public object Value { get; set; }

	public ITimeScheduleNpcSource_UnionUnion()
	{
		Type = ITimeScheduleNpcSource_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITimeScheduleNpcSourceT AsITimeScheduleNpcSource()
	{
		return As<ITimeScheduleNpcSourceT>();
	}

	public static ITimeScheduleNpcSource_UnionUnion FromITimeScheduleNpcSource(ITimeScheduleNpcSourceT _itimeschedulenpcsource)
	{
		return new ITimeScheduleNpcSource_UnionUnion
		{
			Type = ITimeScheduleNpcSource_Union.ITimeScheduleNpcSource,
			Value = _itimeschedulenpcsource
		};
	}

	public ITimeScheduleEntityTemplateNpcSourceT AsITimeScheduleEntityTemplateNpcSource()
	{
		return As<ITimeScheduleEntityTemplateNpcSourceT>();
	}

	public static ITimeScheduleNpcSource_UnionUnion FromITimeScheduleEntityTemplateNpcSource(ITimeScheduleEntityTemplateNpcSourceT _itimescheduleentitytemplatenpcsource)
	{
		return new ITimeScheduleNpcSource_UnionUnion
		{
			Type = ITimeScheduleNpcSource_Union.ITimeScheduleEntityTemplateNpcSource,
			Value = _itimescheduleentitytemplatenpcsource
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITimeScheduleNpcSource_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITimeScheduleNpcSource_Union.ITimeScheduleNpcSource => ITimeScheduleNpcSource.Pack(builder, _o.AsITimeScheduleNpcSource()).Value, 
			ITimeScheduleNpcSource_Union.ITimeScheduleEntityTemplateNpcSource => ITimeScheduleEntityTemplateNpcSource.Pack(builder, _o.AsITimeScheduleEntityTemplateNpcSource()).Value, 
			_ => 0, 
		};
	}
}

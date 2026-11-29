using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IChangeTimerType_UnionUnion
{
	public IChangeTimerType_Union Type { get; set; }

	public object Value { get; set; }

	public IChangeTimerType_UnionUnion()
	{
		Type = IChangeTimerType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IChangeTimerTypeT AsIChangeTimerType()
	{
		return As<IChangeTimerTypeT>();
	}

	public static IChangeTimerType_UnionUnion FromIChangeTimerType(IChangeTimerTypeT _ichangetimertype)
	{
		return new IChangeTimerType_UnionUnion
		{
			Type = IChangeTimerType_Union.IChangeTimerType,
			Value = _ichangetimertype
		};
	}

	public IAddTimeT AsIAddTime()
	{
		return As<IAddTimeT>();
	}

	public static IChangeTimerType_UnionUnion FromIAddTime(IAddTimeT _iaddtime)
	{
		return new IChangeTimerType_UnionUnion
		{
			Type = IChangeTimerType_Union.IAddTime,
			Value = _iaddtime
		};
	}

	public IReduceTimeT AsIReduceTime()
	{
		return As<IReduceTimeT>();
	}

	public static IChangeTimerType_UnionUnion FromIReduceTime(IReduceTimeT _ireducetime)
	{
		return new IChangeTimerType_UnionUnion
		{
			Type = IChangeTimerType_Union.IReduceTime,
			Value = _ireducetime
		};
	}

	public ISetTimeT AsISetTime()
	{
		return As<ISetTimeT>();
	}

	public static IChangeTimerType_UnionUnion FromISetTime(ISetTimeT _isettime)
	{
		return new IChangeTimerType_UnionUnion
		{
			Type = IChangeTimerType_Union.ISetTime,
			Value = _isettime
		};
	}

	public static int Pack(FlatBufferBuilder builder, IChangeTimerType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IChangeTimerType_Union.IChangeTimerType => IChangeTimerType.Pack(builder, _o.AsIChangeTimerType()).Value, 
			IChangeTimerType_Union.IAddTime => IAddTime.Pack(builder, _o.AsIAddTime()).Value, 
			IChangeTimerType_Union.IReduceTime => IReduceTime.Pack(builder, _o.AsIReduceTime()).Value, 
			IChangeTimerType_Union.ISetTime => ISetTime.Pack(builder, _o.AsISetTime()).Value, 
			_ => 0, 
		};
	}
}

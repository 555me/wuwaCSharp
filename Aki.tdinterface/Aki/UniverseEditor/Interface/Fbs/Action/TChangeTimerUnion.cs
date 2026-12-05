using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TChangeTimerUnion
{
	public TChangeTimer Type { get; set; }

	public object Value { get; set; }

	public TChangeTimerUnion()
	{
		Type = TChangeTimer.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAddTimeT AsIAddTime()
	{
		return As<IAddTimeT>();
	}

	public static TChangeTimerUnion FromIAddTime(IAddTimeT _iaddtime)
	{
		return new TChangeTimerUnion
		{
			Type = TChangeTimer.IAddTime,
			Value = _iaddtime
		};
	}

	public IReduceTimeT AsIReduceTime()
	{
		return As<IReduceTimeT>();
	}

	public static TChangeTimerUnion FromIReduceTime(IReduceTimeT _ireducetime)
	{
		return new TChangeTimerUnion
		{
			Type = TChangeTimer.IReduceTime,
			Value = _ireducetime
		};
	}

	public ISetTimeT AsISetTime()
	{
		return As<ISetTimeT>();
	}

	public static TChangeTimerUnion FromISetTime(ISetTimeT _isettime)
	{
		return new TChangeTimerUnion
		{
			Type = TChangeTimer.ISetTime,
			Value = _isettime
		};
	}

	public static int Pack(FlatBufferBuilder builder, TChangeTimerUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TChangeTimer.IAddTime => IAddTime.Pack(builder, _o.AsIAddTime()).Value, 
			TChangeTimer.IReduceTime => IReduceTime.Pack(builder, _o.AsIReduceTime()).Value, 
			TChangeTimer.ISetTime => ISetTime.Pack(builder, _o.AsISetTime()).Value, 
			_ => 0, 
		};
	}
}

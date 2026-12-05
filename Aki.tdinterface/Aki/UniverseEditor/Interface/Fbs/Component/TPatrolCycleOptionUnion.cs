using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TPatrolCycleOptionUnion
{
	public TPatrolCycleOption Type { get; set; }

	public object Value { get; set; }

	public TPatrolCycleOptionUnion()
	{
		Type = TPatrolCycleOption.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPatrolCycleLooplyT AsIPatrolCycleLooply()
	{
		return As<IPatrolCycleLooplyT>();
	}

	public static TPatrolCycleOptionUnion FromIPatrolCycleLooply(IPatrolCycleLooplyT _ipatrolcyclelooply)
	{
		return new TPatrolCycleOptionUnion
		{
			Type = TPatrolCycleOption.IPatrolCycleLooply,
			Value = _ipatrolcyclelooply
		};
	}

	public IPatrolCycleOncelyT AsIPatrolCycleOncely()
	{
		return As<IPatrolCycleOncelyT>();
	}

	public static TPatrolCycleOptionUnion FromIPatrolCycleOncely(IPatrolCycleOncelyT _ipatrolcycleoncely)
	{
		return new TPatrolCycleOptionUnion
		{
			Type = TPatrolCycleOption.IPatrolCycleOncely,
			Value = _ipatrolcycleoncely
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPatrolCycleOptionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPatrolCycleOption.IPatrolCycleLooply => IPatrolCycleLooply.Pack(builder, _o.AsIPatrolCycleLooply()).Value, 
			TPatrolCycleOption.IPatrolCycleOncely => IPatrolCycleOncely.Pack(builder, _o.AsIPatrolCycleOncely()).Value, 
			_ => 0, 
		};
	}
}

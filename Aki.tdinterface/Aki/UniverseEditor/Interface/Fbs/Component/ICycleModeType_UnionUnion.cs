using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class ICycleModeType_UnionUnion
{
	public ICycleModeType_Union Type { get; set; }

	public object Value { get; set; }

	public ICycleModeType_UnionUnion()
	{
		Type = ICycleModeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICycleModeTypeT AsICycleModeType()
	{
		return As<ICycleModeTypeT>();
	}

	public static ICycleModeType_UnionUnion FromICycleModeType(ICycleModeTypeT _icyclemodetype)
	{
		return new ICycleModeType_UnionUnion
		{
			Type = ICycleModeType_Union.ICycleModeType,
			Value = _icyclemodetype
		};
	}

	public IPatrolCycleLooplyT AsIPatrolCycleLooply()
	{
		return As<IPatrolCycleLooplyT>();
	}

	public static ICycleModeType_UnionUnion FromIPatrolCycleLooply(IPatrolCycleLooplyT _ipatrolcyclelooply)
	{
		return new ICycleModeType_UnionUnion
		{
			Type = ICycleModeType_Union.IPatrolCycleLooply,
			Value = _ipatrolcyclelooply
		};
	}

	public IPatrolCycleOncelyT AsIPatrolCycleOncely()
	{
		return As<IPatrolCycleOncelyT>();
	}

	public static ICycleModeType_UnionUnion FromIPatrolCycleOncely(IPatrolCycleOncelyT _ipatrolcycleoncely)
	{
		return new ICycleModeType_UnionUnion
		{
			Type = ICycleModeType_Union.IPatrolCycleOncely,
			Value = _ipatrolcycleoncely
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICycleModeType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICycleModeType_Union.ICycleModeType => ICycleModeType.Pack(builder, _o.AsICycleModeType()).Value, 
			ICycleModeType_Union.IPatrolCycleLooply => IPatrolCycleLooply.Pack(builder, _o.AsIPatrolCycleLooply()).Value, 
			ICycleModeType_Union.IPatrolCycleOncely => IPatrolCycleOncely.Pack(builder, _o.AsIPatrolCycleOncely()).Value, 
			_ => 0, 
		};
	}
}

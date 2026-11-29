using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public class IConstraintValueType_UnionUnion
{
	public IConstraintValueType_Union Type { get; set; }

	public object Value { get; set; }

	public IConstraintValueType_UnionUnion()
	{
		Type = IConstraintValueType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConstraintValueTypeT AsIConstraintValueType()
	{
		return As<IConstraintValueTypeT>();
	}

	public static IConstraintValueType_UnionUnion FromIConstraintValueType(IConstraintValueTypeT _iconstraintvaluetype)
	{
		return new IConstraintValueType_UnionUnion
		{
			Type = IConstraintValueType_Union.IConstraintValueType,
			Value = _iconstraintvaluetype
		};
	}

	public IConstraintValueMaxT AsIConstraintValueMax()
	{
		return As<IConstraintValueMaxT>();
	}

	public static IConstraintValueType_UnionUnion FromIConstraintValueMax(IConstraintValueMaxT _iconstraintvaluemax)
	{
		return new IConstraintValueType_UnionUnion
		{
			Type = IConstraintValueType_Union.IConstraintValueMax,
			Value = _iconstraintvaluemax
		};
	}

	public IConstraintValueMinT AsIConstraintValueMin()
	{
		return As<IConstraintValueMinT>();
	}

	public static IConstraintValueType_UnionUnion FromIConstraintValueMin(IConstraintValueMinT _iconstraintvaluemin)
	{
		return new IConstraintValueType_UnionUnion
		{
			Type = IConstraintValueType_Union.IConstraintValueMin,
			Value = _iconstraintvaluemin
		};
	}

	public IConstraintValueClampT AsIConstraintValueClamp()
	{
		return As<IConstraintValueClampT>();
	}

	public static IConstraintValueType_UnionUnion FromIConstraintValueClamp(IConstraintValueClampT _iconstraintvalueclamp)
	{
		return new IConstraintValueType_UnionUnion
		{
			Type = IConstraintValueType_Union.IConstraintValueClamp,
			Value = _iconstraintvalueclamp
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConstraintValueType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConstraintValueType_Union.IConstraintValueType => IConstraintValueType.Pack(builder, _o.AsIConstraintValueType()).Value, 
			IConstraintValueType_Union.IConstraintValueMax => IConstraintValueMax.Pack(builder, _o.AsIConstraintValueMax()).Value, 
			IConstraintValueType_Union.IConstraintValueMin => IConstraintValueMin.Pack(builder, _o.AsIConstraintValueMin()).Value, 
			IConstraintValueType_Union.IConstraintValueClamp => IConstraintValueClamp.Pack(builder, _o.AsIConstraintValueClamp()).Value, 
			_ => 0, 
		};
	}
}

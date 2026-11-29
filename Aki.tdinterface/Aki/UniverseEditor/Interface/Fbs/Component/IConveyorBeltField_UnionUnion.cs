using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IConveyorBeltField_UnionUnion
{
	public IConveyorBeltField_Union Type { get; set; }

	public object Value { get; set; }

	public IConveyorBeltField_UnionUnion()
	{
		Type = IConveyorBeltField_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConveyorBeltFieldT AsIConveyorBeltField()
	{
		return As<IConveyorBeltFieldT>();
	}

	public static IConveyorBeltField_UnionUnion FromIConveyorBeltField(IConveyorBeltFieldT _iconveyorbeltfield)
	{
		return new IConveyorBeltField_UnionUnion
		{
			Type = IConveyorBeltField_Union.IConveyorBeltField,
			Value = _iconveyorbeltfield
		};
	}

	public IDirectionalFieldT AsIDirectionalField()
	{
		return As<IDirectionalFieldT>();
	}

	public static IConveyorBeltField_UnionUnion FromIDirectionalField(IDirectionalFieldT _idirectionalfield)
	{
		return new IConveyorBeltField_UnionUnion
		{
			Type = IConveyorBeltField_Union.IDirectionalField,
			Value = _idirectionalfield
		};
	}

	public IPointFieldT AsIPointField()
	{
		return As<IPointFieldT>();
	}

	public static IConveyorBeltField_UnionUnion FromIPointField(IPointFieldT _ipointfield)
	{
		return new IConveyorBeltField_UnionUnion
		{
			Type = IConveyorBeltField_Union.IPointField,
			Value = _ipointfield
		};
	}

	public static int Pack(FlatBufferBuilder builder, IConveyorBeltField_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IConveyorBeltField_Union.IConveyorBeltField => IConveyorBeltField.Pack(builder, _o.AsIConveyorBeltField()).Value, 
			IConveyorBeltField_Union.IDirectionalField => IDirectionalField.Pack(builder, _o.AsIDirectionalField()).Value, 
			IConveyorBeltField_Union.IPointField => IPointField.Pack(builder, _o.AsIPointField()).Value, 
			_ => 0, 
		};
	}
}

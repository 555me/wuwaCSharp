using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TConveyorBeltFieldTypeUnion
{
	public TConveyorBeltFieldType Type { get; set; }

	public object Value { get; set; }

	public TConveyorBeltFieldTypeUnion()
	{
		Type = TConveyorBeltFieldType.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IDirectionalFieldT AsIDirectionalField()
	{
		return As<IDirectionalFieldT>();
	}

	public static TConveyorBeltFieldTypeUnion FromIDirectionalField(IDirectionalFieldT _idirectionalfield)
	{
		return new TConveyorBeltFieldTypeUnion
		{
			Type = TConveyorBeltFieldType.IDirectionalField,
			Value = _idirectionalfield
		};
	}

	public IPointFieldT AsIPointField()
	{
		return As<IPointFieldT>();
	}

	public static TConveyorBeltFieldTypeUnion FromIPointField(IPointFieldT _ipointfield)
	{
		return new TConveyorBeltFieldTypeUnion
		{
			Type = TConveyorBeltFieldType.IPointField,
			Value = _ipointfield
		};
	}

	public static int Pack(FlatBufferBuilder builder, TConveyorBeltFieldTypeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TConveyorBeltFieldType.IDirectionalField => IDirectionalField.Pack(builder, _o.AsIDirectionalField()).Value, 
			TConveyorBeltFieldType.IPointField => IPointField.Pack(builder, _o.AsIPointField()).Value, 
			_ => 0, 
		};
	}
}

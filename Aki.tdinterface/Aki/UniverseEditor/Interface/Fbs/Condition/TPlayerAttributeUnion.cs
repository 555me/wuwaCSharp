using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class TPlayerAttributeUnion
{
	public TPlayerAttribute Type { get; set; }

	public object Value { get; set; }

	public TPlayerAttributeUnion()
	{
		Type = TPlayerAttribute.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IHealthAttributeT AsIHealthAttribute()
	{
		return As<IHealthAttributeT>();
	}

	public static TPlayerAttributeUnion FromIHealthAttribute(IHealthAttributeT _ihealthattribute)
	{
		return new TPlayerAttributeUnion
		{
			Type = TPlayerAttribute.IHealthAttribute,
			Value = _ihealthattribute
		};
	}

	public IStabilityPointAttributeT AsIStabilityPointAttribute()
	{
		return As<IStabilityPointAttributeT>();
	}

	public static TPlayerAttributeUnion FromIStabilityPointAttribute(IStabilityPointAttributeT _istabilitypointattribute)
	{
		return new TPlayerAttributeUnion
		{
			Type = TPlayerAttribute.IStabilityPointAttribute,
			Value = _istabilitypointattribute
		};
	}

	public static int Pack(FlatBufferBuilder builder, TPlayerAttributeUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TPlayerAttribute.IHealthAttribute => IHealthAttribute.Pack(builder, _o.AsIHealthAttribute()).Value, 
			TPlayerAttribute.IStabilityPointAttribute => IStabilityPointAttribute.Pack(builder, _o.AsIStabilityPointAttribute()).Value, 
			_ => 0, 
		};
	}
}

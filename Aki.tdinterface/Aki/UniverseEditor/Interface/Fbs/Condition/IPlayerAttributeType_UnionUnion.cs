using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class IPlayerAttributeType_UnionUnion
{
	public IPlayerAttributeType_Union Type { get; set; }

	public object Value { get; set; }

	public IPlayerAttributeType_UnionUnion()
	{
		Type = IPlayerAttributeType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayerAttributeTypeT AsIPlayerAttributeType()
	{
		return As<IPlayerAttributeTypeT>();
	}

	public static IPlayerAttributeType_UnionUnion FromIPlayerAttributeType(IPlayerAttributeTypeT _iplayerattributetype)
	{
		return new IPlayerAttributeType_UnionUnion
		{
			Type = IPlayerAttributeType_Union.IPlayerAttributeType,
			Value = _iplayerattributetype
		};
	}

	public IHealthAttributeT AsIHealthAttribute()
	{
		return As<IHealthAttributeT>();
	}

	public static IPlayerAttributeType_UnionUnion FromIHealthAttribute(IHealthAttributeT _ihealthattribute)
	{
		return new IPlayerAttributeType_UnionUnion
		{
			Type = IPlayerAttributeType_Union.IHealthAttribute,
			Value = _ihealthattribute
		};
	}

	public IStabilityPointAttributeT AsIStabilityPointAttribute()
	{
		return As<IStabilityPointAttributeT>();
	}

	public static IPlayerAttributeType_UnionUnion FromIStabilityPointAttribute(IStabilityPointAttributeT _istabilitypointattribute)
	{
		return new IPlayerAttributeType_UnionUnion
		{
			Type = IPlayerAttributeType_Union.IStabilityPointAttribute,
			Value = _istabilitypointattribute
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPlayerAttributeType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPlayerAttributeType_Union.IPlayerAttributeType => IPlayerAttributeType.Pack(builder, _o.AsIPlayerAttributeType()).Value, 
			IPlayerAttributeType_Union.IHealthAttribute => IHealthAttribute.Pack(builder, _o.AsIHealthAttribute()).Value, 
			IPlayerAttributeType_Union.IStabilityPointAttribute => IStabilityPointAttribute.Pack(builder, _o.AsIStabilityPointAttribute()).Value, 
			_ => 0, 
		};
	}
}

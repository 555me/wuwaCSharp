using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetAttribute_UnionUnion
{
	public ITargetAttribute_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetAttribute_UnionUnion()
	{
		Type = ITargetAttribute_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetAttributeT AsITargetAttribute()
	{
		return As<ITargetAttributeT>();
	}

	public static ITargetAttribute_UnionUnion FromITargetAttribute(ITargetAttributeT _itargetattribute)
	{
		return new ITargetAttribute_UnionUnion
		{
			Type = ITargetAttribute_Union.ITargetAttribute,
			Value = _itargetattribute
		};
	}

	public IPlayerAttributeT AsIPlayerAttribute()
	{
		return As<IPlayerAttributeT>();
	}

	public static ITargetAttribute_UnionUnion FromIPlayerAttribute(IPlayerAttributeT _iplayerattribute)
	{
		return new ITargetAttribute_UnionUnion
		{
			Type = ITargetAttribute_Union.IPlayerAttribute,
			Value = _iplayerattribute
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetAttribute_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetAttribute_Union.ITargetAttribute => ITargetAttribute.Pack(builder, _o.AsITargetAttribute()).Value, 
			ITargetAttribute_Union.IPlayerAttribute => IPlayerAttribute.Pack(builder, _o.AsIPlayerAttribute()).Value, 
			_ => 0, 
		};
	}
}

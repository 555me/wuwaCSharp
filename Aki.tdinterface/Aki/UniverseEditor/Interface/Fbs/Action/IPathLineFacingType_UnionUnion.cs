using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPathLineFacingType_UnionUnion
{
	public IPathLineFacingType_Union Type { get; set; }

	public object Value { get; set; }

	public IPathLineFacingType_UnionUnion()
	{
		Type = IPathLineFacingType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPathLineFacingTypeT AsIPathLineFacingType()
	{
		return As<IPathLineFacingTypeT>();
	}

	public static IPathLineFacingType_UnionUnion FromIPathLineFacingType(IPathLineFacingTypeT _ipathlinefacingtype)
	{
		return new IPathLineFacingType_UnionUnion
		{
			Type = IPathLineFacingType_Union.IPathLineFacingType,
			Value = _ipathlinefacingtype
		};
	}

	public IPathLineFacingCurrentDirectionT AsIPathLineFacingCurrentDirection()
	{
		return As<IPathLineFacingCurrentDirectionT>();
	}

	public static IPathLineFacingType_UnionUnion FromIPathLineFacingCurrentDirection(IPathLineFacingCurrentDirectionT _ipathlinefacingcurrentdirection)
	{
		return new IPathLineFacingType_UnionUnion
		{
			Type = IPathLineFacingType_Union.IPathLineFacingCurrentDirection,
			Value = _ipathlinefacingcurrentdirection
		};
	}

	public IPathLineFacingCustomDirectionT AsIPathLineFacingCustomDirection()
	{
		return As<IPathLineFacingCustomDirectionT>();
	}

	public static IPathLineFacingType_UnionUnion FromIPathLineFacingCustomDirection(IPathLineFacingCustomDirectionT _ipathlinefacingcustomdirection)
	{
		return new IPathLineFacingType_UnionUnion
		{
			Type = IPathLineFacingType_Union.IPathLineFacingCustomDirection,
			Value = _ipathlinefacingcustomdirection
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPathLineFacingType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPathLineFacingType_Union.IPathLineFacingType => IPathLineFacingType.Pack(builder, _o.AsIPathLineFacingType()).Value, 
			IPathLineFacingType_Union.IPathLineFacingCurrentDirection => IPathLineFacingCurrentDirection.Pack(builder, _o.AsIPathLineFacingCurrentDirection()).Value, 
			IPathLineFacingType_Union.IPathLineFacingCustomDirection => IPathLineFacingCustomDirection.Pack(builder, _o.AsIPathLineFacingCustomDirection()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFillType_UnionUnion
{
	public IFillType_Union Type { get; set; }

	public object Value { get; set; }

	public IFillType_UnionUnion()
	{
		Type = IFillType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFillTypeT AsIFillType()
	{
		return As<IFillTypeT>();
	}

	public static IFillType_UnionUnion FromIFillType(IFillTypeT _ifilltype)
	{
		return new IFillType_UnionUnion
		{
			Type = IFillType_Union.IFillType,
			Value = _ifilltype
		};
	}

	public IFixedFillT AsIFixedFill()
	{
		return As<IFixedFillT>();
	}

	public static IFillType_UnionUnion FromIFixedFill(IFixedFillT _ifixedfill)
	{
		return new IFillType_UnionUnion
		{
			Type = IFillType_Union.IFixedFill,
			Value = _ifixedfill
		};
	}

	public IDirectionFillT AsIDirectionFill()
	{
		return As<IDirectionFillT>();
	}

	public static IFillType_UnionUnion FromIDirectionFill(IDirectionFillT _idirectionfill)
	{
		return new IFillType_UnionUnion
		{
			Type = IFillType_Union.IDirectionFill,
			Value = _idirectionfill
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFillType_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFillType_Union.IFillType => IFillType.Pack(builder, _o.AsIFillType()).Value, 
			IFillType_Union.IFixedFill => IFixedFill.Pack(builder, _o.AsIFixedFill()).Value, 
			IFillType_Union.IDirectionFill => IDirectionFill.Pack(builder, _o.AsIDirectionFill()).Value, 
			_ => 0, 
		};
	}
}

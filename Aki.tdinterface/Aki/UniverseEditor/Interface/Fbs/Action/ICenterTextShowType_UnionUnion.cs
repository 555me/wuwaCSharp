using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ICenterTextShowType_UnionUnion
{
	public ICenterTextShowType_Union Type { get; set; }

	public object Value { get; set; }

	public ICenterTextShowType_UnionUnion()
	{
		Type = ICenterTextShowType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ICenterTextShowTypeT AsICenterTextShowType()
	{
		return As<ICenterTextShowTypeT>();
	}

	public static ICenterTextShowType_UnionUnion FromICenterTextShowType(ICenterTextShowTypeT _icentertextshowtype)
	{
		return new ICenterTextShowType_UnionUnion
		{
			Type = ICenterTextShowType_Union.ICenterTextShowType,
			Value = _icentertextshowtype
		};
	}

	public IICenterTextShowAllT AsIICenterTextShowAll()
	{
		return As<IICenterTextShowAllT>();
	}

	public static ICenterTextShowType_UnionUnion FromIICenterTextShowAll(IICenterTextShowAllT _iicentertextshowall)
	{
		return new ICenterTextShowType_UnionUnion
		{
			Type = ICenterTextShowType_Union.IICenterTextShowAll,
			Value = _iicentertextshowall
		};
	}

	public IICenterTextFadeOutT AsIICenterTextFadeOut()
	{
		return As<IICenterTextFadeOutT>();
	}

	public static ICenterTextShowType_UnionUnion FromIICenterTextFadeOut(IICenterTextFadeOutT _iicentertextfadeout)
	{
		return new ICenterTextShowType_UnionUnion
		{
			Type = ICenterTextShowType_Union.IICenterTextFadeOut,
			Value = _iicentertextfadeout
		};
	}

	public IICenterTextTypeWriterT AsIICenterTextTypeWriter()
	{
		return As<IICenterTextTypeWriterT>();
	}

	public static ICenterTextShowType_UnionUnion FromIICenterTextTypeWriter(IICenterTextTypeWriterT _iicentertexttypewriter)
	{
		return new ICenterTextShowType_UnionUnion
		{
			Type = ICenterTextShowType_Union.IICenterTextTypeWriter,
			Value = _iicentertexttypewriter
		};
	}

	public static int Pack(FlatBufferBuilder builder, ICenterTextShowType_UnionUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ICenterTextShowType_Union.ICenterTextShowType => ICenterTextShowType.Pack(builder, _o.AsICenterTextShowType()).Value, 
			ICenterTextShowType_Union.IICenterTextShowAll => IICenterTextShowAll.Pack(builder, _o.AsIICenterTextShowAll()).Value, 
			ICenterTextShowType_Union.IICenterTextFadeOut => IICenterTextFadeOut.Pack(builder, _o.AsIICenterTextFadeOut()).Value, 
			ICenterTextShowType_Union.IICenterTextTypeWriter => IICenterTextTypeWriter.Pack(builder, _o.AsIICenterTextTypeWriter()).Value, 
			_ => 0, 
		};
	}
}

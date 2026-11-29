using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TCenterTextShowAnimUnion
{
	public TCenterTextShowAnim Type { get; set; }

	public object Value { get; set; }

	public TCenterTextShowAnimUnion()
	{
		Type = TCenterTextShowAnim.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IICenterTextFadeOutT AsIICenterTextFadeOut()
	{
		return As<IICenterTextFadeOutT>();
	}

	public static TCenterTextShowAnimUnion FromIICenterTextFadeOut(IICenterTextFadeOutT _iicentertextfadeout)
	{
		return new TCenterTextShowAnimUnion
		{
			Type = TCenterTextShowAnim.IICenterTextFadeOut,
			Value = _iicentertextfadeout
		};
	}

	public IICenterTextShowAllT AsIICenterTextShowAll()
	{
		return As<IICenterTextShowAllT>();
	}

	public static TCenterTextShowAnimUnion FromIICenterTextShowAll(IICenterTextShowAllT _iicentertextshowall)
	{
		return new TCenterTextShowAnimUnion
		{
			Type = TCenterTextShowAnim.IICenterTextShowAll,
			Value = _iicentertextshowall
		};
	}

	public IICenterTextTypeWriterT AsIICenterTextTypeWriter()
	{
		return As<IICenterTextTypeWriterT>();
	}

	public static TCenterTextShowAnimUnion FromIICenterTextTypeWriter(IICenterTextTypeWriterT _iicentertexttypewriter)
	{
		return new TCenterTextShowAnimUnion
		{
			Type = TCenterTextShowAnim.IICenterTextTypeWriter,
			Value = _iicentertexttypewriter
		};
	}

	public static int Pack(FlatBufferBuilder builder, TCenterTextShowAnimUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TCenterTextShowAnim.IICenterTextFadeOut => IICenterTextFadeOut.Pack(builder, _o.AsIICenterTextFadeOut()).Value, 
			TCenterTextShowAnim.IICenterTextShowAll => IICenterTextShowAll.Pack(builder, _o.AsIICenterTextShowAll()).Value, 
			TCenterTextShowAnim.IICenterTextTypeWriter => IICenterTextTypeWriter.Pack(builder, _o.AsIICenterTextTypeWriter()).Value, 
			_ => 0, 
		};
	}
}

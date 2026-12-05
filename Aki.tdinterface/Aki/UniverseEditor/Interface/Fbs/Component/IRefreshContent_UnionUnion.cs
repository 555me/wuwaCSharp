using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IRefreshContent_UnionUnion
{
	public IRefreshContent_Union Type { get; set; }

	public object Value { get; set; }

	public IRefreshContent_UnionUnion()
	{
		Type = IRefreshContent_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IRefreshContentT AsIRefreshContent()
	{
		return As<IRefreshContentT>();
	}

	public static IRefreshContent_UnionUnion FromIRefreshContent(IRefreshContentT _irefreshcontent)
	{
		return new IRefreshContent_UnionUnion
		{
			Type = IRefreshContent_Union.IRefreshContent,
			Value = _irefreshcontent
		};
	}

	public IAllRefreshContentT AsIAllRefreshContent()
	{
		return As<IAllRefreshContentT>();
	}

	public static IRefreshContent_UnionUnion FromIAllRefreshContent(IAllRefreshContentT _iallrefreshcontent)
	{
		return new IRefreshContent_UnionUnion
		{
			Type = IRefreshContent_Union.IAllRefreshContent,
			Value = _iallrefreshcontent
		};
	}

	public IRandomEntityRefreshContentT AsIRandomEntityRefreshContent()
	{
		return As<IRandomEntityRefreshContentT>();
	}

	public static IRefreshContent_UnionUnion FromIRandomEntityRefreshContent(IRandomEntityRefreshContentT _irandomentityrefreshcontent)
	{
		return new IRefreshContent_UnionUnion
		{
			Type = IRefreshContent_Union.IRandomEntityRefreshContent,
			Value = _irandomentityrefreshcontent
		};
	}

	public static int Pack(FlatBufferBuilder builder, IRefreshContent_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IRefreshContent_Union.IRefreshContent => IRefreshContent.Pack(builder, _o.AsIRefreshContent()).Value, 
			IRefreshContent_Union.IAllRefreshContent => IAllRefreshContent.Pack(builder, _o.AsIAllRefreshContent()).Value, 
			IRefreshContent_Union.IRandomEntityRefreshContent => IRandomEntityRefreshContent.Pack(builder, _o.AsIRandomEntityRefreshContent()).Value, 
			_ => 0, 
		};
	}
}

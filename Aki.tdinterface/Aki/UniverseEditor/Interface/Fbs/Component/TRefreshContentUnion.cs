using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TRefreshContentUnion
{
	public TRefreshContent Type { get; set; }

	public object Value { get; set; }

	public TRefreshContentUnion()
	{
		Type = TRefreshContent.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IAllRefreshContentT AsIAllRefreshContent()
	{
		return As<IAllRefreshContentT>();
	}

	public static TRefreshContentUnion FromIAllRefreshContent(IAllRefreshContentT _iallrefreshcontent)
	{
		return new TRefreshContentUnion
		{
			Type = TRefreshContent.IAllRefreshContent,
			Value = _iallrefreshcontent
		};
	}

	public IRandomEntityRefreshContentT AsIRandomEntityRefreshContent()
	{
		return As<IRandomEntityRefreshContentT>();
	}

	public static TRefreshContentUnion FromIRandomEntityRefreshContent(IRandomEntityRefreshContentT _irandomentityrefreshcontent)
	{
		return new TRefreshContentUnion
		{
			Type = TRefreshContent.IRandomEntityRefreshContent,
			Value = _irandomentityrefreshcontent
		};
	}

	public static int Pack(FlatBufferBuilder builder, TRefreshContentUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TRefreshContent.IAllRefreshContent => IAllRefreshContent.Pack(builder, _o.AsIAllRefreshContent()).Value, 
			TRefreshContent.IRandomEntityRefreshContent => IRandomEntityRefreshContent.Pack(builder, _o.AsIRandomEntityRefreshContent()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TStreamingSourceConfigUnion
{
	public TStreamingSourceConfig Type { get; set; }

	public object Value { get; set; }

	public TStreamingSourceConfigUnion()
	{
		Type = TStreamingSourceConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IConditionalStreamingSourceT AsIConditionalStreamingSource()
	{
		return As<IConditionalStreamingSourceT>();
	}

	public static TStreamingSourceConfigUnion FromIConditionalStreamingSource(IConditionalStreamingSourceT _iconditionalstreamingsource)
	{
		return new TStreamingSourceConfigUnion
		{
			Type = TStreamingSourceConfig.IConditionalStreamingSource,
			Value = _iconditionalstreamingsource
		};
	}

	public IFixedStreamingSourceT AsIFixedStreamingSource()
	{
		return As<IFixedStreamingSourceT>();
	}

	public static TStreamingSourceConfigUnion FromIFixedStreamingSource(IFixedStreamingSourceT _ifixedstreamingsource)
	{
		return new TStreamingSourceConfigUnion
		{
			Type = TStreamingSourceConfig.IFixedStreamingSource,
			Value = _ifixedstreamingsource
		};
	}

	public static int Pack(FlatBufferBuilder builder, TStreamingSourceConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TStreamingSourceConfig.IConditionalStreamingSource => IConditionalStreamingSource.Pack(builder, _o.AsIConditionalStreamingSource()).Value, 
			TStreamingSourceConfig.IFixedStreamingSource => IFixedStreamingSource.Pack(builder, _o.AsIFixedStreamingSource()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IStreamingSourceConfigBase_UnionUnion
{
	public IStreamingSourceConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IStreamingSourceConfigBase_UnionUnion()
	{
		Type = IStreamingSourceConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IStreamingSourceConfigBaseT AsIStreamingSourceConfigBase()
	{
		return As<IStreamingSourceConfigBaseT>();
	}

	public static IStreamingSourceConfigBase_UnionUnion FromIStreamingSourceConfigBase(IStreamingSourceConfigBaseT _istreamingsourceconfigbase)
	{
		return new IStreamingSourceConfigBase_UnionUnion
		{
			Type = IStreamingSourceConfigBase_Union.IStreamingSourceConfigBase,
			Value = _istreamingsourceconfigbase
		};
	}

	public IFixedStreamingSourceT AsIFixedStreamingSource()
	{
		return As<IFixedStreamingSourceT>();
	}

	public static IStreamingSourceConfigBase_UnionUnion FromIFixedStreamingSource(IFixedStreamingSourceT _ifixedstreamingsource)
	{
		return new IStreamingSourceConfigBase_UnionUnion
		{
			Type = IStreamingSourceConfigBase_Union.IFixedStreamingSource,
			Value = _ifixedstreamingsource
		};
	}

	public IConditionalStreamingSourceT AsIConditionalStreamingSource()
	{
		return As<IConditionalStreamingSourceT>();
	}

	public static IStreamingSourceConfigBase_UnionUnion FromIConditionalStreamingSource(IConditionalStreamingSourceT _iconditionalstreamingsource)
	{
		return new IStreamingSourceConfigBase_UnionUnion
		{
			Type = IStreamingSourceConfigBase_Union.IConditionalStreamingSource,
			Value = _iconditionalstreamingsource
		};
	}

	public static int Pack(FlatBufferBuilder builder, IStreamingSourceConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IStreamingSourceConfigBase_Union.IStreamingSourceConfigBase => IStreamingSourceConfigBase.Pack(builder, _o.AsIStreamingSourceConfigBase()).Value, 
			IStreamingSourceConfigBase_Union.IFixedStreamingSource => IFixedStreamingSource.Pack(builder, _o.AsIFixedStreamingSource()).Value, 
			IStreamingSourceConfigBase_Union.IConditionalStreamingSource => IConditionalStreamingSource.Pack(builder, _o.AsIConditionalStreamingSource()).Value, 
			_ => 0, 
		};
	}
}

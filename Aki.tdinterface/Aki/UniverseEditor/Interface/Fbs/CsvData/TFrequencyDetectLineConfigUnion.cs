using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class TFrequencyDetectLineConfigUnion
{
	public TFrequencyDetectLineConfig Type { get; set; }

	public object Value { get; set; }

	public TFrequencyDetectLineConfigUnion()
	{
		Type = TFrequencyDetectLineConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFrequencyDetectAiLineConfigT AsIFrequencyDetectAiLineConfig()
	{
		return As<IFrequencyDetectAiLineConfigT>();
	}

	public static TFrequencyDetectLineConfigUnion FromIFrequencyDetectAiLineConfig(IFrequencyDetectAiLineConfigT _ifrequencydetectailineconfig)
	{
		return new TFrequencyDetectLineConfigUnion
		{
			Type = TFrequencyDetectLineConfig.IFrequencyDetectAiLineConfig,
			Value = _ifrequencydetectailineconfig
		};
	}

	public IFrequencyDetectPlayerLineConfigT AsIFrequencyDetectPlayerLineConfig()
	{
		return As<IFrequencyDetectPlayerLineConfigT>();
	}

	public static TFrequencyDetectLineConfigUnion FromIFrequencyDetectPlayerLineConfig(IFrequencyDetectPlayerLineConfigT _ifrequencydetectplayerlineconfig)
	{
		return new TFrequencyDetectLineConfigUnion
		{
			Type = TFrequencyDetectLineConfig.IFrequencyDetectPlayerLineConfig,
			Value = _ifrequencydetectplayerlineconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TFrequencyDetectLineConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TFrequencyDetectLineConfig.IFrequencyDetectAiLineConfig => IFrequencyDetectAiLineConfig.Pack(builder, _o.AsIFrequencyDetectAiLineConfig()).Value, 
			TFrequencyDetectLineConfig.IFrequencyDetectPlayerLineConfig => IFrequencyDetectPlayerLineConfig.Pack(builder, _o.AsIFrequencyDetectPlayerLineConfig()).Value, 
			_ => 0, 
		};
	}
}

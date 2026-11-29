using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.CsvData;

public class IFrequencyDetectLineConfigBase_UnionUnion
{
	public IFrequencyDetectLineConfigBase_Union Type { get; set; }

	public object Value { get; set; }

	public IFrequencyDetectLineConfigBase_UnionUnion()
	{
		Type = IFrequencyDetectLineConfigBase_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFrequencyDetectLineConfigBaseT AsIFrequencyDetectLineConfigBase()
	{
		return As<IFrequencyDetectLineConfigBaseT>();
	}

	public static IFrequencyDetectLineConfigBase_UnionUnion FromIFrequencyDetectLineConfigBase(IFrequencyDetectLineConfigBaseT _ifrequencydetectlineconfigbase)
	{
		return new IFrequencyDetectLineConfigBase_UnionUnion
		{
			Type = IFrequencyDetectLineConfigBase_Union.IFrequencyDetectLineConfigBase,
			Value = _ifrequencydetectlineconfigbase
		};
	}

	public IFrequencyDetectAiLineConfigT AsIFrequencyDetectAiLineConfig()
	{
		return As<IFrequencyDetectAiLineConfigT>();
	}

	public static IFrequencyDetectLineConfigBase_UnionUnion FromIFrequencyDetectAiLineConfig(IFrequencyDetectAiLineConfigT _ifrequencydetectailineconfig)
	{
		return new IFrequencyDetectLineConfigBase_UnionUnion
		{
			Type = IFrequencyDetectLineConfigBase_Union.IFrequencyDetectAiLineConfig,
			Value = _ifrequencydetectailineconfig
		};
	}

	public IFrequencyDetectPlayerLineConfigT AsIFrequencyDetectPlayerLineConfig()
	{
		return As<IFrequencyDetectPlayerLineConfigT>();
	}

	public static IFrequencyDetectLineConfigBase_UnionUnion FromIFrequencyDetectPlayerLineConfig(IFrequencyDetectPlayerLineConfigT _ifrequencydetectplayerlineconfig)
	{
		return new IFrequencyDetectLineConfigBase_UnionUnion
		{
			Type = IFrequencyDetectLineConfigBase_Union.IFrequencyDetectPlayerLineConfig,
			Value = _ifrequencydetectplayerlineconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFrequencyDetectLineConfigBase_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectLineConfigBase => IFrequencyDetectLineConfigBase.Pack(builder, _o.AsIFrequencyDetectLineConfigBase()).Value, 
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectAiLineConfig => IFrequencyDetectAiLineConfig.Pack(builder, _o.AsIFrequencyDetectAiLineConfig()).Value, 
			IFrequencyDetectLineConfigBase_Union.IFrequencyDetectPlayerLineConfig => IFrequencyDetectPlayerLineConfig.Pack(builder, _o.AsIFrequencyDetectPlayerLineConfig()).Value, 
			_ => 0, 
		};
	}
}

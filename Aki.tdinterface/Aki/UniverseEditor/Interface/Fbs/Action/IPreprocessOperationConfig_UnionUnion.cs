using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IPreprocessOperationConfig_UnionUnion
{
	public IPreprocessOperationConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IPreprocessOperationConfig_UnionUnion()
	{
		Type = IPreprocessOperationConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPreprocessOperationConfigT AsIPreprocessOperationConfig()
	{
		return As<IPreprocessOperationConfigT>();
	}

	public static IPreprocessOperationConfig_UnionUnion FromIPreprocessOperationConfig(IPreprocessOperationConfigT _ipreprocessoperationconfig)
	{
		return new IPreprocessOperationConfig_UnionUnion
		{
			Type = IPreprocessOperationConfig_Union.IPreprocessOperationConfig,
			Value = _ipreprocessoperationconfig
		};
	}

	public IFloatingSubtitleLanguageDiffT AsIFloatingSubtitleLanguageDiff()
	{
		return As<IFloatingSubtitleLanguageDiffT>();
	}

	public static IPreprocessOperationConfig_UnionUnion FromIFloatingSubtitleLanguageDiff(IFloatingSubtitleLanguageDiffT _ifloatingsubtitlelanguagediff)
	{
		return new IPreprocessOperationConfig_UnionUnion
		{
			Type = IPreprocessOperationConfig_Union.IFloatingSubtitleLanguageDiff,
			Value = _ifloatingsubtitlelanguagediff
		};
	}

	public static int Pack(FlatBufferBuilder builder, IPreprocessOperationConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IPreprocessOperationConfig_Union.IPreprocessOperationConfig => IPreprocessOperationConfig.Pack(builder, _o.AsIPreprocessOperationConfig()).Value, 
			IPreprocessOperationConfig_Union.IFloatingSubtitleLanguageDiff => IFloatingSubtitleLanguageDiff.Pack(builder, _o.AsIFloatingSubtitleLanguageDiff()).Value, 
			_ => 0, 
		};
	}
}

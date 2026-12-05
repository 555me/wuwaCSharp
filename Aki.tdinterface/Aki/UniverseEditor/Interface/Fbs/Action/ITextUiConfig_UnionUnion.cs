using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ITextUiConfig_UnionUnion
{
	public ITextUiConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ITextUiConfig_UnionUnion()
	{
		Type = ITextUiConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITextUiConfigT AsITextUiConfig()
	{
		return As<ITextUiConfigT>();
	}

	public static ITextUiConfig_UnionUnion FromITextUiConfig(ITextUiConfigT _itextuiconfig)
	{
		return new ITextUiConfig_UnionUnion
		{
			Type = ITextUiConfig_Union.ITextUiConfig,
			Value = _itextuiconfig
		};
	}

	public IAstrologyTextUiConfigT AsIAstrologyTextUiConfig()
	{
		return As<IAstrologyTextUiConfigT>();
	}

	public static ITextUiConfig_UnionUnion FromIAstrologyTextUiConfig(IAstrologyTextUiConfigT _iastrologytextuiconfig)
	{
		return new ITextUiConfig_UnionUnion
		{
			Type = ITextUiConfig_Union.IAstrologyTextUiConfig,
			Value = _iastrologytextuiconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITextUiConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITextUiConfig_Union.ITextUiConfig => ITextUiConfig.Pack(builder, _o.AsITextUiConfig()).Value, 
			ITextUiConfig_Union.IAstrologyTextUiConfig => IAstrologyTextUiConfig.Pack(builder, _o.AsIAstrologyTextUiConfig()).Value, 
			_ => 0, 
		};
	}
}

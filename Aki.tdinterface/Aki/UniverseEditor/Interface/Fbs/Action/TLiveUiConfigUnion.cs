using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiveUiConfigUnion
{
	public TLiveUiConfig Type { get; set; }

	public object Value { get; set; }

	public TLiveUiConfigUnion()
	{
		Type = TLiveUiConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveUiFinishConfigT AsILiveUiFinishConfig()
	{
		return As<ILiveUiFinishConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiFinishConfig(ILiveUiFinishConfigT _iliveuifinishconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiFinishConfig,
			Value = _iliveuifinishconfig
		};
	}

	public ILiveUiHideConfigT AsILiveUiHideConfig()
	{
		return As<ILiveUiHideConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiHideConfig(ILiveUiHideConfigT _iliveuihideconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiHideConfig,
			Value = _iliveuihideconfig
		};
	}

	public ILiveUiPauseConfigT AsILiveUiPauseConfig()
	{
		return As<ILiveUiPauseConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiPauseConfig(ILiveUiPauseConfigT _iliveuipauseconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiPauseConfig,
			Value = _iliveuipauseconfig
		};
	}

	public ILiveUiResumeConfigT AsILiveUiResumeConfig()
	{
		return As<ILiveUiResumeConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiResumeConfig(ILiveUiResumeConfigT _iliveuiresumeconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiResumeConfig,
			Value = _iliveuiresumeconfig
		};
	}

	public ILiveUiShowConfigT AsILiveUiShowConfig()
	{
		return As<ILiveUiShowConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiShowConfig(ILiveUiShowConfigT _iliveuishowconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiShowConfig,
			Value = _iliveuishowconfig
		};
	}

	public ILiveUiStartConfigT AsILiveUiStartConfig()
	{
		return As<ILiveUiStartConfigT>();
	}

	public static TLiveUiConfigUnion FromILiveUiStartConfig(ILiveUiStartConfigT _iliveuistartconfig)
	{
		return new TLiveUiConfigUnion
		{
			Type = TLiveUiConfig.ILiveUiStartConfig,
			Value = _iliveuistartconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiveUiConfigUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiveUiConfig.ILiveUiFinishConfig => ILiveUiFinishConfig.Pack(builder, _o.AsILiveUiFinishConfig()).Value, 
			TLiveUiConfig.ILiveUiHideConfig => ILiveUiHideConfig.Pack(builder, _o.AsILiveUiHideConfig()).Value, 
			TLiveUiConfig.ILiveUiPauseConfig => ILiveUiPauseConfig.Pack(builder, _o.AsILiveUiPauseConfig()).Value, 
			TLiveUiConfig.ILiveUiResumeConfig => ILiveUiResumeConfig.Pack(builder, _o.AsILiveUiResumeConfig()).Value, 
			TLiveUiConfig.ILiveUiShowConfig => ILiveUiShowConfig.Pack(builder, _o.AsILiveUiShowConfig()).Value, 
			TLiveUiConfig.ILiveUiStartConfig => ILiveUiStartConfig.Pack(builder, _o.AsILiveUiStartConfig()).Value, 
			_ => 0, 
		};
	}
}

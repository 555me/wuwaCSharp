using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveUiConfig_UnionUnion
{
	public ILiveUiConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ILiveUiConfig_UnionUnion()
	{
		Type = ILiveUiConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveUiConfigT AsILiveUiConfig()
	{
		return As<ILiveUiConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiConfig(ILiveUiConfigT _iliveuiconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiConfig,
			Value = _iliveuiconfig
		};
	}

	public ILiveUiFinishConfigT AsILiveUiFinishConfig()
	{
		return As<ILiveUiFinishConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiFinishConfig(ILiveUiFinishConfigT _iliveuifinishconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiFinishConfig,
			Value = _iliveuifinishconfig
		};
	}

	public ILiveUiHideConfigT AsILiveUiHideConfig()
	{
		return As<ILiveUiHideConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiHideConfig(ILiveUiHideConfigT _iliveuihideconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiHideConfig,
			Value = _iliveuihideconfig
		};
	}

	public ILiveUiPauseConfigT AsILiveUiPauseConfig()
	{
		return As<ILiveUiPauseConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiPauseConfig(ILiveUiPauseConfigT _iliveuipauseconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiPauseConfig,
			Value = _iliveuipauseconfig
		};
	}

	public ILiveUiResumeConfigT AsILiveUiResumeConfig()
	{
		return As<ILiveUiResumeConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiResumeConfig(ILiveUiResumeConfigT _iliveuiresumeconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiResumeConfig,
			Value = _iliveuiresumeconfig
		};
	}

	public ILiveUiShowConfigT AsILiveUiShowConfig()
	{
		return As<ILiveUiShowConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiShowConfig(ILiveUiShowConfigT _iliveuishowconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiShowConfig,
			Value = _iliveuishowconfig
		};
	}

	public ILiveUiStartConfigT AsILiveUiStartConfig()
	{
		return As<ILiveUiStartConfigT>();
	}

	public static ILiveUiConfig_UnionUnion FromILiveUiStartConfig(ILiveUiStartConfigT _iliveuistartconfig)
	{
		return new ILiveUiConfig_UnionUnion
		{
			Type = ILiveUiConfig_Union.ILiveUiStartConfig,
			Value = _iliveuistartconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiveUiConfig_UnionUnion _o)
	{
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0058: Unknown result type (might be due to invalid IL or missing references)
		//IL_006a: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a0: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiveUiConfig_Union.ILiveUiConfig => ILiveUiConfig.Pack(builder, _o.AsILiveUiConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiFinishConfig => ILiveUiFinishConfig.Pack(builder, _o.AsILiveUiFinishConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiHideConfig => ILiveUiHideConfig.Pack(builder, _o.AsILiveUiHideConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiPauseConfig => ILiveUiPauseConfig.Pack(builder, _o.AsILiveUiPauseConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiResumeConfig => ILiveUiResumeConfig.Pack(builder, _o.AsILiveUiResumeConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiShowConfig => ILiveUiShowConfig.Pack(builder, _o.AsILiveUiShowConfig()).Value, 
			ILiveUiConfig_Union.ILiveUiStartConfig => ILiveUiStartConfig.Pack(builder, _o.AsILiveUiStartConfig()).Value, 
			_ => 0, 
		};
	}
}

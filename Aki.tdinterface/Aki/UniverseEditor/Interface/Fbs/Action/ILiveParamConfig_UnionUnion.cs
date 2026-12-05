using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveParamConfig_UnionUnion
{
	public ILiveParamConfig_Union Type { get; set; }

	public object Value { get; set; }

	public ILiveParamConfig_UnionUnion()
	{
		Type = ILiveParamConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveParamConfigT AsILiveParamConfig()
	{
		return As<ILiveParamConfigT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveParamConfig(ILiveParamConfigT _iliveparamconfig)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveParamConfig,
			Value = _iliveparamconfig
		};
	}

	public ILiveHeatParamT AsILiveHeatParam()
	{
		return As<ILiveHeatParamT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveHeatParam(ILiveHeatParamT _iliveheatparam)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveHeatParam,
			Value = _iliveheatparam
		};
	}

	public ILiveDanmakuIntervalParamT AsILiveDanmakuIntervalParam()
	{
		return As<ILiveDanmakuIntervalParamT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveDanmakuIntervalParam(ILiveDanmakuIntervalParamT _ilivedanmakuintervalparam)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveDanmakuIntervalParam,
			Value = _ilivedanmakuintervalparam
		};
	}

	public ILiveDanmakuTrackCountParamT AsILiveDanmakuTrackCountParam()
	{
		return As<ILiveDanmakuTrackCountParamT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveDanmakuTrackCountParam(ILiveDanmakuTrackCountParamT _ilivedanmakutrackcountparam)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveDanmakuTrackCountParam,
			Value = _ilivedanmakutrackcountparam
		};
	}

	public ILiveForceDanmakuParamT AsILiveForceDanmakuParam()
	{
		return As<ILiveForceDanmakuParamT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveForceDanmakuParam(ILiveForceDanmakuParamT _iliveforcedanmakuparam)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveForceDanmakuParam,
			Value = _iliveforcedanmakuparam
		};
	}

	public ILiveLikeParamT AsILiveLikeParam()
	{
		return As<ILiveLikeParamT>();
	}

	public static ILiveParamConfig_UnionUnion FromILiveLikeParam(ILiveLikeParamT _ilivelikeparam)
	{
		return new ILiveParamConfig_UnionUnion
		{
			Type = ILiveParamConfig_Union.ILiveLikeParam,
			Value = _ilivelikeparam
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiveParamConfig_UnionUnion _o)
	{
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0042: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		//IL_0078: Unknown result type (might be due to invalid IL or missing references)
		//IL_008a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiveParamConfig_Union.ILiveParamConfig => ILiveParamConfig.Pack(builder, _o.AsILiveParamConfig()).Value, 
			ILiveParamConfig_Union.ILiveHeatParam => ILiveHeatParam.Pack(builder, _o.AsILiveHeatParam()).Value, 
			ILiveParamConfig_Union.ILiveDanmakuIntervalParam => ILiveDanmakuIntervalParam.Pack(builder, _o.AsILiveDanmakuIntervalParam()).Value, 
			ILiveParamConfig_Union.ILiveDanmakuTrackCountParam => ILiveDanmakuTrackCountParam.Pack(builder, _o.AsILiveDanmakuTrackCountParam()).Value, 
			ILiveParamConfig_Union.ILiveForceDanmakuParam => ILiveForceDanmakuParam.Pack(builder, _o.AsILiveForceDanmakuParam()).Value, 
			ILiveParamConfig_Union.ILiveLikeParam => ILiveLikeParam.Pack(builder, _o.AsILiveLikeParam()).Value, 
			_ => 0, 
		};
	}
}

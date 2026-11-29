using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiveParamConfigUnion
{
	public TLiveParamConfig Type { get; set; }

	public object Value { get; set; }

	public TLiveParamConfigUnion()
	{
		Type = TLiveParamConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveDanmakuIntervalParamT AsILiveDanmakuIntervalParam()
	{
		return As<ILiveDanmakuIntervalParamT>();
	}

	public static TLiveParamConfigUnion FromILiveDanmakuIntervalParam(ILiveDanmakuIntervalParamT _ilivedanmakuintervalparam)
	{
		return new TLiveParamConfigUnion
		{
			Type = TLiveParamConfig.ILiveDanmakuIntervalParam,
			Value = _ilivedanmakuintervalparam
		};
	}

	public ILiveDanmakuTrackCountParamT AsILiveDanmakuTrackCountParam()
	{
		return As<ILiveDanmakuTrackCountParamT>();
	}

	public static TLiveParamConfigUnion FromILiveDanmakuTrackCountParam(ILiveDanmakuTrackCountParamT _ilivedanmakutrackcountparam)
	{
		return new TLiveParamConfigUnion
		{
			Type = TLiveParamConfig.ILiveDanmakuTrackCountParam,
			Value = _ilivedanmakutrackcountparam
		};
	}

	public ILiveForceDanmakuParamT AsILiveForceDanmakuParam()
	{
		return As<ILiveForceDanmakuParamT>();
	}

	public static TLiveParamConfigUnion FromILiveForceDanmakuParam(ILiveForceDanmakuParamT _iliveforcedanmakuparam)
	{
		return new TLiveParamConfigUnion
		{
			Type = TLiveParamConfig.ILiveForceDanmakuParam,
			Value = _iliveforcedanmakuparam
		};
	}

	public ILiveHeatParamT AsILiveHeatParam()
	{
		return As<ILiveHeatParamT>();
	}

	public static TLiveParamConfigUnion FromILiveHeatParam(ILiveHeatParamT _iliveheatparam)
	{
		return new TLiveParamConfigUnion
		{
			Type = TLiveParamConfig.ILiveHeatParam,
			Value = _iliveheatparam
		};
	}

	public ILiveLikeParamT AsILiveLikeParam()
	{
		return As<ILiveLikeParamT>();
	}

	public static TLiveParamConfigUnion FromILiveLikeParam(ILiveLikeParamT _ilivelikeparam)
	{
		return new TLiveParamConfigUnion
		{
			Type = TLiveParamConfig.ILiveLikeParam,
			Value = _ilivelikeparam
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiveParamConfigUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiveParamConfig.ILiveDanmakuIntervalParam => ILiveDanmakuIntervalParam.Pack(builder, _o.AsILiveDanmakuIntervalParam()).Value, 
			TLiveParamConfig.ILiveDanmakuTrackCountParam => ILiveDanmakuTrackCountParam.Pack(builder, _o.AsILiveDanmakuTrackCountParam()).Value, 
			TLiveParamConfig.ILiveForceDanmakuParam => ILiveForceDanmakuParam.Pack(builder, _o.AsILiveForceDanmakuParam()).Value, 
			TLiveParamConfig.ILiveHeatParam => ILiveHeatParam.Pack(builder, _o.AsILiveHeatParam()).Value, 
			TLiveParamConfig.ILiveLikeParam => ILiveLikeParam.Pack(builder, _o.AsILiveLikeParam()).Value, 
			_ => 0, 
		};
	}
}

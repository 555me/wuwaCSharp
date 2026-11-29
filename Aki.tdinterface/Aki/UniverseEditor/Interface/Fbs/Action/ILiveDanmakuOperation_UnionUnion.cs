using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveDanmakuOperation_UnionUnion
{
	public ILiveDanmakuOperation_Union Type { get; set; }

	public object Value { get; set; }

	public ILiveDanmakuOperation_UnionUnion()
	{
		Type = ILiveDanmakuOperation_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveDanmakuOperationT AsILiveDanmakuOperation()
	{
		return As<ILiveDanmakuOperationT>();
	}

	public static ILiveDanmakuOperation_UnionUnion FromILiveDanmakuOperation(ILiveDanmakuOperationT _ilivedanmakuoperation)
	{
		return new ILiveDanmakuOperation_UnionUnion
		{
			Type = ILiveDanmakuOperation_Union.ILiveDanmakuOperation,
			Value = _ilivedanmakuoperation
		};
	}

	public ILiveLoadDanmakuConfigT AsILiveLoadDanmakuConfig()
	{
		return As<ILiveLoadDanmakuConfigT>();
	}

	public static ILiveDanmakuOperation_UnionUnion FromILiveLoadDanmakuConfig(ILiveLoadDanmakuConfigT _iliveloaddanmakuconfig)
	{
		return new ILiveDanmakuOperation_UnionUnion
		{
			Type = ILiveDanmakuOperation_Union.ILiveLoadDanmakuConfig,
			Value = _iliveloaddanmakuconfig
		};
	}

	public ILiveUnloadDanmakuConfigT AsILiveUnloadDanmakuConfig()
	{
		return As<ILiveUnloadDanmakuConfigT>();
	}

	public static ILiveDanmakuOperation_UnionUnion FromILiveUnloadDanmakuConfig(ILiveUnloadDanmakuConfigT _iliveunloaddanmakuconfig)
	{
		return new ILiveDanmakuOperation_UnionUnion
		{
			Type = ILiveDanmakuOperation_Union.ILiveUnloadDanmakuConfig,
			Value = _iliveunloaddanmakuconfig
		};
	}

	public ILiveStartInteractDanmakuConfigT AsILiveStartInteractDanmakuConfig()
	{
		return As<ILiveStartInteractDanmakuConfigT>();
	}

	public static ILiveDanmakuOperation_UnionUnion FromILiveStartInteractDanmakuConfig(ILiveStartInteractDanmakuConfigT _ilivestartinteractdanmakuconfig)
	{
		return new ILiveDanmakuOperation_UnionUnion
		{
			Type = ILiveDanmakuOperation_Union.ILiveStartInteractDanmakuConfig,
			Value = _ilivestartinteractdanmakuconfig
		};
	}

	public ILiveStopInteractDanmakuConfigT AsILiveStopInteractDanmakuConfig()
	{
		return As<ILiveStopInteractDanmakuConfigT>();
	}

	public static ILiveDanmakuOperation_UnionUnion FromILiveStopInteractDanmakuConfig(ILiveStopInteractDanmakuConfigT _ilivestopinteractdanmakuconfig)
	{
		return new ILiveDanmakuOperation_UnionUnion
		{
			Type = ILiveDanmakuOperation_Union.ILiveStopInteractDanmakuConfig,
			Value = _ilivestopinteractdanmakuconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiveDanmakuOperation_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiveDanmakuOperation_Union.ILiveDanmakuOperation => ILiveDanmakuOperation.Pack(builder, _o.AsILiveDanmakuOperation()).Value, 
			ILiveDanmakuOperation_Union.ILiveLoadDanmakuConfig => ILiveLoadDanmakuConfig.Pack(builder, _o.AsILiveLoadDanmakuConfig()).Value, 
			ILiveDanmakuOperation_Union.ILiveUnloadDanmakuConfig => ILiveUnloadDanmakuConfig.Pack(builder, _o.AsILiveUnloadDanmakuConfig()).Value, 
			ILiveDanmakuOperation_Union.ILiveStartInteractDanmakuConfig => ILiveStartInteractDanmakuConfig.Pack(builder, _o.AsILiveStartInteractDanmakuConfig()).Value, 
			ILiveDanmakuOperation_Union.ILiveStopInteractDanmakuConfig => ILiveStopInteractDanmakuConfig.Pack(builder, _o.AsILiveStopInteractDanmakuConfig()).Value, 
			_ => 0, 
		};
	}
}

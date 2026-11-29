using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiveDanmakuOperationUnion
{
	public TLiveDanmakuOperation Type { get; set; }

	public object Value { get; set; }

	public TLiveDanmakuOperationUnion()
	{
		Type = TLiveDanmakuOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveLoadDanmakuConfigT AsILiveLoadDanmakuConfig()
	{
		return As<ILiveLoadDanmakuConfigT>();
	}

	public static TLiveDanmakuOperationUnion FromILiveLoadDanmakuConfig(ILiveLoadDanmakuConfigT _iliveloaddanmakuconfig)
	{
		return new TLiveDanmakuOperationUnion
		{
			Type = TLiveDanmakuOperation.ILiveLoadDanmakuConfig,
			Value = _iliveloaddanmakuconfig
		};
	}

	public ILiveStartInteractDanmakuConfigT AsILiveStartInteractDanmakuConfig()
	{
		return As<ILiveStartInteractDanmakuConfigT>();
	}

	public static TLiveDanmakuOperationUnion FromILiveStartInteractDanmakuConfig(ILiveStartInteractDanmakuConfigT _ilivestartinteractdanmakuconfig)
	{
		return new TLiveDanmakuOperationUnion
		{
			Type = TLiveDanmakuOperation.ILiveStartInteractDanmakuConfig,
			Value = _ilivestartinteractdanmakuconfig
		};
	}

	public ILiveStopInteractDanmakuConfigT AsILiveStopInteractDanmakuConfig()
	{
		return As<ILiveStopInteractDanmakuConfigT>();
	}

	public static TLiveDanmakuOperationUnion FromILiveStopInteractDanmakuConfig(ILiveStopInteractDanmakuConfigT _ilivestopinteractdanmakuconfig)
	{
		return new TLiveDanmakuOperationUnion
		{
			Type = TLiveDanmakuOperation.ILiveStopInteractDanmakuConfig,
			Value = _ilivestopinteractdanmakuconfig
		};
	}

	public ILiveUnloadDanmakuConfigT AsILiveUnloadDanmakuConfig()
	{
		return As<ILiveUnloadDanmakuConfigT>();
	}

	public static TLiveDanmakuOperationUnion FromILiveUnloadDanmakuConfig(ILiveUnloadDanmakuConfigT _iliveunloaddanmakuconfig)
	{
		return new TLiveDanmakuOperationUnion
		{
			Type = TLiveDanmakuOperation.ILiveUnloadDanmakuConfig,
			Value = _iliveunloaddanmakuconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiveDanmakuOperationUnion _o)
	{
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiveDanmakuOperation.ILiveLoadDanmakuConfig => ILiveLoadDanmakuConfig.Pack(builder, _o.AsILiveLoadDanmakuConfig()).Value, 
			TLiveDanmakuOperation.ILiveStartInteractDanmakuConfig => ILiveStartInteractDanmakuConfig.Pack(builder, _o.AsILiveStartInteractDanmakuConfig()).Value, 
			TLiveDanmakuOperation.ILiveStopInteractDanmakuConfig => ILiveStopInteractDanmakuConfig.Pack(builder, _o.AsILiveStopInteractDanmakuConfig()).Value, 
			TLiveDanmakuOperation.ILiveUnloadDanmakuConfig => ILiveUnloadDanmakuConfig.Pack(builder, _o.AsILiveUnloadDanmakuConfig()).Value, 
			_ => 0, 
		};
	}
}

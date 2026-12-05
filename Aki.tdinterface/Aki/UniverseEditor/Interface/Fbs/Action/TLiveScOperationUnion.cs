using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TLiveScOperationUnion
{
	public TLiveScOperation Type { get; set; }

	public object Value { get; set; }

	public TLiveScOperationUnion()
	{
		Type = TLiveScOperation.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveClearScConfigT AsILiveClearScConfig()
	{
		return As<ILiveClearScConfigT>();
	}

	public static TLiveScOperationUnion FromILiveClearScConfig(ILiveClearScConfigT _iliveclearscconfig)
	{
		return new TLiveScOperationUnion
		{
			Type = TLiveScOperation.ILiveClearScConfig,
			Value = _iliveclearscconfig
		};
	}

	public ILiveSendScConfigT AsILiveSendScConfig()
	{
		return As<ILiveSendScConfigT>();
	}

	public static TLiveScOperationUnion FromILiveSendScConfig(ILiveSendScConfigT _ilivesendscconfig)
	{
		return new TLiveScOperationUnion
		{
			Type = TLiveScOperation.ILiveSendScConfig,
			Value = _ilivesendscconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, TLiveScOperationUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TLiveScOperation.ILiveClearScConfig => ILiveClearScConfig.Pack(builder, _o.AsILiveClearScConfig()).Value, 
			TLiveScOperation.ILiveSendScConfig => ILiveSendScConfig.Pack(builder, _o.AsILiveSendScConfig()).Value, 
			_ => 0, 
		};
	}
}

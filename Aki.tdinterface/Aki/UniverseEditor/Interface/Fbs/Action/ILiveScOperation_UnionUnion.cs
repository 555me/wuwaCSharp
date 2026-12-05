using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class ILiveScOperation_UnionUnion
{
	public ILiveScOperation_Union Type { get; set; }

	public object Value { get; set; }

	public ILiveScOperation_UnionUnion()
	{
		Type = ILiveScOperation_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ILiveScOperationT AsILiveScOperation()
	{
		return As<ILiveScOperationT>();
	}

	public static ILiveScOperation_UnionUnion FromILiveScOperation(ILiveScOperationT _ilivescoperation)
	{
		return new ILiveScOperation_UnionUnion
		{
			Type = ILiveScOperation_Union.ILiveScOperation,
			Value = _ilivescoperation
		};
	}

	public ILiveSendScConfigT AsILiveSendScConfig()
	{
		return As<ILiveSendScConfigT>();
	}

	public static ILiveScOperation_UnionUnion FromILiveSendScConfig(ILiveSendScConfigT _ilivesendscconfig)
	{
		return new ILiveScOperation_UnionUnion
		{
			Type = ILiveScOperation_Union.ILiveSendScConfig,
			Value = _ilivesendscconfig
		};
	}

	public ILiveClearScConfigT AsILiveClearScConfig()
	{
		return As<ILiveClearScConfigT>();
	}

	public static ILiveScOperation_UnionUnion FromILiveClearScConfig(ILiveClearScConfigT _iliveclearscconfig)
	{
		return new ILiveScOperation_UnionUnion
		{
			Type = ILiveScOperation_Union.ILiveClearScConfig,
			Value = _iliveclearscconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, ILiveScOperation_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ILiveScOperation_Union.ILiveScOperation => ILiveScOperation.Pack(builder, _o.AsILiveScOperation()).Value, 
			ILiveScOperation_Union.ILiveSendScConfig => ILiveSendScConfig.Pack(builder, _o.AsILiveSendScConfig()).Value, 
			ILiveScOperation_Union.ILiveClearScConfig => ILiveClearScConfig.Pack(builder, _o.AsILiveClearScConfig()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class TGroupFinishConfigUnion
{
	public TGroupFinishConfig Type { get; set; }

	public object Value { get; set; }

	public TGroupFinishConfigUnion()
	{
		Type = TGroupFinishConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupFinishDestroyT AsIGroupFinishDestroy()
	{
		return As<IGroupFinishDestroyT>();
	}

	public static TGroupFinishConfigUnion FromIGroupFinishDestroy(IGroupFinishDestroyT _igroupfinishdestroy)
	{
		return new TGroupFinishConfigUnion
		{
			Type = TGroupFinishConfig.IGroupFinishDestroy,
			Value = _igroupfinishdestroy
		};
	}

	public IGroupFinishSilenceT AsIGroupFinishSilence()
	{
		return As<IGroupFinishSilenceT>();
	}

	public static TGroupFinishConfigUnion FromIGroupFinishSilence(IGroupFinishSilenceT _igroupfinishsilence)
	{
		return new TGroupFinishConfigUnion
		{
			Type = TGroupFinishConfig.IGroupFinishSilence,
			Value = _igroupfinishsilence
		};
	}

	public static int Pack(FlatBufferBuilder builder, TGroupFinishConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TGroupFinishConfig.IGroupFinishDestroy => IGroupFinishDestroy.Pack(builder, _o.AsIGroupFinishDestroy()).Value, 
			TGroupFinishConfig.IGroupFinishSilence => IGroupFinishSilence.Pack(builder, _o.AsIGroupFinishSilence()).Value, 
			_ => 0, 
		};
	}
}

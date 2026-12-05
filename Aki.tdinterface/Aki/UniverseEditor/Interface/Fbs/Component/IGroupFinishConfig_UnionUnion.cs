using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IGroupFinishConfig_UnionUnion
{
	public IGroupFinishConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IGroupFinishConfig_UnionUnion()
	{
		Type = IGroupFinishConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IGroupFinishConfigT AsIGroupFinishConfig()
	{
		return As<IGroupFinishConfigT>();
	}

	public static IGroupFinishConfig_UnionUnion FromIGroupFinishConfig(IGroupFinishConfigT _igroupfinishconfig)
	{
		return new IGroupFinishConfig_UnionUnion
		{
			Type = IGroupFinishConfig_Union.IGroupFinishConfig,
			Value = _igroupfinishconfig
		};
	}

	public IGroupFinishSilenceT AsIGroupFinishSilence()
	{
		return As<IGroupFinishSilenceT>();
	}

	public static IGroupFinishConfig_UnionUnion FromIGroupFinishSilence(IGroupFinishSilenceT _igroupfinishsilence)
	{
		return new IGroupFinishConfig_UnionUnion
		{
			Type = IGroupFinishConfig_Union.IGroupFinishSilence,
			Value = _igroupfinishsilence
		};
	}

	public IGroupFinishDestroyT AsIGroupFinishDestroy()
	{
		return As<IGroupFinishDestroyT>();
	}

	public static IGroupFinishConfig_UnionUnion FromIGroupFinishDestroy(IGroupFinishDestroyT _igroupfinishdestroy)
	{
		return new IGroupFinishConfig_UnionUnion
		{
			Type = IGroupFinishConfig_Union.IGroupFinishDestroy,
			Value = _igroupfinishdestroy
		};
	}

	public static int Pack(FlatBufferBuilder builder, IGroupFinishConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IGroupFinishConfig_Union.IGroupFinishConfig => IGroupFinishConfig.Pack(builder, _o.AsIGroupFinishConfig()).Value, 
			IGroupFinishConfig_Union.IGroupFinishSilence => IGroupFinishSilence.Pack(builder, _o.AsIGroupFinishSilence()).Value, 
			IGroupFinishConfig_Union.IGroupFinishDestroy => IGroupFinishDestroy.Pack(builder, _o.AsIGroupFinishDestroy()).Value, 
			_ => 0, 
		};
	}
}

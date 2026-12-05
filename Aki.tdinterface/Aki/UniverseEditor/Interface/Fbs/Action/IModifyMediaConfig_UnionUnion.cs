using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IModifyMediaConfig_UnionUnion
{
	public IModifyMediaConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IModifyMediaConfig_UnionUnion()
	{
		Type = IModifyMediaConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IModifyMediaConfigT AsIModifyMediaConfig()
	{
		return As<IModifyMediaConfigT>();
	}

	public static IModifyMediaConfig_UnionUnion FromIModifyMediaConfig(IModifyMediaConfigT _imodifymediaconfig)
	{
		return new IModifyMediaConfig_UnionUnion
		{
			Type = IModifyMediaConfig_Union.IModifyMediaConfig,
			Value = _imodifymediaconfig
		};
	}

	public IChangeMediaPlayDaT AsIChangeMediaPlayDa()
	{
		return As<IChangeMediaPlayDaT>();
	}

	public static IModifyMediaConfig_UnionUnion FromIChangeMediaPlayDa(IChangeMediaPlayDaT _ichangemediaplayda)
	{
		return new IModifyMediaConfig_UnionUnion
		{
			Type = IModifyMediaConfig_Union.IChangeMediaPlayDa,
			Value = _ichangemediaplayda
		};
	}

	public static int Pack(FlatBufferBuilder builder, IModifyMediaConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IModifyMediaConfig_Union.IModifyMediaConfig => IModifyMediaConfig.Pack(builder, _o.AsIModifyMediaConfig()).Value, 
			IModifyMediaConfig_Union.IChangeMediaPlayDa => IChangeMediaPlayDa.Pack(builder, _o.AsIChangeMediaPlayDa()).Value, 
			_ => 0, 
		};
	}
}

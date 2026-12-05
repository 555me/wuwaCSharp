using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public class IFollowDecorationConfig_UnionUnion
{
	public IFollowDecorationConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IFollowDecorationConfig_UnionUnion()
	{
		Type = IFollowDecorationConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IFollowDecorationConfigT AsIFollowDecorationConfig()
	{
		return As<IFollowDecorationConfigT>();
	}

	public static IFollowDecorationConfig_UnionUnion FromIFollowDecorationConfig(IFollowDecorationConfigT _ifollowdecorationconfig)
	{
		return new IFollowDecorationConfig_UnionUnion
		{
			Type = IFollowDecorationConfig_Union.IFollowDecorationConfig,
			Value = _ifollowdecorationconfig
		};
	}

	public IFollowDecorationChairConfigT AsIFollowDecorationChairConfig()
	{
		return As<IFollowDecorationChairConfigT>();
	}

	public static IFollowDecorationConfig_UnionUnion FromIFollowDecorationChairConfig(IFollowDecorationChairConfigT _ifollowdecorationchairconfig)
	{
		return new IFollowDecorationConfig_UnionUnion
		{
			Type = IFollowDecorationConfig_Union.IFollowDecorationChairConfig,
			Value = _ifollowdecorationchairconfig
		};
	}

	public static int Pack(FlatBufferBuilder builder, IFollowDecorationConfig_UnionUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IFollowDecorationConfig_Union.IFollowDecorationConfig => IFollowDecorationConfig.Pack(builder, _o.AsIFollowDecorationConfig()).Value, 
			IFollowDecorationConfig_Union.IFollowDecorationChairConfig => IFollowDecorationChairConfig.Pack(builder, _o.AsIFollowDecorationChairConfig()).Value, 
			_ => 0, 
		};
	}
}

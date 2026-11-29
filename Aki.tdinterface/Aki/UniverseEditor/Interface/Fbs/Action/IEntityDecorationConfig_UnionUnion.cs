using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IEntityDecorationConfig_UnionUnion
{
	public IEntityDecorationConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IEntityDecorationConfig_UnionUnion()
	{
		Type = IEntityDecorationConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IEntityDecorationConfigT AsIEntityDecorationConfig()
	{
		return As<IEntityDecorationConfigT>();
	}

	public static IEntityDecorationConfig_UnionUnion FromIEntityDecorationConfig(IEntityDecorationConfigT _ientitydecorationconfig)
	{
		return new IEntityDecorationConfig_UnionUnion
		{
			Type = IEntityDecorationConfig_Union.IEntityDecorationConfig,
			Value = _ientitydecorationconfig
		};
	}

	public IAddEntityDecorationT AsIAddEntityDecoration()
	{
		return As<IAddEntityDecorationT>();
	}

	public static IEntityDecorationConfig_UnionUnion FromIAddEntityDecoration(IAddEntityDecorationT _iaddentitydecoration)
	{
		return new IEntityDecorationConfig_UnionUnion
		{
			Type = IEntityDecorationConfig_Union.IAddEntityDecoration,
			Value = _iaddentitydecoration
		};
	}

	public IRemoveEntityDecorationT AsIRemoveEntityDecoration()
	{
		return As<IRemoveEntityDecorationT>();
	}

	public static IEntityDecorationConfig_UnionUnion FromIRemoveEntityDecoration(IRemoveEntityDecorationT _iremoveentitydecoration)
	{
		return new IEntityDecorationConfig_UnionUnion
		{
			Type = IEntityDecorationConfig_Union.IRemoveEntityDecoration,
			Value = _iremoveentitydecoration
		};
	}

	public static int Pack(FlatBufferBuilder builder, IEntityDecorationConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IEntityDecorationConfig_Union.IEntityDecorationConfig => IEntityDecorationConfig.Pack(builder, _o.AsIEntityDecorationConfig()).Value, 
			IEntityDecorationConfig_Union.IAddEntityDecoration => IAddEntityDecoration.Pack(builder, _o.AsIAddEntityDecoration()).Value, 
			IEntityDecorationConfig_Union.IRemoveEntityDecoration => IRemoveEntityDecoration.Pack(builder, _o.AsIRemoveEntityDecoration()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class IResetEntityConfig_UnionUnion
{
	public IResetEntityConfig_Union Type { get; set; }

	public object Value { get; set; }

	public IResetEntityConfig_UnionUnion()
	{
		Type = IResetEntityConfig_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IResetEntityConfigT AsIResetEntityConfig()
	{
		return As<IResetEntityConfigT>();
	}

	public static IResetEntityConfig_UnionUnion FromIResetEntityConfig(IResetEntityConfigT _iresetentityconfig)
	{
		return new IResetEntityConfig_UnionUnion
		{
			Type = IResetEntityConfig_Union.IResetEntityConfig,
			Value = _iresetentityconfig
		};
	}

	public IResetTeleControlEntityT AsIResetTeleControlEntity()
	{
		return As<IResetTeleControlEntityT>();
	}

	public static IResetEntityConfig_UnionUnion FromIResetTeleControlEntity(IResetTeleControlEntityT _iresettelecontrolentity)
	{
		return new IResetEntityConfig_UnionUnion
		{
			Type = IResetEntityConfig_Union.IResetTeleControlEntity,
			Value = _iresettelecontrolentity
		};
	}

	public IJigsawItemEntityT AsIJigsawItemEntity()
	{
		return As<IJigsawItemEntityT>();
	}

	public static IResetEntityConfig_UnionUnion FromIJigsawItemEntity(IJigsawItemEntityT _ijigsawitementity)
	{
		return new IResetEntityConfig_UnionUnion
		{
			Type = IResetEntityConfig_Union.IJigsawItemEntity,
			Value = _ijigsawitementity
		};
	}

	public static int Pack(FlatBufferBuilder builder, IResetEntityConfig_UnionUnion _o)
	{
		//IL_0024: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0048: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			IResetEntityConfig_Union.IResetEntityConfig => IResetEntityConfig.Pack(builder, _o.AsIResetEntityConfig()).Value, 
			IResetEntityConfig_Union.IResetTeleControlEntity => IResetTeleControlEntity.Pack(builder, _o.AsIResetTeleControlEntity()).Value, 
			IResetEntityConfig_Union.IJigsawItemEntity => IJigsawItemEntity.Pack(builder, _o.AsIJigsawItemEntity()).Value, 
			_ => 0, 
		};
	}
}

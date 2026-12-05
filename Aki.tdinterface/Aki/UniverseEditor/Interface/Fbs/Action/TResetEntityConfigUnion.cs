using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TResetEntityConfigUnion
{
	public TResetEntityConfig Type { get; set; }

	public object Value { get; set; }

	public TResetEntityConfigUnion()
	{
		Type = TResetEntityConfig.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IJigsawItemEntityT AsIJigsawItemEntity()
	{
		return As<IJigsawItemEntityT>();
	}

	public static TResetEntityConfigUnion FromIJigsawItemEntity(IJigsawItemEntityT _ijigsawitementity)
	{
		return new TResetEntityConfigUnion
		{
			Type = TResetEntityConfig.IJigsawItemEntity,
			Value = _ijigsawitementity
		};
	}

	public IResetTeleControlEntityT AsIResetTeleControlEntity()
	{
		return As<IResetTeleControlEntityT>();
	}

	public static TResetEntityConfigUnion FromIResetTeleControlEntity(IResetTeleControlEntityT _iresettelecontrolentity)
	{
		return new TResetEntityConfigUnion
		{
			Type = TResetEntityConfig.IResetTeleControlEntity,
			Value = _iresettelecontrolentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, TResetEntityConfigUnion _o)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002a: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TResetEntityConfig.IJigsawItemEntity => IJigsawItemEntity.Pack(builder, _o.AsIJigsawItemEntity()).Value, 
			TResetEntityConfig.IResetTeleControlEntity => IResetTeleControlEntity.Pack(builder, _o.AsIResetTeleControlEntity()).Value, 
			_ => 0, 
		};
	}
}

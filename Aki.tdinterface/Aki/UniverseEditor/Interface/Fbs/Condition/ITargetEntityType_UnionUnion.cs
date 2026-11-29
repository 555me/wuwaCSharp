using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public class ITargetEntityType_UnionUnion
{
	public ITargetEntityType_Union Type { get; set; }

	public object Value { get; set; }

	public ITargetEntityType_UnionUnion()
	{
		Type = ITargetEntityType_Union.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public ITargetEntityTypeT AsITargetEntityType()
	{
		return As<ITargetEntityTypeT>();
	}

	public static ITargetEntityType_UnionUnion FromITargetEntityType(ITargetEntityTypeT _itargetentitytype)
	{
		return new ITargetEntityType_UnionUnion
		{
			Type = ITargetEntityType_Union.ITargetEntityType,
			Value = _itargetentitytype
		};
	}

	public ITargetEntityT AsITargetEntity()
	{
		return As<ITargetEntityT>();
	}

	public static ITargetEntityType_UnionUnion FromITargetEntity(ITargetEntityT _itargetentity)
	{
		return new ITargetEntityType_UnionUnion
		{
			Type = ITargetEntityType_Union.ITargetEntity,
			Value = _itargetentity
		};
	}

	public ISelfEntityT AsISelfEntity()
	{
		return As<ISelfEntityT>();
	}

	public static ITargetEntityType_UnionUnion FromISelfEntity(ISelfEntityT _iselfentity)
	{
		return new ITargetEntityType_UnionUnion
		{
			Type = ITargetEntityType_Union.ISelfEntity,
			Value = _iselfentity
		};
	}

	public ITriggeredEntityT AsITriggeredEntity()
	{
		return As<ITriggeredEntityT>();
	}

	public static ITargetEntityType_UnionUnion FromITriggeredEntity(ITriggeredEntityT _itriggeredentity)
	{
		return new ITargetEntityType_UnionUnion
		{
			Type = ITargetEntityType_Union.ITriggeredEntity,
			Value = _itriggeredentity
		};
	}

	public IPlayerEntityT AsIPlayerEntity()
	{
		return As<IPlayerEntityT>();
	}

	public static ITargetEntityType_UnionUnion FromIPlayerEntity(IPlayerEntityT _iplayerentity)
	{
		return new ITargetEntityType_UnionUnion
		{
			Type = ITargetEntityType_Union.IPlayerEntity,
			Value = _iplayerentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, ITargetEntityType_UnionUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			ITargetEntityType_Union.ITargetEntityType => ITargetEntityType.Pack(builder, _o.AsITargetEntityType()).Value, 
			ITargetEntityType_Union.ITargetEntity => ITargetEntity.Pack(builder, _o.AsITargetEntity()).Value, 
			ITargetEntityType_Union.ISelfEntity => ISelfEntity.Pack(builder, _o.AsISelfEntity()).Value, 
			ITargetEntityType_Union.ITriggeredEntity => ITriggeredEntity.Pack(builder, _o.AsITriggeredEntity()).Value, 
			ITargetEntityType_Union.IPlayerEntity => IPlayerEntity.Pack(builder, _o.AsIPlayerEntity()).Value, 
			_ => 0, 
		};
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public class TTargetEntityUnion
{
	public TTargetEntity Type { get; set; }

	public object Value { get; set; }

	public TTargetEntityUnion()
	{
		Type = TTargetEntity.NONE;
		Value = null;
	}

	public T As<T>() where T : class
	{
		return Value as T;
	}

	public IPlayerEntityT AsIPlayerEntity()
	{
		return As<IPlayerEntityT>();
	}

	public static TTargetEntityUnion FromIPlayerEntity(IPlayerEntityT _iplayerentity)
	{
		return new TTargetEntityUnion
		{
			Type = TTargetEntity.IPlayerEntity,
			Value = _iplayerentity
		};
	}

	public ISelfEntityT AsISelfEntity()
	{
		return As<ISelfEntityT>();
	}

	public static TTargetEntityUnion FromISelfEntity(ISelfEntityT _iselfentity)
	{
		return new TTargetEntityUnion
		{
			Type = TTargetEntity.ISelfEntity,
			Value = _iselfentity
		};
	}

	public ITargetEntityT AsITargetEntity()
	{
		return As<ITargetEntityT>();
	}

	public static TTargetEntityUnion FromITargetEntity(ITargetEntityT _itargetentity)
	{
		return new TTargetEntityUnion
		{
			Type = TTargetEntity.ITargetEntity,
			Value = _itargetentity
		};
	}

	public ITriggeredEntityT AsITriggeredEntity()
	{
		return As<ITriggeredEntityT>();
	}

	public static TTargetEntityUnion FromITriggeredEntity(ITriggeredEntityT _itriggeredentity)
	{
		return new TTargetEntityUnion
		{
			Type = TTargetEntity.ITriggeredEntity,
			Value = _itriggeredentity
		};
	}

	public IVehicleEntityT AsIVehicleEntity()
	{
		return As<IVehicleEntityT>();
	}

	public static TTargetEntityUnion FromIVehicleEntity(IVehicleEntityT _ivehicleentity)
	{
		return new TTargetEntityUnion
		{
			Type = TTargetEntity.IVehicleEntity,
			Value = _ivehicleentity
		};
	}

	public static int Pack(FlatBufferBuilder builder, TTargetEntityUnion _o)
	{
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0050: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0074: Unknown result type (might be due to invalid IL or missing references)
		return _o.Type switch
		{
			TTargetEntity.IPlayerEntity => IPlayerEntity.Pack(builder, _o.AsIPlayerEntity()).Value, 
			TTargetEntity.ISelfEntity => ISelfEntity.Pack(builder, _o.AsISelfEntity()).Value, 
			TTargetEntity.ITargetEntity => ITargetEntity.Pack(builder, _o.AsITargetEntity()).Value, 
			TTargetEntity.ITriggeredEntity => ITriggeredEntity.Pack(builder, _o.AsITriggeredEntity()).Value, 
			TTargetEntity.IVehicleEntity => IVehicleEntity.Pack(builder, _o.AsIVehicleEntity()).Value, 
			_ => 0, 
		};
	}
}

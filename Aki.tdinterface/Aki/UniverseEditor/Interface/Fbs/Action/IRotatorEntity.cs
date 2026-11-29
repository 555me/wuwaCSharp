using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRotatorEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TTargetEntity EntityType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRotatorEntity GetRootAsIRotatorEntity(ByteBuffer _bb)
	{
		return GetRootAsIRotatorEntity(_bb, default);
	}

	public static IRotatorEntity GetRootAsIRotatorEntity(ByteBuffer _bb, IRotatorEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRotatorEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Entity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity EntityAsIPlayerEntity()
	{
		return this.Entity<IPlayerEntity>().Value;
	}

	public ISelfEntity EntityAsISelfEntity()
	{
		return this.Entity<ISelfEntity>().Value;
	}

	public ITargetEntity EntityAsITargetEntity()
	{
		return this.Entity<ITargetEntity>().Value;
	}

	public ITriggeredEntity EntityAsITriggeredEntity()
	{
		return this.Entity<ITriggeredEntity>().Value;
	}

	public IVehicleEntity EntityAsIVehicleEntity()
	{
		return this.Entity<IVehicleEntity>().Value;
	}

	public static Offset<IRotatorEntity> CreateIRotatorEntity(FlatBufferBuilder builder, TTargetEntity Entity_type = TTargetEntity.NONE, int EntityOffset = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddEntity(builder, EntityOffset);
		AddEntityType(builder, Entity_type);
		return EndIRotatorEntity(builder);
	}

	public static void StartIRotatorEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddEntityType(FlatBufferBuilder builder, TTargetEntity entityType)
	{
		builder.AddByte(0, (byte)entityType, (byte)0);
	}

	public static void AddEntity(FlatBufferBuilder builder, int entityOffset)
	{
		builder.AddOffset(1, entityOffset, 0);
	}

	public static Offset<IRotatorEntity> EndIRotatorEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRotatorEntity>(builder.EndTable());
	}

	public IRotatorEntityT UnPack()
	{
		IRotatorEntityT rotatorEntityT = new IRotatorEntityT();
		UnPackTo(rotatorEntityT);
		return rotatorEntityT;
	}

	public void UnPackTo(IRotatorEntityT _o)
	{
		_o.Entity = new TTargetEntityUnion();
		_o.Entity.Type = EntityType;
		switch (EntityType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.Entity.Value = (this.Entity<IPlayerEntity>().HasValue ? this.Entity<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.Entity.Value = (this.Entity<ISelfEntity>().HasValue ? this.Entity<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.Entity.Value = (this.Entity<ITargetEntity>().HasValue ? this.Entity<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.Entity.Value = (this.Entity<ITriggeredEntity>().HasValue ? this.Entity<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.Entity.Value = (this.Entity<IVehicleEntity>().HasValue ? this.Entity<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IRotatorEntity> Pack(FlatBufferBuilder builder, IRotatorEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity entity_type = ((_o.Entity != null) ? _o.Entity.Type : TTargetEntity.NONE);
		int entityOffset = ((_o.Entity != null) ? TTargetEntityUnion.Pack(builder, _o.Entity) : 0);
		return CreateIRotatorEntity(builder, entity_type, entityOffset);
	}
}

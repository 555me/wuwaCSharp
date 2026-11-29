using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenLevelQte : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EOpenQteType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EOpenQteType.PanelQte;
			}
			return (EOpenQteType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity LevelQteEntityType
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IOpenLevelQte GetRootAsIOpenLevelQte(ByteBuffer _bb)
	{
		return GetRootAsIOpenLevelQte(_bb, default);
	}

	public static IOpenLevelQte GetRootAsIOpenLevelQte(ByteBuffer _bb, IOpenLevelQte obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenLevelQte __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? LevelQteEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity LevelQteEntityAsIPlayerEntity()
	{
		return this.LevelQteEntity<IPlayerEntity>().Value;
	}

	public ISelfEntity LevelQteEntityAsISelfEntity()
	{
		return this.LevelQteEntity<ISelfEntity>().Value;
	}

	public ITargetEntity LevelQteEntityAsITargetEntity()
	{
		return this.LevelQteEntity<ITargetEntity>().Value;
	}

	public ITriggeredEntity LevelQteEntityAsITriggeredEntity()
	{
		return this.LevelQteEntity<ITriggeredEntity>().Value;
	}

	public IVehicleEntity LevelQteEntityAsIVehicleEntity()
	{
		return this.LevelQteEntity<IVehicleEntity>().Value;
	}

	public static Offset<IOpenLevelQte> CreateIOpenLevelQte(FlatBufferBuilder builder, EOpenQteType Type = EOpenQteType.PanelQte, TTargetEntity LevelQteEntity_type = TTargetEntity.NONE, int LevelQteEntityOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddLevelQteEntity(builder, LevelQteEntityOffset);
		AddLevelQteEntityType(builder, LevelQteEntity_type);
		AddType(builder, Type);
		return EndIOpenLevelQte(builder);
	}

	public static void StartIOpenLevelQte(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EOpenQteType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddLevelQteEntityType(FlatBufferBuilder builder, TTargetEntity levelQteEntityType)
	{
		builder.AddByte(1, (byte)levelQteEntityType, (byte)0);
	}

	public static void AddLevelQteEntity(FlatBufferBuilder builder, int levelQteEntityOffset)
	{
		builder.AddOffset(2, levelQteEntityOffset, 0);
	}

	public static Offset<IOpenLevelQte> EndIOpenLevelQte(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IOpenLevelQte>(builder.EndTable());
	}

	public IOpenLevelQteT UnPack()
	{
		IOpenLevelQteT openLevelQteT = new IOpenLevelQteT();
		UnPackTo(openLevelQteT);
		return openLevelQteT;
	}

	public void UnPackTo(IOpenLevelQteT _o)
	{
		_o.Type = Type;
		_o.LevelQteEntity = new TTargetEntityUnion();
		_o.LevelQteEntity.Type = LevelQteEntityType;
		switch (LevelQteEntityType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.LevelQteEntity.Value = (this.LevelQteEntity<IPlayerEntity>().HasValue ? this.LevelQteEntity<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.LevelQteEntity.Value = (this.LevelQteEntity<ISelfEntity>().HasValue ? this.LevelQteEntity<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.LevelQteEntity.Value = (this.LevelQteEntity<ITargetEntity>().HasValue ? this.LevelQteEntity<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.LevelQteEntity.Value = (this.LevelQteEntity<ITriggeredEntity>().HasValue ? this.LevelQteEntity<ITriggeredEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.IVehicleEntity:
			_o.LevelQteEntity.Value = (this.LevelQteEntity<IVehicleEntity>().HasValue ? this.LevelQteEntity<IVehicleEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IOpenLevelQte> Pack(FlatBufferBuilder builder, IOpenLevelQteT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity levelQteEntity_type = ((_o.LevelQteEntity != null) ? _o.LevelQteEntity.Type : TTargetEntity.NONE);
		int levelQteEntityOffset = ((_o.LevelQteEntity != null) ? TTargetEntityUnion.Pack(builder, _o.LevelQteEntity) : 0);
		return CreateIOpenLevelQte(builder, _o.Type, levelQteEntity_type, levelQteEntityOffset);
	}
}

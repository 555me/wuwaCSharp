using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICheckTargetEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECheckEntity Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECheckEntity.OnlinePlayer;
			}
			return (ECheckEntity)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetEntityType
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

	public static ICheckTargetEntity GetRootAsICheckTargetEntity(ByteBuffer _bb)
	{
		return GetRootAsICheckTargetEntity(_bb, default);
	}

	public static ICheckTargetEntity GetRootAsICheckTargetEntity(ByteBuffer _bb, ICheckTargetEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckTargetEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TargetEntity<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetEntityAsIPlayerEntity()
	{
		return this.TargetEntity<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetEntityAsISelfEntity()
	{
		return this.TargetEntity<ISelfEntity>().Value;
	}

	public ITargetEntity TargetEntityAsITargetEntity()
	{
		return this.TargetEntity<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetEntityAsITriggeredEntity()
	{
		return this.TargetEntity<ITriggeredEntity>().Value;
	}

	public static Offset<ICheckTargetEntity> CreateICheckTargetEntity(FlatBufferBuilder builder, ECheckEntity Type = ECheckEntity.OnlinePlayer, TTargetEntity TargetEntity_type = TTargetEntity.NONE, int TargetEntityOffset = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddTargetEntity(builder, TargetEntityOffset);
		AddTargetEntityType(builder, TargetEntity_type);
		AddType(builder, Type);
		return EndICheckTargetEntity(builder);
	}

	public static void StartICheckTargetEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECheckEntity type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddTargetEntityType(FlatBufferBuilder builder, TTargetEntity targetEntityType)
	{
		builder.AddByte(1, (byte)targetEntityType, (byte)0);
	}

	public static void AddTargetEntity(FlatBufferBuilder builder, int targetEntityOffset)
	{
		builder.AddOffset(2, targetEntityOffset, 0);
	}

	public static Offset<ICheckTargetEntity> EndICheckTargetEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckTargetEntity>(builder.EndTable());
	}

	public ICheckTargetEntityT UnPack()
	{
		ICheckTargetEntityT checkTargetEntityT = new ICheckTargetEntityT();
		UnPackTo(checkTargetEntityT);
		return checkTargetEntityT;
	}

	public void UnPackTo(ICheckTargetEntityT _o)
	{
		_o.Type = Type;
		_o.TargetEntity = new TTargetEntityUnion();
		_o.TargetEntity.Type = TargetEntityType;
		switch (TargetEntityType)
		{
		case TTargetEntity.IPlayerEntity:
			_o.TargetEntity.Value = (this.TargetEntity<IPlayerEntity>().HasValue ? this.TargetEntity<IPlayerEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ISelfEntity:
			_o.TargetEntity.Value = (this.TargetEntity<ISelfEntity>().HasValue ? this.TargetEntity<ISelfEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITargetEntity:
			_o.TargetEntity.Value = (this.TargetEntity<ITargetEntity>().HasValue ? this.TargetEntity<ITargetEntity>().Value.UnPack() : null);
			break;
		case TTargetEntity.ITriggeredEntity:
			_o.TargetEntity.Value = (this.TargetEntity<ITriggeredEntity>().HasValue ? this.TargetEntity<ITriggeredEntity>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<ICheckTargetEntity> Pack(FlatBufferBuilder builder, ICheckTargetEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TTargetEntity targetEntity_type = ((_o.TargetEntity != null) ? _o.TargetEntity.Type : TTargetEntity.NONE);
		int targetEntityOffset = ((_o.TargetEntity != null) ? TTargetEntityUnion.Pack(builder, _o.TargetEntity) : 0);
		return CreateICheckTargetEntity(builder, _o.Type, targetEntity_type, targetEntityOffset);
	}
}

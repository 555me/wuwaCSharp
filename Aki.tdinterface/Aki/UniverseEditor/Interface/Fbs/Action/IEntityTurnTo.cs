using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntityTurnTo : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntityId
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TActorTurnToData TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TActorTurnToData.NONE;
			}
			return (TActorTurnToData)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool UseLookAtForSmallAngle
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntityTurnTo GetRootAsIEntityTurnTo(ByteBuffer _bb)
	{
		return GetRootAsIEntityTurnTo(_bb, default);
	}

	public static IEntityTurnTo GetRootAsIEntityTurnTo(ByteBuffer _bb, IEntityTurnTo obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntityTurnTo __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorTurnToEmptyData TargetAsIActorTurnToEmptyData()
	{
		return this.Target<IActorTurnToEmptyData>().Value;
	}

	public IActorTurnToEntityData TargetAsIActorTurnToEntityData()
	{
		return this.Target<IActorTurnToEntityData>().Value;
	}

	public IActorTurnToPlayerData TargetAsIActorTurnToPlayerData()
	{
		return this.Target<IActorTurnToPlayerData>().Value;
	}

	public IActorTurnToPositionData TargetAsIActorTurnToPositionData()
	{
		return this.Target<IActorTurnToPositionData>().Value;
	}

	public IActorTurnToTalkerData TargetAsIActorTurnToTalkerData()
	{
		return this.Target<IActorTurnToTalkerData>().Value;
	}

	public static Offset<IEntityTurnTo> CreateIEntityTurnTo(FlatBufferBuilder builder, int EntityId = 0, TActorTurnToData Target_type = TActorTurnToData.NONE, int TargetOffset = 0, bool UseLookAtForSmallAngle = false, byte NullMask = 0)
	{
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddTarget(builder, TargetOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddUseLookAtForSmallAngle(builder, UseLookAtForSmallAngle);
		AddTargetType(builder, Target_type);
		return EndIEntityTurnTo(builder);
	}

	public static void StartIEntityTurnTo(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddTargetType(FlatBufferBuilder builder, TActorTurnToData targetType)
	{
		builder.AddByte(1, (byte)targetType, (byte)0);
	}

	public static void AddTarget(FlatBufferBuilder builder, int targetOffset)
	{
		builder.AddOffset(2, targetOffset, 0);
	}

	public static void AddUseLookAtForSmallAngle(FlatBufferBuilder builder, bool useLookAtForSmallAngle)
	{
		builder.AddBool(3, useLookAtForSmallAngle, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IEntityTurnTo> EndIEntityTurnTo(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntityTurnTo>(builder.EndTable());
	}

	public IEntityTurnToT UnPack()
	{
		IEntityTurnToT entityTurnToT = new IEntityTurnToT();
		UnPackTo(entityTurnToT);
		return entityTurnToT;
	}

	public void UnPackTo(IEntityTurnToT _o)
	{
		_o.EntityId = EntityId;
		_o.Target = new TActorTurnToDataUnion();
		_o.Target.Type = TargetType;
		switch (TargetType)
		{
		case TActorTurnToData.IActorTurnToEmptyData:
			_o.Target.Value = (this.Target<IActorTurnToEmptyData>().HasValue ? this.Target<IActorTurnToEmptyData>().Value.UnPack() : null);
			break;
		case TActorTurnToData.IActorTurnToEntityData:
			_o.Target.Value = (this.Target<IActorTurnToEntityData>().HasValue ? this.Target<IActorTurnToEntityData>().Value.UnPack() : null);
			break;
		case TActorTurnToData.IActorTurnToPlayerData:
			_o.Target.Value = (this.Target<IActorTurnToPlayerData>().HasValue ? this.Target<IActorTurnToPlayerData>().Value.UnPack() : null);
			break;
		case TActorTurnToData.IActorTurnToPositionData:
			_o.Target.Value = (this.Target<IActorTurnToPositionData>().HasValue ? this.Target<IActorTurnToPositionData>().Value.UnPack() : null);
			break;
		case TActorTurnToData.IActorTurnToTalkerData:
			_o.Target.Value = (this.Target<IActorTurnToTalkerData>().HasValue ? this.Target<IActorTurnToTalkerData>().Value.UnPack() : null);
			break;
		}
		_o.UseLookAtForSmallAngle = UseLookAtForSmallAngle;
		_o.NullMask = NullMask;
	}

	public static Offset<IEntityTurnTo> Pack(FlatBufferBuilder builder, IEntityTurnToT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0051: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TActorTurnToData target_type = ((_o.Target != null) ? _o.Target.Type : TActorTurnToData.NONE);
		int targetOffset = ((_o.Target != null) ? TActorTurnToDataUnion.Pack(builder, _o.Target) : 0);
		return CreateIEntityTurnTo(builder, _o.EntityId, target_type, targetOffset, _o.UseLookAtForSmallAngle, _o.NullMask);
	}
}

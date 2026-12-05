using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IChangeLiftTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool IsSelf
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TLiftMoveType MoveTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TLiftMoveType.NONE;
			}
			return (TLiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Location
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IChangeLiftTarget GetRootAsIChangeLiftTarget(ByteBuffer _bb)
	{
		return GetRootAsIChangeLiftTarget(_bb, default);
	}

	public static IChangeLiftTarget GetRootAsIChangeLiftTarget(ByteBuffer _bb, IChangeLiftTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IChangeLiftTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ILiftMoveTypeCircular MoveTypeAsILiftMoveTypeCircular()
	{
		return this.MoveType<ILiftMoveTypeCircular>().Value;
	}

	public ILiftMoveTypeCustomSpeed MoveTypeAsILiftMoveTypeCustomSpeed()
	{
		return this.MoveType<ILiftMoveTypeCustomSpeed>().Value;
	}

	public ILiftMoveTypeDefault MoveTypeAsILiftMoveTypeDefault()
	{
		return this.MoveType<ILiftMoveTypeDefault>().Value;
	}

	public ILiftMoveTypeTeleport MoveTypeAsILiftMoveTypeTeleport()
	{
		return this.MoveType<ILiftMoveTypeTeleport>().Value;
	}

	public static Offset<IChangeLiftTarget> CreateIChangeLiftTarget(FlatBufferBuilder builder, bool IsSelf = false, TLiftMoveType MoveType_type = TLiftMoveType.NONE, int MoveTypeOffset = 0, int EntityId = 0, int Location = 0, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddLocation(builder, Location);
		AddEntityId(builder, EntityId);
		AddMoveType(builder, MoveTypeOffset);
		AddNullMask(builder, NullMask);
		AddMoveTypeType(builder, MoveType_type);
		AddIsSelf(builder, IsSelf);
		return EndIChangeLiftTarget(builder);
	}

	public static void StartIChangeLiftTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddIsSelf(FlatBufferBuilder builder, bool isSelf)
	{
		builder.AddBool(0, isSelf, false);
	}

	public static void AddMoveTypeType(FlatBufferBuilder builder, TLiftMoveType moveTypeType)
	{
		builder.AddByte(1, (byte)moveTypeType, (byte)0);
	}

	public static void AddMoveType(FlatBufferBuilder builder, int moveTypeOffset)
	{
		builder.AddOffset(2, moveTypeOffset, 0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(3, entityId, 0);
	}

	public static void AddLocation(FlatBufferBuilder builder, int location)
	{
		builder.AddInt(4, location, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IChangeLiftTarget> EndIChangeLiftTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IChangeLiftTarget>(builder.EndTable());
	}

	public IChangeLiftTargetT UnPack()
	{
		IChangeLiftTargetT changeLiftTargetT = new IChangeLiftTargetT();
		UnPackTo(changeLiftTargetT);
		return changeLiftTargetT;
	}

	public void UnPackTo(IChangeLiftTargetT _o)
	{
		_o.IsSelf = IsSelf;
		_o.MoveType = new TLiftMoveTypeUnion();
		_o.MoveType.Type = MoveTypeType;
		switch (MoveTypeType)
		{
		case TLiftMoveType.ILiftMoveTypeCircular:
			_o.MoveType.Value = (this.MoveType<ILiftMoveTypeCircular>().HasValue ? this.MoveType<ILiftMoveTypeCircular>().Value.UnPack() : null);
			break;
		case TLiftMoveType.ILiftMoveTypeCustomSpeed:
			_o.MoveType.Value = (this.MoveType<ILiftMoveTypeCustomSpeed>().HasValue ? this.MoveType<ILiftMoveTypeCustomSpeed>().Value.UnPack() : null);
			break;
		case TLiftMoveType.ILiftMoveTypeDefault:
			_o.MoveType.Value = (this.MoveType<ILiftMoveTypeDefault>().HasValue ? this.MoveType<ILiftMoveTypeDefault>().Value.UnPack() : null);
			break;
		case TLiftMoveType.ILiftMoveTypeTeleport:
			_o.MoveType.Value = (this.MoveType<ILiftMoveTypeTeleport>().HasValue ? this.MoveType<ILiftMoveTypeTeleport>().Value.UnPack() : null);
			break;
		}
		_o.EntityId = EntityId;
		_o.Location = Location;
		_o.NullMask = NullMask;
	}

	public static Offset<IChangeLiftTarget> Pack(FlatBufferBuilder builder, IChangeLiftTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TLiftMoveType moveType_type = ((_o.MoveType != null) ? _o.MoveType.Type : TLiftMoveType.NONE);
		int moveTypeOffset = ((_o.MoveType != null) ? TLiftMoveTypeUnion.Pack(builder, _o.MoveType) : 0);
		return CreateIChangeLiftTarget(builder, _o.IsSelf, moveType_type, moveTypeOffset, _o.EntityId, _o.Location, _o.NullMask);
	}
}

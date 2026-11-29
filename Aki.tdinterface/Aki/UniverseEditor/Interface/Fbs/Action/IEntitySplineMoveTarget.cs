using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IEntitySplineMoveTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveTargetType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveTargetType.Entity;
			}
			return (ESplineMoveTargetType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int EntityId
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public TMoveDriveMode MoveDriveModeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMoveDriveMode.NONE;
			}
			return (TMoveDriveMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IEntitySplineMoveTarget GetRootAsIEntitySplineMoveTarget(ByteBuffer _bb)
	{
		return GetRootAsIEntitySplineMoveTarget(_bb, default);
	}

	public static IEntitySplineMoveTarget GetRootAsIEntitySplineMoveTarget(ByteBuffer _bb, IEntitySplineMoveTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IEntitySplineMoveTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveDriveMode<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInputDrivenMoveDriveMode MoveDriveModeAsIInputDrivenMoveDriveMode()
	{
		return this.MoveDriveMode<IInputDrivenMoveDriveMode>().Value;
	}

	public IPositionDrivenMoveDriveMode MoveDriveModeAsIPositionDrivenMoveDriveMode()
	{
		return this.MoveDriveMode<IPositionDrivenMoveDriveMode>().Value;
	}

	public static Offset<IEntitySplineMoveTarget> CreateIEntitySplineMoveTarget(FlatBufferBuilder builder, ESplineMoveTargetType Type = ESplineMoveTargetType.Entity, int EntityId = 0, TMoveDriveMode MoveDriveMode_type = TMoveDriveMode.NONE, int MoveDriveModeOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveDriveMode(builder, MoveDriveModeOffset);
		AddEntityId(builder, EntityId);
		AddMoveDriveModeType(builder, MoveDriveMode_type);
		AddType(builder, Type);
		return EndIEntitySplineMoveTarget(builder);
	}

	public static void StartIEntitySplineMoveTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMoveTargetType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddMoveDriveModeType(FlatBufferBuilder builder, TMoveDriveMode moveDriveModeType)
	{
		builder.AddByte(2, (byte)moveDriveModeType, (byte)0);
	}

	public static void AddMoveDriveMode(FlatBufferBuilder builder, int moveDriveModeOffset)
	{
		builder.AddOffset(3, moveDriveModeOffset, 0);
	}

	public static Offset<IEntitySplineMoveTarget> EndIEntitySplineMoveTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IEntitySplineMoveTarget>(builder.EndTable());
	}

	public IEntitySplineMoveTargetT UnPack()
	{
		IEntitySplineMoveTargetT entitySplineMoveTargetT = new IEntitySplineMoveTargetT();
		UnPackTo(entitySplineMoveTargetT);
		return entitySplineMoveTargetT;
	}

	public void UnPackTo(IEntitySplineMoveTargetT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.MoveDriveMode = new TMoveDriveModeUnion();
		_o.MoveDriveMode.Type = MoveDriveModeType;
		switch (MoveDriveModeType)
		{
		case TMoveDriveMode.IInputDrivenMoveDriveMode:
			_o.MoveDriveMode.Value = (this.MoveDriveMode<IInputDrivenMoveDriveMode>().HasValue ? this.MoveDriveMode<IInputDrivenMoveDriveMode>().Value.UnPack() : null);
			break;
		case TMoveDriveMode.IPositionDrivenMoveDriveMode:
			_o.MoveDriveMode.Value = (this.MoveDriveMode<IPositionDrivenMoveDriveMode>().HasValue ? this.MoveDriveMode<IPositionDrivenMoveDriveMode>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IEntitySplineMoveTarget> Pack(FlatBufferBuilder builder, IEntitySplineMoveTargetT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMoveDriveMode moveDriveMode_type = ((_o.MoveDriveMode != null) ? _o.MoveDriveMode.Type : TMoveDriveMode.NONE);
		int moveDriveModeOffset = ((_o.MoveDriveMode != null) ? TMoveDriveModeUnion.Pack(builder, _o.MoveDriveMode) : 0);
		return CreateIEntitySplineMoveTarget(builder, _o.Type, _o.EntityId, moveDriveMode_type, moveDriveModeOffset);
	}
}

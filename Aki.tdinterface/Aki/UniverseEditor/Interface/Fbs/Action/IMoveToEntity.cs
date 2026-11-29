using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveToEntity : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EMoveSceneItemType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EMoveSceneItemType.MoveToPoint;
			}
			return (EMoveSceneItemType)__p.bb.Get(num + __p.bb_pos);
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

	public TMoveToPointType MoveMotionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMoveToPointType.NONE;
			}
			return (TMoveToPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMoveToEntity GetRootAsIMoveToEntity(ByteBuffer _bb)
	{
		return GetRootAsIMoveToEntity(_bb, default);
	}

	public static IMoveToEntity GetRootAsIMoveToEntity(ByteBuffer _bb, IMoveToEntity obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveToEntity __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveMotion<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IUniformMotion MoveMotionAsIUniformMotion()
	{
		return this.MoveMotion<IUniformMotion>().Value;
	}

	public IVariableMotion MoveMotionAsIVariableMotion()
	{
		return this.MoveMotion<IVariableMotion>().Value;
	}

	public static Offset<IMoveToEntity> CreateIMoveToEntity(FlatBufferBuilder builder, EMoveSceneItemType Type = EMoveSceneItemType.MoveToPoint, int EntityId = 0, TMoveToPointType MoveMotion_type = TMoveToPointType.NONE, int MoveMotionOffset = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddMoveMotion(builder, MoveMotionOffset);
		AddEntityId(builder, EntityId);
		AddMoveMotionType(builder, MoveMotion_type);
		AddType(builder, Type);
		return EndIMoveToEntity(builder);
	}

	public static void StartIMoveToEntity(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EMoveSceneItemType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(1, entityId, 0);
	}

	public static void AddMoveMotionType(FlatBufferBuilder builder, TMoveToPointType moveMotionType)
	{
		builder.AddByte(2, (byte)moveMotionType, (byte)0);
	}

	public static void AddMoveMotion(FlatBufferBuilder builder, int moveMotionOffset)
	{
		builder.AddOffset(3, moveMotionOffset, 0);
	}

	public static Offset<IMoveToEntity> EndIMoveToEntity(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveToEntity>(builder.EndTable());
	}

	public IMoveToEntityT UnPack()
	{
		IMoveToEntityT moveToEntityT = new IMoveToEntityT();
		UnPackTo(moveToEntityT);
		return moveToEntityT;
	}

	public void UnPackTo(IMoveToEntityT _o)
	{
		_o.Type = Type;
		_o.EntityId = EntityId;
		_o.MoveMotion = new TMoveToPointTypeUnion();
		_o.MoveMotion.Type = MoveMotionType;
		switch (MoveMotionType)
		{
		case TMoveToPointType.IUniformMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IUniformMotion>().HasValue ? this.MoveMotion<IUniformMotion>().Value.UnPack() : null);
			break;
		case TMoveToPointType.IVariableMotion:
			_o.MoveMotion.Value = (this.MoveMotion<IVariableMotion>().HasValue ? this.MoveMotion<IVariableMotion>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IMoveToEntity> Pack(FlatBufferBuilder builder, IMoveToEntityT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMoveToPointType moveMotion_type = ((_o.MoveMotion != null) ? _o.MoveMotion.Type : TMoveToPointType.NONE);
		int moveMotionOffset = ((_o.MoveMotion != null) ? TMoveToPointTypeUnion.Pack(builder, _o.MoveMotion) : 0);
		return CreateIMoveToEntity(builder, _o.Type, _o.EntityId, moveMotion_type, moveMotionOffset);
	}
}

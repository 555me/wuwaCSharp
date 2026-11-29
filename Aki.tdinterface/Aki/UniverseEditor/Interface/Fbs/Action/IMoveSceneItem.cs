using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveSceneItem : IFlatbufferObject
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

	public bool StopBeforeMove
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TMoveSceneItem MoveConfigType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TMoveSceneItem.NONE;
			}
			return (TMoveSceneItem)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool BypassClientResponse
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IMoveSceneItem GetRootAsIMoveSceneItem(ByteBuffer _bb)
	{
		return GetRootAsIMoveSceneItem(_bb, default);
	}

	public static IMoveSceneItem GetRootAsIMoveSceneItem(ByteBuffer _bb, IMoveSceneItem obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveSceneItem __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICycleMoveToPoints MoveConfigAsICycleMoveToPoints()
	{
		return this.MoveConfig<ICycleMoveToPoints>().Value;
	}

	public IMoveToEntity MoveConfigAsIMoveToEntity()
	{
		return this.MoveConfig<IMoveToEntity>().Value;
	}

	public IMoveToPoint MoveConfigAsIMoveToPoint()
	{
		return this.MoveConfig<IMoveToPoint>().Value;
	}

	public IMoveToRelativePosition MoveConfigAsIMoveToRelativePosition()
	{
		return this.MoveConfig<IMoveToRelativePosition>().Value;
	}

	public static Offset<IMoveSceneItem> CreateIMoveSceneItem(FlatBufferBuilder builder, int EntityId = 0, bool StopBeforeMove = false, TMoveSceneItem MoveConfig_type = TMoveSceneItem.NONE, int MoveConfigOffset = 0, bool BypassClientResponse = false, byte NullMask = 0)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMoveConfig(builder, MoveConfigOffset);
		AddEntityId(builder, EntityId);
		AddNullMask(builder, NullMask);
		AddBypassClientResponse(builder, BypassClientResponse);
		AddMoveConfigType(builder, MoveConfig_type);
		AddStopBeforeMove(builder, StopBeforeMove);
		return EndIMoveSceneItem(builder);
	}

	public static void StartIMoveSceneItem(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddEntityId(FlatBufferBuilder builder, int entityId)
	{
		builder.AddInt(0, entityId, 0);
	}

	public static void AddStopBeforeMove(FlatBufferBuilder builder, bool stopBeforeMove)
	{
		builder.AddBool(1, stopBeforeMove, false);
	}

	public static void AddMoveConfigType(FlatBufferBuilder builder, TMoveSceneItem moveConfigType)
	{
		builder.AddByte(2, (byte)moveConfigType, (byte)0);
	}

	public static void AddMoveConfig(FlatBufferBuilder builder, int moveConfigOffset)
	{
		builder.AddOffset(3, moveConfigOffset, 0);
	}

	public static void AddBypassClientResponse(FlatBufferBuilder builder, bool bypassClientResponse)
	{
		builder.AddBool(4, bypassClientResponse, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IMoveSceneItem> EndIMoveSceneItem(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveSceneItem>(builder.EndTable());
	}

	public IMoveSceneItemT UnPack()
	{
		IMoveSceneItemT moveSceneItemT = new IMoveSceneItemT();
		UnPackTo(moveSceneItemT);
		return moveSceneItemT;
	}

	public void UnPackTo(IMoveSceneItemT _o)
	{
		_o.EntityId = EntityId;
		_o.StopBeforeMove = StopBeforeMove;
		_o.MoveConfig = new TMoveSceneItemUnion();
		_o.MoveConfig.Type = MoveConfigType;
		switch (MoveConfigType)
		{
		case TMoveSceneItem.ICycleMoveToPoints:
			_o.MoveConfig.Value = (this.MoveConfig<ICycleMoveToPoints>().HasValue ? this.MoveConfig<ICycleMoveToPoints>().Value.UnPack() : null);
			break;
		case TMoveSceneItem.IMoveToEntity:
			_o.MoveConfig.Value = (this.MoveConfig<IMoveToEntity>().HasValue ? this.MoveConfig<IMoveToEntity>().Value.UnPack() : null);
			break;
		case TMoveSceneItem.IMoveToPoint:
			_o.MoveConfig.Value = (this.MoveConfig<IMoveToPoint>().HasValue ? this.MoveConfig<IMoveToPoint>().Value.UnPack() : null);
			break;
		case TMoveSceneItem.IMoveToRelativePosition:
			_o.MoveConfig.Value = (this.MoveConfig<IMoveToRelativePosition>().HasValue ? this.MoveConfig<IMoveToRelativePosition>().Value.UnPack() : null);
			break;
		}
		_o.BypassClientResponse = BypassClientResponse;
		_o.NullMask = NullMask;
	}

	public static Offset<IMoveSceneItem> Pack(FlatBufferBuilder builder, IMoveSceneItemT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TMoveSceneItem moveConfig_type = ((_o.MoveConfig != null) ? _o.MoveConfig.Type : TMoveSceneItem.NONE);
		int moveConfigOffset = ((_o.MoveConfig != null) ? TMoveSceneItemUnion.Pack(builder, _o.MoveConfig) : 0);
		return CreateIMoveSceneItem(builder, _o.EntityId, _o.StopBeforeMove, moveConfig_type, moveConfigOffset, _o.BypassClientResponse, _o.NullMask);
	}
}

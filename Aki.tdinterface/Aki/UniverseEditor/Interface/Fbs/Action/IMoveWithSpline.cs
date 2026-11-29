using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSplineMoveTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSplineMoveTarget.NONE;
			}
			return (TSplineMoveTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public ICheckClimb? CheckClimb
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckClimb).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMoveOnWallConfig? MoveOnWallConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMoveOnWallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMoveSpeed MoveState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EMoveSpeed.None;
			}
			return (EMoveSpeed)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StartPointIndex
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndPointIndex
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsFollowStrictly
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsForceToFirstPoint
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLookDir
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public INpcFollowConfig? NpcFollow
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(INpcFollowConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool NpcCollisionEnabled
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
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

	public static IMoveWithSpline GetRootAsIMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsIMoveWithSpline(_bb, default);
	}

	public static IMoveWithSpline GetRootAsIMoveWithSpline(ByteBuffer _bb, IMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterSplineMoveTarget MoveTargetAsIAssistCharacterSplineMoveTarget()
	{
		return this.MoveTarget<IAssistCharacterSplineMoveTarget>().Value;
	}

	public IEntitySplineMoveTarget MoveTargetAsIEntitySplineMoveTarget()
	{
		return this.MoveTarget<IEntitySplineMoveTarget>().Value;
	}

	public IPlayerSplineMoveTarget MoveTargetAsIPlayerSplineMoveTarget()
	{
		return this.MoveTarget<IPlayerSplineMoveTarget>().Value;
	}

	public static Offset<IMoveWithSpline> CreateIMoveWithSpline(FlatBufferBuilder builder, TSplineMoveTarget MoveTarget_type = TSplineMoveTarget.NONE, int MoveTargetOffset = 0, int SplineEntityId = 0, Offset<ICheckClimb> CheckClimbOffset = default(Offset<ICheckClimb>), Offset<IMoveOnWallConfig> MoveOnWallConfigOffset = default(Offset<IMoveOnWallConfig>), EMoveSpeed MoveState = EMoveSpeed.None, int StartPointIndex = 0, int EndPointIndex = 0, bool IsFollowStrictly = false, bool IsForceToFirstPoint = false, bool IsLookDir = false, Offset<INpcFollowConfig> NpcFollowOffset = default(Offset<INpcFollowConfig>), bool NpcCollisionEnabled = false, byte NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(14);
		AddNpcFollow(builder, NpcFollowOffset);
		AddEndPointIndex(builder, EndPointIndex);
		AddStartPointIndex(builder, StartPointIndex);
		AddMoveOnWallConfig(builder, MoveOnWallConfigOffset);
		AddCheckClimb(builder, CheckClimbOffset);
		AddSplineEntityId(builder, SplineEntityId);
		AddMoveTarget(builder, MoveTargetOffset);
		AddNullMask(builder, NullMask);
		AddNpcCollisionEnabled(builder, NpcCollisionEnabled);
		AddIsLookDir(builder, IsLookDir);
		AddIsForceToFirstPoint(builder, IsForceToFirstPoint);
		AddIsFollowStrictly(builder, IsFollowStrictly);
		AddMoveState(builder, MoveState);
		AddMoveTargetType(builder, MoveTarget_type);
		return EndIMoveWithSpline(builder);
	}

	public static void StartIMoveWithSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(14);
	}

	public static void AddMoveTargetType(FlatBufferBuilder builder, TSplineMoveTarget moveTargetType)
	{
		builder.AddByte(0, (byte)moveTargetType, (byte)0);
	}

	public static void AddMoveTarget(FlatBufferBuilder builder, int moveTargetOffset)
	{
		builder.AddOffset(1, moveTargetOffset, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(2, splineEntityId, 0);
	}

	public static void AddCheckClimb(FlatBufferBuilder builder, Offset<ICheckClimb> checkClimbOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, checkClimbOffset.Value, 0);
	}

	public static void AddMoveOnWallConfig(FlatBufferBuilder builder, Offset<IMoveOnWallConfig> moveOnWallConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, moveOnWallConfigOffset.Value, 0);
	}

	public static void AddMoveState(FlatBufferBuilder builder, EMoveSpeed moveState)
	{
		builder.AddByte(5, (byte)moveState, (byte)0);
	}

	public static void AddStartPointIndex(FlatBufferBuilder builder, int startPointIndex)
	{
		builder.AddInt(6, startPointIndex, 0);
	}

	public static void AddEndPointIndex(FlatBufferBuilder builder, int endPointIndex)
	{
		builder.AddInt(7, endPointIndex, 0);
	}

	public static void AddIsFollowStrictly(FlatBufferBuilder builder, bool isFollowStrictly)
	{
		builder.AddBool(8, isFollowStrictly, false);
	}

	public static void AddIsForceToFirstPoint(FlatBufferBuilder builder, bool isForceToFirstPoint)
	{
		builder.AddBool(9, isForceToFirstPoint, false);
	}

	public static void AddIsLookDir(FlatBufferBuilder builder, bool isLookDir)
	{
		builder.AddBool(10, isLookDir, false);
	}

	public static void AddNpcFollow(FlatBufferBuilder builder, Offset<INpcFollowConfig> npcFollowOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, npcFollowOffset.Value, 0);
	}

	public static void AddNpcCollisionEnabled(FlatBufferBuilder builder, bool npcCollisionEnabled)
	{
		builder.AddBool(12, npcCollisionEnabled, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(13, nullMask, (byte)0);
	}

	public static Offset<IMoveWithSpline> EndIMoveWithSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMoveWithSpline>(builder.EndTable());
	}

	public IMoveWithSplineT UnPack()
	{
		IMoveWithSplineT moveWithSplineT = new IMoveWithSplineT();
		UnPackTo(moveWithSplineT);
		return moveWithSplineT;
	}

	public void UnPackTo(IMoveWithSplineT _o)
	{
		_o.MoveTarget = new TSplineMoveTargetUnion();
		_o.MoveTarget.Type = MoveTargetType;
		switch (MoveTargetType)
		{
		case TSplineMoveTarget.IAssistCharacterSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<IAssistCharacterSplineMoveTarget>().HasValue ? this.MoveTarget<IAssistCharacterSplineMoveTarget>().Value.UnPack() : null);
			break;
		case TSplineMoveTarget.IEntitySplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<IEntitySplineMoveTarget>().HasValue ? this.MoveTarget<IEntitySplineMoveTarget>().Value.UnPack() : null);
			break;
		case TSplineMoveTarget.IPlayerSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<IPlayerSplineMoveTarget>().HasValue ? this.MoveTarget<IPlayerSplineMoveTarget>().Value.UnPack() : null);
			break;
		}
		_o.SplineEntityId = SplineEntityId;
		_o.CheckClimb = (CheckClimb.HasValue ? CheckClimb.Value.UnPack() : null);
		_o.MoveOnWallConfig = (MoveOnWallConfig.HasValue ? MoveOnWallConfig.Value.UnPack() : null);
		_o.MoveState = MoveState;
		_o.StartPointIndex = StartPointIndex;
		_o.EndPointIndex = EndPointIndex;
		_o.IsFollowStrictly = IsFollowStrictly;
		_o.IsForceToFirstPoint = IsForceToFirstPoint;
		_o.IsLookDir = IsLookDir;
		_o.NpcFollow = (NpcFollow.HasValue ? NpcFollow.Value.UnPack() : null);
		_o.NpcCollisionEnabled = NpcCollisionEnabled;
		_o.NullMask = NullMask;
	}

	public static Offset<IMoveWithSpline> Pack(FlatBufferBuilder builder, IMoveWithSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_005d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ab: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TSplineMoveTarget moveTarget_type = ((_o.MoveTarget != null) ? _o.MoveTarget.Type : TSplineMoveTarget.NONE);
		int moveTargetOffset = ((_o.MoveTarget != null) ? TSplineMoveTargetUnion.Pack(builder, _o.MoveTarget) : 0);
		Offset<ICheckClimb> checkClimbOffset = ((_o.CheckClimb == null) ? default(Offset<ICheckClimb>) : ICheckClimb.Pack(builder, _o.CheckClimb));
		Offset<IMoveOnWallConfig> moveOnWallConfigOffset = ((_o.MoveOnWallConfig == null) ? default(Offset<IMoveOnWallConfig>) : IMoveOnWallConfig.Pack(builder, _o.MoveOnWallConfig));
		Offset<INpcFollowConfig> npcFollowOffset = ((_o.NpcFollow == null) ? default(Offset<INpcFollowConfig>) : INpcFollowConfig.Pack(builder, _o.NpcFollow));
		return CreateIMoveWithSpline(builder, moveTarget_type, moveTargetOffset, _o.SplineEntityId, checkClimbOffset, moveOnWallConfigOffset, _o.MoveState, _o.StartPointIndex, _o.EndPointIndex, _o.IsFollowStrictly, _o.IsForceToFirstPoint, _o.IsLookDir, npcFollowOffset, _o.NpcCollisionEnabled, _o.NullMask);
	}
}

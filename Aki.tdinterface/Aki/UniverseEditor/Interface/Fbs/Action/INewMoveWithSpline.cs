using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INewMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNewSplineMoveTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNewSplineMoveTarget.NONE;
			}
			return (TNewSplineMoveTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFrontAxleTrackingSplineMove? Move
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFrontAxleTrackingSplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SplineEntityId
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

	public int StartPointIndex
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

	public int EndPointIndex
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsStartFromCurrentPos
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsFollowStrictly
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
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

	public static INewMoveWithSpline GetRootAsINewMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsINewMoveWithSpline(_bb, default);
	}

	public static INewMoveWithSpline GetRootAsINewMoveWithSpline(ByteBuffer _bb, INewMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewMoveWithSpline __assign(int _i, ByteBuffer _bb)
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

	public INpcNewSplineMoveTarget MoveTargetAsINpcNewSplineMoveTarget()
	{
		return this.MoveTarget<INpcNewSplineMoveTarget>().Value;
	}

	public IPlayerNewSplineMoveTarget MoveTargetAsIPlayerNewSplineMoveTarget()
	{
		return this.MoveTarget<IPlayerNewSplineMoveTarget>().Value;
	}

	public ISceneItemNewSplineMoveTarget MoveTargetAsISceneItemNewSplineMoveTarget()
	{
		return this.MoveTarget<ISceneItemNewSplineMoveTarget>().Value;
	}

	public IVehicleNewSplineMoveTarget MoveTargetAsIVehicleNewSplineMoveTarget()
	{
		return this.MoveTarget<IVehicleNewSplineMoveTarget>().Value;
	}

	public static Offset<INewMoveWithSpline> CreateINewMoveWithSpline(FlatBufferBuilder builder, TNewSplineMoveTarget MoveTarget_type = TNewSplineMoveTarget.NONE, int MoveTargetOffset = 0, Offset<IFrontAxleTrackingSplineMove> MoveOffset = default(Offset<IFrontAxleTrackingSplineMove>), int SplineEntityId = 0, int StartPointIndex = 0, int EndPointIndex = 0, bool IsStartFromCurrentPos = false, bool IsFollowStrictly = false, byte NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddEndPointIndex(builder, EndPointIndex);
		AddStartPointIndex(builder, StartPointIndex);
		AddSplineEntityId(builder, SplineEntityId);
		AddMove(builder, MoveOffset);
		AddMoveTarget(builder, MoveTargetOffset);
		AddNullMask(builder, NullMask);
		AddIsFollowStrictly(builder, IsFollowStrictly);
		AddIsStartFromCurrentPos(builder, IsStartFromCurrentPos);
		AddMoveTargetType(builder, MoveTarget_type);
		return EndINewMoveWithSpline(builder);
	}

	public static void StartINewMoveWithSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddMoveTargetType(FlatBufferBuilder builder, TNewSplineMoveTarget moveTargetType)
	{
		builder.AddByte(0, (byte)moveTargetType, (byte)0);
	}

	public static void AddMoveTarget(FlatBufferBuilder builder, int moveTargetOffset)
	{
		builder.AddOffset(1, moveTargetOffset, 0);
	}

	public static void AddMove(FlatBufferBuilder builder, Offset<IFrontAxleTrackingSplineMove> moveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, moveOffset.Value, 0);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(3, splineEntityId, 0);
	}

	public static void AddStartPointIndex(FlatBufferBuilder builder, int startPointIndex)
	{
		builder.AddInt(4, startPointIndex, 0);
	}

	public static void AddEndPointIndex(FlatBufferBuilder builder, int endPointIndex)
	{
		builder.AddInt(5, endPointIndex, 0);
	}

	public static void AddIsStartFromCurrentPos(FlatBufferBuilder builder, bool isStartFromCurrentPos)
	{
		builder.AddBool(6, isStartFromCurrentPos, false);
	}

	public static void AddIsFollowStrictly(FlatBufferBuilder builder, bool isFollowStrictly)
	{
		builder.AddBool(7, isFollowStrictly, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<INewMoveWithSpline> EndINewMoveWithSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<INewMoveWithSpline>(builder.EndTable());
	}

	public INewMoveWithSplineT UnPack()
	{
		INewMoveWithSplineT newMoveWithSplineT = new INewMoveWithSplineT();
		UnPackTo(newMoveWithSplineT);
		return newMoveWithSplineT;
	}

	public void UnPackTo(INewMoveWithSplineT _o)
	{
		_o.MoveTarget = new TNewSplineMoveTargetUnion();
		_o.MoveTarget.Type = MoveTargetType;
		switch (MoveTargetType)
		{
		case TNewSplineMoveTarget.INpcNewSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<INpcNewSplineMoveTarget>().HasValue ? this.MoveTarget<INpcNewSplineMoveTarget>().Value.UnPack() : null);
			break;
		case TNewSplineMoveTarget.IPlayerNewSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<IPlayerNewSplineMoveTarget>().HasValue ? this.MoveTarget<IPlayerNewSplineMoveTarget>().Value.UnPack() : null);
			break;
		case TNewSplineMoveTarget.ISceneItemNewSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<ISceneItemNewSplineMoveTarget>().HasValue ? this.MoveTarget<ISceneItemNewSplineMoveTarget>().Value.UnPack() : null);
			break;
		case TNewSplineMoveTarget.IVehicleNewSplineMoveTarget:
			_o.MoveTarget.Value = (this.MoveTarget<IVehicleNewSplineMoveTarget>().HasValue ? this.MoveTarget<IVehicleNewSplineMoveTarget>().Value.UnPack() : null);
			break;
		}
		_o.Move = (Move.HasValue ? Move.Value.UnPack() : null);
		_o.SplineEntityId = SplineEntityId;
		_o.StartPointIndex = StartPointIndex;
		_o.EndPointIndex = EndPointIndex;
		_o.IsStartFromCurrentPos = IsStartFromCurrentPos;
		_o.IsFollowStrictly = IsFollowStrictly;
		_o.NullMask = NullMask;
	}

	public static Offset<INewMoveWithSpline> Pack(FlatBufferBuilder builder, INewMoveWithSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0054: Unknown result type (might be due to invalid IL or missing references)
		//IL_005a: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0060: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		TNewSplineMoveTarget moveTarget_type = ((_o.MoveTarget != null) ? _o.MoveTarget.Type : TNewSplineMoveTarget.NONE);
		int moveTargetOffset = ((_o.MoveTarget != null) ? TNewSplineMoveTargetUnion.Pack(builder, _o.MoveTarget) : 0);
		Offset<IFrontAxleTrackingSplineMove> moveOffset = ((_o.Move == null) ? default(Offset<IFrontAxleTrackingSplineMove>) : IFrontAxleTrackingSplineMove.Pack(builder, _o.Move));
		return CreateINewMoveWithSpline(builder, moveTarget_type, moveTargetOffset, moveOffset, _o.SplineEntityId, _o.StartPointIndex, _o.EndPointIndex, _o.IsStartFromCurrentPos, _o.IsFollowStrictly, _o.NullMask);
	}
}

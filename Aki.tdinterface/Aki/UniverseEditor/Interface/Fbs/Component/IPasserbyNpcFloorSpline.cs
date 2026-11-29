using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcFloorSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int SplineEntityId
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

	public int Floor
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

	public IPasserbyNpcMoveState? MoveState
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcMoveState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IPasserbyNpcFloorSpline GetRootAsIPasserbyNpcFloorSpline(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcFloorSpline(_bb, default);
	}

	public static IPasserbyNpcFloorSpline GetRootAsIPasserbyNpcFloorSpline(ByteBuffer _bb, IPasserbyNpcFloorSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcFloorSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcFloorSpline> CreateIPasserbyNpcFloorSpline(FlatBufferBuilder builder, int SplineEntityId = 0, int Floor = 0, Offset<IPasserbyNpcMoveState> MoveStateOffset = default(Offset<IPasserbyNpcMoveState>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddMoveState(builder, MoveStateOffset);
		AddFloor(builder, Floor);
		AddSplineEntityId(builder, SplineEntityId);
		return EndIPasserbyNpcFloorSpline(builder);
	}

	public static void StartIPasserbyNpcFloorSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(0, splineEntityId, 0);
	}

	public static void AddFloor(FlatBufferBuilder builder, int floor)
	{
		builder.AddInt(1, floor, 0);
	}

	public static void AddMoveState(FlatBufferBuilder builder, Offset<IPasserbyNpcMoveState> moveStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, moveStateOffset.Value, 0);
	}

	public static Offset<IPasserbyNpcFloorSpline> EndIPasserbyNpcFloorSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcFloorSpline>(builder.EndTable());
	}

	public IPasserbyNpcFloorSplineT UnPack()
	{
		IPasserbyNpcFloorSplineT passerbyNpcFloorSplineT = new IPasserbyNpcFloorSplineT();
		UnPackTo(passerbyNpcFloorSplineT);
		return passerbyNpcFloorSplineT;
	}

	public void UnPackTo(IPasserbyNpcFloorSplineT _o)
	{
		_o.SplineEntityId = SplineEntityId;
		_o.Floor = Floor;
		_o.MoveState = (MoveState.HasValue ? MoveState.Value.UnPack() : null);
	}

	public static Offset<IPasserbyNpcFloorSpline> Pack(FlatBufferBuilder builder, IPasserbyNpcFloorSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003a: Unknown result type (might be due to invalid IL or missing references)
		//IL_003b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcMoveState> moveStateOffset = ((_o.MoveState == null) ? default(Offset<IPasserbyNpcMoveState>) : IPasserbyNpcMoveState.Pack(builder, _o.MoveState));
		return CreateIPasserbyNpcFloorSpline(builder, _o.SplineEntityId, _o.Floor, moveStateOffset);
	}
}

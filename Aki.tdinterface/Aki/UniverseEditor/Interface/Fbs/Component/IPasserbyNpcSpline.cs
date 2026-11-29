using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSpline : IFlatbufferObject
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

	public int SpawnWeight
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

	public bool IsLoop
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPasserbyNpcMoveState? MoveState
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcMoveState).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool IsIkEnabled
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

	public static IPasserbyNpcSpline GetRootAsIPasserbyNpcSpline(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSpline(_bb, default);
	}

	public static IPasserbyNpcSpline GetRootAsIPasserbyNpcSpline(ByteBuffer _bb, IPasserbyNpcSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPasserbyNpcSpline> CreateIPasserbyNpcSpline(FlatBufferBuilder builder, int SplineEntityId = 0, int SpawnWeight = 0, bool IsLoop = false, Offset<IPasserbyNpcMoveState> MoveStateOffset = default(Offset<IPasserbyNpcMoveState>), bool IsIkEnabled = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMoveState(builder, MoveStateOffset);
		AddSpawnWeight(builder, SpawnWeight);
		AddSplineEntityId(builder, SplineEntityId);
		AddNullMask(builder, NullMask);
		AddIsIkEnabled(builder, IsIkEnabled);
		AddIsLoop(builder, IsLoop);
		return EndIPasserbyNpcSpline(builder);
	}

	public static void StartIPasserbyNpcSpline(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddSplineEntityId(FlatBufferBuilder builder, int splineEntityId)
	{
		builder.AddInt(0, splineEntityId, 0);
	}

	public static void AddSpawnWeight(FlatBufferBuilder builder, int spawnWeight)
	{
		builder.AddInt(1, spawnWeight, 0);
	}

	public static void AddIsLoop(FlatBufferBuilder builder, bool isLoop)
	{
		builder.AddBool(2, isLoop, false);
	}

	public static void AddMoveState(FlatBufferBuilder builder, Offset<IPasserbyNpcMoveState> moveStateOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, moveStateOffset.Value, 0);
	}

	public static void AddIsIkEnabled(FlatBufferBuilder builder, bool isIkEnabled)
	{
		builder.AddBool(4, isIkEnabled, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<IPasserbyNpcSpline> EndIPasserbyNpcSpline(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPasserbyNpcSpline>(builder.EndTable());
	}

	public IPasserbyNpcSplineT UnPack()
	{
		IPasserbyNpcSplineT passerbyNpcSplineT = new IPasserbyNpcSplineT();
		UnPackTo(passerbyNpcSplineT);
		return passerbyNpcSplineT;
	}

	public void UnPackTo(IPasserbyNpcSplineT _o)
	{
		_o.SplineEntityId = SplineEntityId;
		_o.SpawnWeight = SpawnWeight;
		_o.IsLoop = IsLoop;
		_o.MoveState = (MoveState.HasValue ? MoveState.Value.UnPack() : null);
		_o.IsIkEnabled = IsIkEnabled;
		_o.NullMask = NullMask;
	}

	public static Offset<IPasserbyNpcSpline> Pack(FlatBufferBuilder builder, IPasserbyNpcSplineT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPasserbyNpcMoveState> moveStateOffset = ((_o.MoveState == null) ? default(Offset<IPasserbyNpcMoveState>) : IPasserbyNpcMoveState.Pack(builder, _o.MoveState));
		return CreateIPasserbyNpcSpline(builder, _o.SplineEntityId, _o.SpawnWeight, _o.IsLoop, moveStateOffset, _o.IsIkEnabled, _o.NullMask);
	}
}

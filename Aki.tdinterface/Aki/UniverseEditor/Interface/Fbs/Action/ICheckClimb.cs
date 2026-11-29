using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICheckClimb : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Direction
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Distance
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

	public int FallBackClimbPointId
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(10);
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

	public static ICheckClimb GetRootAsICheckClimb(ByteBuffer _bb)
	{
		return GetRootAsICheckClimb(_bb, default);
	}

	public static ICheckClimb GetRootAsICheckClimb(ByteBuffer _bb, ICheckClimb obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICheckClimb __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICheckClimb> CreateICheckClimb(FlatBufferBuilder builder, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), int Distance = 0, int FallBackClimbPointId = 0, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddFallBackClimbPointId(builder, FallBackClimbPointId);
		AddDistance(builder, Distance);
		AddDirection(builder, DirectionOffset);
		AddNullMask(builder, NullMask);
		return EndICheckClimb(builder);
	}

	public static void StartICheckClimb(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, directionOffset.Value, 0);
	}

	public static void AddDistance(FlatBufferBuilder builder, int distance)
	{
		builder.AddInt(1, distance, 0);
	}

	public static void AddFallBackClimbPointId(FlatBufferBuilder builder, int fallBackClimbPointId)
	{
		builder.AddInt(2, fallBackClimbPointId, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<ICheckClimb> EndICheckClimb(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICheckClimb>(builder.EndTable());
	}

	public ICheckClimbT UnPack()
	{
		ICheckClimbT checkClimbT = new ICheckClimbT();
		UnPackTo(checkClimbT);
		return checkClimbT;
	}

	public void UnPackTo(ICheckClimbT _o)
	{
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.Distance = Distance;
		_o.FallBackClimbPointId = FallBackClimbPointId;
		_o.NullMask = NullMask;
	}

	public static Offset<ICheckClimb> Pack(FlatBufferBuilder builder, ICheckClimbT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0041: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		return CreateICheckClimb(builder, directionOffset, _o.Distance, _o.FallBackClimbPointId, _o.NullMask);
	}
}

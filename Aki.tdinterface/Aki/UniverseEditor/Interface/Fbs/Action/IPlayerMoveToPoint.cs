using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IPlayerMoveToPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Pos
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

	public EMoveToPointType MoveType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EMoveToPointType.Straight;
			}
			return (EMoveToPointType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsExact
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

	public static IPlayerMoveToPoint GetRootAsIPlayerMoveToPoint(ByteBuffer _bb)
	{
		return GetRootAsIPlayerMoveToPoint(_bb, default);
	}

	public static IPlayerMoveToPoint GetRootAsIPlayerMoveToPoint(ByteBuffer _bb, IPlayerMoveToPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPlayerMoveToPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPlayerMoveToPoint> CreateIPlayerMoveToPoint(FlatBufferBuilder builder, Offset<IVectorInfo> PosOffset = default(Offset<IVectorInfo>), EMoveToPointType MoveType = EMoveToPointType.Straight, bool IsExact = false, byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPos(builder, PosOffset);
		AddNullMask(builder, NullMask);
		AddIsExact(builder, IsExact);
		AddMoveType(builder, MoveType);
		return EndIPlayerMoveToPoint(builder);
	}

	public static void StartIPlayerMoveToPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddPos(FlatBufferBuilder builder, Offset<IVectorInfo> posOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, posOffset.Value, 0);
	}

	public static void AddMoveType(FlatBufferBuilder builder, EMoveToPointType moveType)
	{
		builder.AddByte(1, (byte)moveType, (byte)0);
	}

	public static void AddIsExact(FlatBufferBuilder builder, bool isExact)
	{
		builder.AddBool(2, isExact, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPlayerMoveToPoint> EndIPlayerMoveToPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPlayerMoveToPoint>(builder.EndTable());
	}

	public IPlayerMoveToPointT UnPack()
	{
		IPlayerMoveToPointT playerMoveToPointT = new IPlayerMoveToPointT();
		UnPackTo(playerMoveToPointT);
		return playerMoveToPointT;
	}

	public void UnPackTo(IPlayerMoveToPointT _o)
	{
		_o.Pos = (Pos.HasValue ? Pos.Value.UnPack() : null);
		_o.MoveType = MoveType;
		_o.IsExact = IsExact;
		_o.NullMask = NullMask;
	}

	public static Offset<IPlayerMoveToPoint> Pack(FlatBufferBuilder builder, IPlayerMoveToPointT _o)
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
		Offset<IVectorInfo> posOffset = ((_o.Pos == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Pos));
		return CreateIPlayerMoveToPoint(builder, posOffset, _o.MoveType, _o.IsExact, _o.NullMask);
	}
}

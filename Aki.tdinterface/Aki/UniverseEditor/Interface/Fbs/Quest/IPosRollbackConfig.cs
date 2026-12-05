using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Quest;

public struct IPosRollbackConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int RangeEntityId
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

	public int PositionEntityId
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

	public bool GravityFlip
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

	public static IPosRollbackConfig GetRootAsIPosRollbackConfig(ByteBuffer _bb)
	{
		return GetRootAsIPosRollbackConfig(_bb, default);
	}

	public static IPosRollbackConfig GetRootAsIPosRollbackConfig(ByteBuffer _bb, IPosRollbackConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPosRollbackConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IPosRollbackConfig> CreateIPosRollbackConfig(FlatBufferBuilder builder, int RangeEntityId = 0, int PositionEntityId = 0, bool GravityFlip = false, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddPositionEntityId(builder, PositionEntityId);
		AddRangeEntityId(builder, RangeEntityId);
		AddNullMask(builder, NullMask);
		AddGravityFlip(builder, GravityFlip);
		return EndIPosRollbackConfig(builder);
	}

	public static void StartIPosRollbackConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddRangeEntityId(FlatBufferBuilder builder, int rangeEntityId)
	{
		builder.AddInt(0, rangeEntityId, 0);
	}

	public static void AddPositionEntityId(FlatBufferBuilder builder, int positionEntityId)
	{
		builder.AddInt(1, positionEntityId, 0);
	}

	public static void AddGravityFlip(FlatBufferBuilder builder, bool gravityFlip)
	{
		builder.AddBool(2, gravityFlip, false);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IPosRollbackConfig> EndIPosRollbackConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IPosRollbackConfig>(builder.EndTable());
	}

	public IPosRollbackConfigT UnPack()
	{
		IPosRollbackConfigT posRollbackConfigT = new IPosRollbackConfigT();
		UnPackTo(posRollbackConfigT);
		return posRollbackConfigT;
	}

	public void UnPackTo(IPosRollbackConfigT _o)
	{
		_o.RangeEntityId = RangeEntityId;
		_o.PositionEntityId = PositionEntityId;
		_o.GravityFlip = GravityFlip;
		_o.NullMask = NullMask;
	}

	public static Offset<IPosRollbackConfig> Pack(FlatBufferBuilder builder, IPosRollbackConfigT _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIPosRollbackConfig(builder, _o.RangeEntityId, _o.PositionEntityId, _o.GravityFlip, _o.NullMask);
	}
}

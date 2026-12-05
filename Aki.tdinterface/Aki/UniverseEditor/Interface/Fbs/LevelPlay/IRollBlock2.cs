using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlock2 : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockBlockType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockBlockType.Block1;
			}
			return (ERollBlockBlockType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int BlockId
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

	public ERollBlockLayType LayType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return ERollBlockLayType.Left;
			}
			return (ERollBlockLayType)__p.bb.Get(num + __p.bb_pos);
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

	public static IRollBlock2 GetRootAsIRollBlock2(ByteBuffer _bb)
	{
		return GetRootAsIRollBlock2(_bb, default);
	}

	public static IRollBlock2 GetRootAsIRollBlock2(ByteBuffer _bb, IRollBlock2 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlock2 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlock2> CreateIRollBlock2(FlatBufferBuilder builder, ERollBlockBlockType Type = ERollBlockBlockType.Block1, int BlockId = 0, ERollBlockLayType LayType = ERollBlockLayType.Left, byte NullMask = 0)
	{
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddBlockId(builder, BlockId);
		AddNullMask(builder, NullMask);
		AddLayType(builder, LayType);
		AddType(builder, Type);
		return EndIRollBlock2(builder);
	}

	public static void StartIRollBlock2(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockBlockType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlockId(FlatBufferBuilder builder, int blockId)
	{
		builder.AddInt(1, blockId, 0);
	}

	public static void AddLayType(FlatBufferBuilder builder, ERollBlockLayType layType)
	{
		builder.AddByte(2, (byte)layType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(3, nullMask, (byte)0);
	}

	public static Offset<IRollBlock2> EndIRollBlock2(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlock2>(builder.EndTable());
	}

	public IRollBlock2T UnPack()
	{
		IRollBlock2T rollBlock2T = new IRollBlock2T();
		UnPackTo(rollBlock2T);
		return rollBlock2T;
	}

	public void UnPackTo(IRollBlock2T _o)
	{
		_o.Type = Type;
		_o.BlockId = BlockId;
		_o.LayType = LayType;
		_o.NullMask = NullMask;
	}

	public static Offset<IRollBlock2> Pack(FlatBufferBuilder builder, IRollBlock2T _o)
	{
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlock2(builder, _o.Type, _o.BlockId, _o.LayType, _o.NullMask);
	}
}

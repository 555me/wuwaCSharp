using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlock1 : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlock1 GetRootAsIRollBlock1(ByteBuffer _bb)
	{
		return GetRootAsIRollBlock1(_bb, default);
	}

	public static IRollBlock1 GetRootAsIRollBlock1(ByteBuffer _bb, IRollBlock1 obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlock1 __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlock1> CreateIRollBlock1(FlatBufferBuilder builder, ERollBlockBlockType Type = ERollBlockBlockType.Block1, int BlockId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddBlockId(builder, BlockId);
		AddType(builder, Type);
		return EndIRollBlock1(builder);
	}

	public static void StartIRollBlock1(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockBlockType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlockId(FlatBufferBuilder builder, int blockId)
	{
		builder.AddInt(1, blockId, 0);
	}

	public static Offset<IRollBlock1> EndIRollBlock1(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlock1>(builder.EndTable());
	}

	public IRollBlock1T UnPack()
	{
		IRollBlock1T rollBlock1T = new IRollBlock1T();
		UnPackTo(rollBlock1T);
		return rollBlock1T;
	}

	public void UnPackTo(IRollBlock1T _o)
	{
		_o.Type = Type;
		_o.BlockId = BlockId;
	}

	public static Offset<IRollBlock1> Pack(FlatBufferBuilder builder, IRollBlock1T _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlock1(builder, _o.Type, _o.BlockId);
	}
}

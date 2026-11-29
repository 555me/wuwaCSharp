using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct IRollBlockHintStepRoll : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERollBlockHintStepType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERollBlockHintStepType.Roll;
			}
			return (ERollBlockHintStepType)__p.bb.Get(num + __p.bb_pos);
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

	public ERollBlockLayType Direction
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRollBlockHintStepRoll GetRootAsIRollBlockHintStepRoll(ByteBuffer _bb)
	{
		return GetRootAsIRollBlockHintStepRoll(_bb, default);
	}

	public static IRollBlockHintStepRoll GetRootAsIRollBlockHintStepRoll(ByteBuffer _bb, IRollBlockHintStepRoll obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRollBlockHintStepRoll __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRollBlockHintStepRoll> CreateIRollBlockHintStepRoll(FlatBufferBuilder builder, ERollBlockHintStepType Type = ERollBlockHintStepType.Roll, int BlockId = 0, ERollBlockLayType Direction = ERollBlockLayType.Left)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddBlockId(builder, BlockId);
		AddDirection(builder, Direction);
		AddType(builder, Type);
		return EndIRollBlockHintStepRoll(builder);
	}

	public static void StartIRollBlockHintStepRoll(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ERollBlockHintStepType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddBlockId(FlatBufferBuilder builder, int blockId)
	{
		builder.AddInt(1, blockId, 0);
	}

	public static void AddDirection(FlatBufferBuilder builder, ERollBlockLayType direction)
	{
		builder.AddByte(2, (byte)direction, (byte)0);
	}

	public static Offset<IRollBlockHintStepRoll> EndIRollBlockHintStepRoll(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRollBlockHintStepRoll>(builder.EndTable());
	}

	public IRollBlockHintStepRollT UnPack()
	{
		IRollBlockHintStepRollT rollBlockHintStepRollT = new IRollBlockHintStepRollT();
		UnPackTo(rollBlockHintStepRollT);
		return rollBlockHintStepRollT;
	}

	public void UnPackTo(IRollBlockHintStepRollT _o)
	{
		_o.Type = Type;
		_o.BlockId = BlockId;
		_o.Direction = Direction;
	}

	public static Offset<IRollBlockHintStepRoll> Pack(FlatBufferBuilder builder, IRollBlockHintStepRollT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRollBlockHintStepRoll(builder, _o.Type, _o.BlockId, _o.Direction);
	}
}

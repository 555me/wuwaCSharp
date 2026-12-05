using System;
using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRenjuStrategy : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EAiGearStrategy Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EAiGearStrategy.RenjuStrategy;
			}
			return (EAiGearStrategy)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IConditionGroup? Condition
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Chessboard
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

	public string CommonConfig
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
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

	public static IRenjuStrategy GetRootAsIRenjuStrategy(ByteBuffer _bb)
	{
		return GetRootAsIRenjuStrategy(_bb, default);
	}

	public static IRenjuStrategy GetRootAsIRenjuStrategy(ByteBuffer _bb, IRenjuStrategy obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRenjuStrategy __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCommonConfigBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCommonConfigArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IRenjuStrategy> CreateIRenjuStrategy(FlatBufferBuilder builder, EAiGearStrategy Type = EAiGearStrategy.RenjuStrategy, Offset<IConditionGroup> ConditionOffset = default(Offset<IConditionGroup>), int Chessboard = 0, StringOffset CommonConfigOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0017: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddCommonConfig(builder, CommonConfigOffset);
		AddChessboard(builder, Chessboard);
		AddCondition(builder, ConditionOffset);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIRenjuStrategy(builder);
	}

	public static void StartIRenjuStrategy(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EAiGearStrategy type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCondition(FlatBufferBuilder builder, Offset<IConditionGroup> conditionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, conditionOffset.Value, 0);
	}

	public static void AddChessboard(FlatBufferBuilder builder, int chessboard)
	{
		builder.AddInt(2, chessboard, 0);
	}

	public static void AddCommonConfig(FlatBufferBuilder builder, StringOffset commonConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, commonConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(4, nullMask, (byte)0);
	}

	public static Offset<IRenjuStrategy> EndIRenjuStrategy(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRenjuStrategy>(builder.EndTable());
	}

	public IRenjuStrategyT UnPack()
	{
		IRenjuStrategyT renjuStrategyT = new IRenjuStrategyT();
		UnPackTo(renjuStrategyT);
		return renjuStrategyT;
	}

	public void UnPackTo(IRenjuStrategyT _o)
	{
		_o.Type = Type;
		_o.Condition = (Condition.HasValue ? Condition.Value.UnPack() : null);
		_o.Chessboard = Chessboard;
		_o.CommonConfig = CommonConfig;
		_o.NullMask = NullMask;
	}

	public static Offset<IRenjuStrategy> Pack(FlatBufferBuilder builder, IRenjuStrategyT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_005c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IConditionGroup> conditionOffset = ((_o.Condition == null) ? default(Offset<IConditionGroup>) : IConditionGroup.Pack(builder, _o.Condition));
		StringOffset commonConfigOffset = ((_o.CommonConfig == null) ? default(StringOffset) : builder.CreateString(_o.CommonConfig));
		return CreateIRenjuStrategy(builder, _o.Type, conditionOffset, _o.Chessboard, commonConfigOffset, _o.NullMask);
	}
}

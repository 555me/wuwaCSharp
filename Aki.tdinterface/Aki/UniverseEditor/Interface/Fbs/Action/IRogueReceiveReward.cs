using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IRogueReceiveReward : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERogueRewardReceiveType RogueRewardReceiveType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERogueRewardReceiveType.ReceiveByCount;
			}
			return (ERogueRewardReceiveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IRogueReceiveReward GetRootAsIRogueReceiveReward(ByteBuffer _bb)
	{
		return GetRootAsIRogueReceiveReward(_bb, default);
	}

	public static IRogueReceiveReward GetRootAsIRogueReceiveReward(ByteBuffer _bb, IRogueReceiveReward obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRogueReceiveReward __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRogueReceiveReward> CreateIRogueReceiveReward(FlatBufferBuilder builder, ERogueRewardReceiveType RogueRewardReceiveType = ERogueRewardReceiveType.ReceiveByCount, byte NullMask = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddNullMask(builder, NullMask);
		AddRogueRewardReceiveType(builder, RogueRewardReceiveType);
		return EndIRogueReceiveReward(builder);
	}

	public static void StartIRogueReceiveReward(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddRogueRewardReceiveType(FlatBufferBuilder builder, ERogueRewardReceiveType rogueRewardReceiveType)
	{
		builder.AddByte(0, (byte)rogueRewardReceiveType, (byte)0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(1, nullMask, (byte)0);
	}

	public static Offset<IRogueReceiveReward> EndIRogueReceiveReward(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRogueReceiveReward>(builder.EndTable());
	}

	public IRogueReceiveRewardT UnPack()
	{
		IRogueReceiveRewardT rogueReceiveRewardT = new IRogueReceiveRewardT();
		UnPackTo(rogueReceiveRewardT);
		return rogueReceiveRewardT;
	}

	public void UnPackTo(IRogueReceiveRewardT _o)
	{
		_o.RogueRewardReceiveType = RogueRewardReceiveType;
		_o.NullMask = NullMask;
	}

	public static Offset<IRogueReceiveReward> Pack(FlatBufferBuilder builder, IRogueReceiveRewardT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRogueReceiveReward(builder, _o.RogueRewardReceiveType, _o.NullMask);
	}
}

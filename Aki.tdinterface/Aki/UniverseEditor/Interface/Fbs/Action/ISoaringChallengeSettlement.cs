using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISoaringChallengeSettlement : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EDynamicSettlementType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EDynamicSettlementType.Battle;
			}
			return (EDynamicSettlementType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISoaringChallengeSettlement GetRootAsISoaringChallengeSettlement(ByteBuffer _bb)
	{
		return GetRootAsISoaringChallengeSettlement(_bb, default);
	}

	public static ISoaringChallengeSettlement GetRootAsISoaringChallengeSettlement(ByteBuffer _bb, ISoaringChallengeSettlement obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISoaringChallengeSettlement __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISoaringChallengeSettlement> CreateISoaringChallengeSettlement(FlatBufferBuilder builder, EDynamicSettlementType Type = EDynamicSettlementType.Battle)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndISoaringChallengeSettlement(builder);
	}

	public static void StartISoaringChallengeSettlement(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EDynamicSettlementType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<ISoaringChallengeSettlement> EndISoaringChallengeSettlement(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISoaringChallengeSettlement>(builder.EndTable());
	}

	public ISoaringChallengeSettlementT UnPack()
	{
		ISoaringChallengeSettlementT soaringChallengeSettlementT = new ISoaringChallengeSettlementT();
		UnPackTo(soaringChallengeSettlementT);
		return soaringChallengeSettlementT;
	}

	public void UnPackTo(ISoaringChallengeSettlementT _o)
	{
		_o.Type = Type;
	}

	public static Offset<ISoaringChallengeSettlement> Pack(FlatBufferBuilder builder, ISoaringChallengeSettlementT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISoaringChallengeSettlement(builder, _o.Type);
	}
}

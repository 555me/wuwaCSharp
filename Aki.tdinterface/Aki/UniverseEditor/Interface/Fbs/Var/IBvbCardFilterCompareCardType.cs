using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCompareCardType : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EBvbCardFilterType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EBvbCardFilterType.CompareCost;
			}
			return (EBvbCardFilterType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CardType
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

	public static IBvbCardFilterCompareCardType GetRootAsIBvbCardFilterCompareCardType(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCompareCardType(_bb, default);
	}

	public static IBvbCardFilterCompareCardType GetRootAsIBvbCardFilterCompareCardType(ByteBuffer _bb, IBvbCardFilterCompareCardType obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCompareCardType __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterCompareCardType> CreateIBvbCardFilterCompareCardType(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, int CardType = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCardType(builder, CardType);
		AddType(builder, Type);
		return EndIBvbCardFilterCompareCardType(builder);
	}

	public static void StartIBvbCardFilterCompareCardType(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCardType(FlatBufferBuilder builder, int cardType)
	{
		builder.AddInt(1, cardType, 0);
	}

	public static Offset<IBvbCardFilterCompareCardType> EndIBvbCardFilterCompareCardType(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCompareCardType>(builder.EndTable());
	}

	public IBvbCardFilterCompareCardTypeT UnPack()
	{
		IBvbCardFilterCompareCardTypeT bvbCardFilterCompareCardTypeT = new IBvbCardFilterCompareCardTypeT();
		UnPackTo(bvbCardFilterCompareCardTypeT);
		return bvbCardFilterCompareCardTypeT;
	}

	public void UnPackTo(IBvbCardFilterCompareCardTypeT _o)
	{
		_o.Type = Type;
		_o.CardType = CardType;
	}

	public static Offset<IBvbCardFilterCompareCardType> Pack(FlatBufferBuilder builder, IBvbCardFilterCompareCardTypeT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterCompareCardType(builder, _o.Type, _o.CardType);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCompareCost : IFlatbufferObject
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

	public EVarCompare CompareType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EVarCompare.Eq;
			}
			return (EVarCompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int Cost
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IBvbCardFilterCompareCost GetRootAsIBvbCardFilterCompareCost(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCompareCost(_bb, default);
	}

	public static IBvbCardFilterCompareCost GetRootAsIBvbCardFilterCompareCost(ByteBuffer _bb, IBvbCardFilterCompareCost obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCompareCost __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterCompareCost> CreateIBvbCardFilterCompareCost(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, EVarCompare CompareType = EVarCompare.Eq, int Cost = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCost(builder, Cost);
		AddCompareType(builder, CompareType);
		AddType(builder, Type);
		return EndIBvbCardFilterCompareCost(builder);
	}

	public static void StartIBvbCardFilterCompareCost(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompareType(FlatBufferBuilder builder, EVarCompare compareType)
	{
		builder.AddByte(1, (byte)compareType, (byte)0);
	}

	public static void AddCost(FlatBufferBuilder builder, int cost)
	{
		builder.AddInt(2, cost, 0);
	}

	public static Offset<IBvbCardFilterCompareCost> EndIBvbCardFilterCompareCost(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCompareCost>(builder.EndTable());
	}

	public IBvbCardFilterCompareCostT UnPack()
	{
		IBvbCardFilterCompareCostT bvbCardFilterCompareCostT = new IBvbCardFilterCompareCostT();
		UnPackTo(bvbCardFilterCompareCostT);
		return bvbCardFilterCompareCostT;
	}

	public void UnPackTo(IBvbCardFilterCompareCostT _o)
	{
		_o.Type = Type;
		_o.CompareType = CompareType;
		_o.Cost = Cost;
	}

	public static Offset<IBvbCardFilterCompareCost> Pack(FlatBufferBuilder builder, IBvbCardFilterCompareCostT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterCompareCost(builder, _o.Type, _o.CompareType, _o.Cost);
	}
}

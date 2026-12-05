using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterCheckIsCapableToEvolve : IFlatbufferObject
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

	public int Cost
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

	public static IBvbCardFilterCheckIsCapableToEvolve GetRootAsIBvbCardFilterCheckIsCapableToEvolve(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterCheckIsCapableToEvolve(_bb, default);
	}

	public static IBvbCardFilterCheckIsCapableToEvolve GetRootAsIBvbCardFilterCheckIsCapableToEvolve(ByteBuffer _bb, IBvbCardFilterCheckIsCapableToEvolve obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterCheckIsCapableToEvolve __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IBvbCardFilterCheckIsCapableToEvolve> CreateIBvbCardFilterCheckIsCapableToEvolve(FlatBufferBuilder builder, EBvbCardFilterType Type = EBvbCardFilterType.CompareCost, int Cost = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCost(builder, Cost);
		AddType(builder, Type);
		return EndIBvbCardFilterCheckIsCapableToEvolve(builder);
	}

	public static void StartIBvbCardFilterCheckIsCapableToEvolve(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EBvbCardFilterType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCost(FlatBufferBuilder builder, int cost)
	{
		builder.AddInt(1, cost, 0);
	}

	public static Offset<IBvbCardFilterCheckIsCapableToEvolve> EndIBvbCardFilterCheckIsCapableToEvolve(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IBvbCardFilterCheckIsCapableToEvolve>(builder.EndTable());
	}

	public IBvbCardFilterCheckIsCapableToEvolveT UnPack()
	{
		IBvbCardFilterCheckIsCapableToEvolveT bvbCardFilterCheckIsCapableToEvolveT = new IBvbCardFilterCheckIsCapableToEvolveT();
		UnPackTo(bvbCardFilterCheckIsCapableToEvolveT);
		return bvbCardFilterCheckIsCapableToEvolveT;
	}

	public void UnPackTo(IBvbCardFilterCheckIsCapableToEvolveT _o)
	{
		_o.Type = Type;
		_o.Cost = Cost;
	}

	public static Offset<IBvbCardFilterCheckIsCapableToEvolve> Pack(FlatBufferBuilder builder, IBvbCardFilterCheckIsCapableToEvolveT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIBvbCardFilterCheckIsCapableToEvolve(builder, _o.Type, _o.Cost);
	}
}

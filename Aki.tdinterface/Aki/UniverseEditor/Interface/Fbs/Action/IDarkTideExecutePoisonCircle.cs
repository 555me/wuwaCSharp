using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IDarkTideExecutePoisonCircle : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPoisonCircleOperationType OperationType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPoisonCircleOperationType.Start;
			}
			return (EPoisonCircleOperationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IDarkTideExecutePoisonCircle GetRootAsIDarkTideExecutePoisonCircle(ByteBuffer _bb)
	{
		return GetRootAsIDarkTideExecutePoisonCircle(_bb, default);
	}

	public static IDarkTideExecutePoisonCircle GetRootAsIDarkTideExecutePoisonCircle(ByteBuffer _bb, IDarkTideExecutePoisonCircle obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDarkTideExecutePoisonCircle __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IDarkTideExecutePoisonCircle> CreateIDarkTideExecutePoisonCircle(FlatBufferBuilder builder, EPoisonCircleOperationType OperationType = EPoisonCircleOperationType.Start)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddOperationType(builder, OperationType);
		return EndIDarkTideExecutePoisonCircle(builder);
	}

	public static void StartIDarkTideExecutePoisonCircle(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddOperationType(FlatBufferBuilder builder, EPoisonCircleOperationType operationType)
	{
		builder.AddByte(0, (byte)operationType, (byte)0);
	}

	public static Offset<IDarkTideExecutePoisonCircle> EndIDarkTideExecutePoisonCircle(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IDarkTideExecutePoisonCircle>(builder.EndTable());
	}

	public IDarkTideExecutePoisonCircleT UnPack()
	{
		IDarkTideExecutePoisonCircleT darkTideExecutePoisonCircleT = new IDarkTideExecutePoisonCircleT();
		UnPackTo(darkTideExecutePoisonCircleT);
		return darkTideExecutePoisonCircleT;
	}

	public void UnPackTo(IDarkTideExecutePoisonCircleT _o)
	{
		_o.OperationType = OperationType;
	}

	public static Offset<IDarkTideExecutePoisonCircle> Pack(FlatBufferBuilder builder, IDarkTideExecutePoisonCircleT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIDarkTideExecutePoisonCircle(builder, _o.OperationType);
	}
}

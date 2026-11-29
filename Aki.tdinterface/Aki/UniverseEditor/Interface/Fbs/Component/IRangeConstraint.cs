using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IRangeConstraint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERangeConstraint Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERangeConstraint.SearchSpawnMonsterPoint;
			}
			return (ERangeConstraint)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IRangeConstraint GetRootAsIRangeConstraint(ByteBuffer _bb)
	{
		return GetRootAsIRangeConstraint(_bb, default);
	}

	public static IRangeConstraint GetRootAsIRangeConstraint(ByteBuffer _bb, IRangeConstraint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IRangeConstraint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IRangeConstraint> CreateIRangeConstraint(FlatBufferBuilder builder, ERangeConstraint Type = ERangeConstraint.SearchSpawnMonsterPoint)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIRangeConstraint(builder);
	}

	public static void StartIRangeConstraint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, ERangeConstraint type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IRangeConstraint> EndIRangeConstraint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IRangeConstraint>(builder.EndTable());
	}

	public IRangeConstraintT UnPack()
	{
		IRangeConstraintT rangeConstraintT = new IRangeConstraintT();
		UnPackTo(rangeConstraintT);
		return rangeConstraintT;
	}

	public void UnPackTo(IRangeConstraintT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IRangeConstraint> Pack(FlatBufferBuilder builder, IRangeConstraintT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIRangeConstraint(builder, _o.Type);
	}
}

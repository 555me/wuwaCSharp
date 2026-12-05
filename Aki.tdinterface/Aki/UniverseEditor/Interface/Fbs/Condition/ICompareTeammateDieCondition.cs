using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareTeammateDieCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ECondition Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ECondition.CompareVar;
			}
			return (ECondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ECompare Compare
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ECompare.Eq;
			}
			return (ECompare)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int DieCount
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

	public static ICompareTeammateDieCondition GetRootAsICompareTeammateDieCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareTeammateDieCondition(_bb, default);
	}

	public static ICompareTeammateDieCondition GetRootAsICompareTeammateDieCondition(ByteBuffer _bb, ICompareTeammateDieCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareTeammateDieCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareTeammateDieCondition> CreateICompareTeammateDieCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, int DieCount = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddDieCount(builder, DieCount);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareTeammateDieCondition(builder);
	}

	public static void StartICompareTeammateDieCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static void AddDieCount(FlatBufferBuilder builder, int dieCount)
	{
		builder.AddInt(2, dieCount, 0);
	}

	public static Offset<ICompareTeammateDieCondition> EndICompareTeammateDieCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareTeammateDieCondition>(builder.EndTable());
	}

	public ICompareTeammateDieConditionT UnPack()
	{
		ICompareTeammateDieConditionT compareTeammateDieConditionT = new ICompareTeammateDieConditionT();
		UnPackTo(compareTeammateDieConditionT);
		return compareTeammateDieConditionT;
	}

	public void UnPackTo(ICompareTeammateDieConditionT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.DieCount = DieCount;
	}

	public static Offset<ICompareTeammateDieCondition> Pack(FlatBufferBuilder builder, ICompareTeammateDieConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareTeammateDieCondition(builder, _o.Type, _o.Compare, _o.DieCount);
	}
}

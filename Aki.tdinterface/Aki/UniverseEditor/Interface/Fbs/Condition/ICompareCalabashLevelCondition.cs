using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareCalabashLevelCondition : IFlatbufferObject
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

	public int CalabashLevel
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

	public static ICompareCalabashLevelCondition GetRootAsICompareCalabashLevelCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareCalabashLevelCondition(_bb, default);
	}

	public static ICompareCalabashLevelCondition GetRootAsICompareCalabashLevelCondition(ByteBuffer _bb, ICompareCalabashLevelCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareCalabashLevelCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareCalabashLevelCondition> CreateICompareCalabashLevelCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, int CalabashLevel = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddCalabashLevel(builder, CalabashLevel);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareCalabashLevelCondition(builder);
	}

	public static void StartICompareCalabashLevelCondition(FlatBufferBuilder builder)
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

	public static void AddCalabashLevel(FlatBufferBuilder builder, int calabashLevel)
	{
		builder.AddInt(2, calabashLevel, 0);
	}

	public static Offset<ICompareCalabashLevelCondition> EndICompareCalabashLevelCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareCalabashLevelCondition>(builder.EndTable());
	}

	public ICompareCalabashLevelConditionT UnPack()
	{
		ICompareCalabashLevelConditionT compareCalabashLevelConditionT = new ICompareCalabashLevelConditionT();
		UnPackTo(compareCalabashLevelConditionT);
		return compareCalabashLevelConditionT;
	}

	public void UnPackTo(ICompareCalabashLevelConditionT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.CalabashLevel = CalabashLevel;
	}

	public static Offset<ICompareCalabashLevelCondition> Pack(FlatBufferBuilder builder, ICompareCalabashLevelConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareCalabashLevelCondition(builder, _o.Type, _o.Compare, _o.CalabashLevel);
	}
}

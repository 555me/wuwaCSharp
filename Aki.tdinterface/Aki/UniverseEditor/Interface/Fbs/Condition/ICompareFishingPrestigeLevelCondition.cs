using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareFishingPrestigeLevelCondition : IFlatbufferObject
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

	public int PrestigeLevel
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

	public static ICompareFishingPrestigeLevelCondition GetRootAsICompareFishingPrestigeLevelCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareFishingPrestigeLevelCondition(_bb, default);
	}

	public static ICompareFishingPrestigeLevelCondition GetRootAsICompareFishingPrestigeLevelCondition(ByteBuffer _bb, ICompareFishingPrestigeLevelCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareFishingPrestigeLevelCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareFishingPrestigeLevelCondition> CreateICompareFishingPrestigeLevelCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq, int PrestigeLevel = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddPrestigeLevel(builder, PrestigeLevel);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareFishingPrestigeLevelCondition(builder);
	}

	public static void StartICompareFishingPrestigeLevelCondition(FlatBufferBuilder builder)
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

	public static void AddPrestigeLevel(FlatBufferBuilder builder, int prestigeLevel)
	{
		builder.AddInt(2, prestigeLevel, 0);
	}

	public static Offset<ICompareFishingPrestigeLevelCondition> EndICompareFishingPrestigeLevelCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareFishingPrestigeLevelCondition>(builder.EndTable());
	}

	public ICompareFishingPrestigeLevelConditionT UnPack()
	{
		ICompareFishingPrestigeLevelConditionT compareFishingPrestigeLevelConditionT = new ICompareFishingPrestigeLevelConditionT();
		UnPackTo(compareFishingPrestigeLevelConditionT);
		return compareFishingPrestigeLevelConditionT;
	}

	public void UnPackTo(ICompareFishingPrestigeLevelConditionT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
		_o.PrestigeLevel = PrestigeLevel;
	}

	public static Offset<ICompareFishingPrestigeLevelCondition> Pack(FlatBufferBuilder builder, ICompareFishingPrestigeLevelConditionT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareFishingPrestigeLevelCondition(builder, _o.Type, _o.Compare, _o.PrestigeLevel);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Condition;

public struct ICompareLevelPlayRewardStateCondition : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICompareLevelPlayRewardStateCondition GetRootAsICompareLevelPlayRewardStateCondition(ByteBuffer _bb)
	{
		return GetRootAsICompareLevelPlayRewardStateCondition(_bb, default);
	}

	public static ICompareLevelPlayRewardStateCondition GetRootAsICompareLevelPlayRewardStateCondition(ByteBuffer _bb, ICompareLevelPlayRewardStateCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompareLevelPlayRewardStateCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICompareLevelPlayRewardStateCondition> CreateICompareLevelPlayRewardStateCondition(FlatBufferBuilder builder, ECondition Type = ECondition.CompareVar, ECompare Compare = ECompare.Eq)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddCompare(builder, Compare);
		AddType(builder, Type);
		return EndICompareLevelPlayRewardStateCondition(builder);
	}

	public static void StartICompareLevelPlayRewardStateCondition(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, ECondition type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddCompare(FlatBufferBuilder builder, ECompare compare)
	{
		builder.AddByte(1, (byte)compare, (byte)0);
	}

	public static Offset<ICompareLevelPlayRewardStateCondition> EndICompareLevelPlayRewardStateCondition(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICompareLevelPlayRewardStateCondition>(builder.EndTable());
	}

	public ICompareLevelPlayRewardStateConditionT UnPack()
	{
		ICompareLevelPlayRewardStateConditionT compareLevelPlayRewardStateConditionT = new ICompareLevelPlayRewardStateConditionT();
		UnPackTo(compareLevelPlayRewardStateConditionT);
		return compareLevelPlayRewardStateConditionT;
	}

	public void UnPackTo(ICompareLevelPlayRewardStateConditionT _o)
	{
		_o.Type = Type;
		_o.Compare = Compare;
	}

	public static Offset<ICompareLevelPlayRewardStateCondition> Pack(FlatBufferBuilder builder, ICompareLevelPlayRewardStateConditionT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICompareLevelPlayRewardStateCondition(builder, _o.Type, _o.Compare);
	}
}

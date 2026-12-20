using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.LevelPlay;

public struct ILevelPlayOpenCondition : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EConditionCount Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EConditionCount.All;
			}
			return (EConditionCount)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int ConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int ConditionsLength
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public bool DelayRefresh
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ILevelPlayOpenCondition GetRootAsILevelPlayOpenCondition(ByteBuffer _bb)
	{
		return GetRootAsILevelPlayOpenCondition(_bb, default);
	}

	public static ILevelPlayOpenCondition GetRootAsILevelPlayOpenCondition(ByteBuffer _bb, ILevelPlayOpenCondition obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ILevelPlayOpenCondition __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TAccessQuestCondition ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return TAccessQuestCondition.NONE;
		}
		return (TAccessQuestCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? Conditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}
}

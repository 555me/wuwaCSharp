using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICompleteGuide : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EGuideTriggerType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EGuideTriggerType.BeginnerGuide;
			}
			return (EGuideTriggerType)__p.bb.Get(num + __p.bb_pos);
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

	public int GuideId
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static ICompleteGuide GetRootAsICompleteGuide(ByteBuffer _bb)
	{
		return GetRootAsICompleteGuide(_bb, default);
	}

	public static ICompleteGuide GetRootAsICompleteGuide(ByteBuffer _bb, ICompleteGuide obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICompleteGuide __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ICondition2_Union ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return ICondition2_Union.NONE;
		}
		return (ICondition2_Union)__p.bb.Get(__p.__vector(num) + j);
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

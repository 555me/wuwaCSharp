using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Var;

public struct IBvbCardFilterGroup : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVarConditionType GroupType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVarConditionType.All;
			}
			return (EVarConditionType)__p.bb.Get(num + __p.bb_pos);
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

	public static IBvbCardFilterGroup GetRootAsIBvbCardFilterGroup(ByteBuffer _bb)
	{
		return GetRootAsIBvbCardFilterGroup(_bb, default);
	}

	public static IBvbCardFilterGroup GetRootAsIBvbCardFilterGroup(ByteBuffer _bb, IBvbCardFilterGroup obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IBvbCardFilterGroup __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IBvbCardFilterBase_Union ConditionsType(int j)
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return IBvbCardFilterBase_Union.NONE;
		}
		return (IBvbCardFilterBase_Union)__p.bb.Get(__p.__vector(num) + j);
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

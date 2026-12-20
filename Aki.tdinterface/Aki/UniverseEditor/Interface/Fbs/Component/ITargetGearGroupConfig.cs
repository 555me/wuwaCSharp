using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITargetGearGroupConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int EntitysLength
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TTargetGearGroupSuccessCondition SuccessConditionType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetGearGroupSuccessCondition.NONE;
			}
			return (TTargetGearGroupSuccessCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int FailureConditionsTypeLength
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int FailureConditionsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int CheckGearsLength
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public TGroupFinishConfig FinishConfigType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TGroupFinishConfig.NONE;
			}
			return (TGroupFinishConfig)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ITargetGearGroupConfig GetRootAsITargetGearGroupConfig(ByteBuffer _bb)
	{
		return GetRootAsITargetGearGroupConfig(_bb, default);
	}

	public static ITargetGearGroupConfig GetRootAsITargetGearGroupConfig(ByteBuffer _bb, ITargetGearGroupConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITargetGearGroupConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int Entitys(int j)
	{
		int num = __p.__offset(4);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? SuccessCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ISuccessConditionCountDownState SuccessConditionAsISuccessConditionCountDownState()
	{
		return this.SuccessCondition<ISuccessConditionCountDownState>().Value;
	}

	public ISuccessConditionSameArbitraryState SuccessConditionAsISuccessConditionSameArbitraryState()
	{
		return this.SuccessCondition<ISuccessConditionSameArbitraryState>().Value;
	}

	public ISuccessConditionSameSpecificState SuccessConditionAsISuccessConditionSameSpecificState()
	{
		return this.SuccessCondition<ISuccessConditionSameSpecificState>().Value;
	}

	public ISuccessConditionSpecificTargetState SuccessConditionAsISuccessConditionSpecificTargetState()
	{
		return this.SuccessCondition<ISuccessConditionSpecificTargetState>().Value;
	}

	public TTargetGearGroupFailureCondition FailureConditionsType(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return TTargetGearGroupFailureCondition.NONE;
		}
		return (TTargetGearGroupFailureCondition)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? FailureConditions<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public ICheckGearHit? CheckGears(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(ICheckGearHit).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? FinishConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IGroupFinishDestroy FinishConfigAsIGroupFinishDestroy()
	{
		return this.FinishConfig<IGroupFinishDestroy>().Value;
	}

	public IGroupFinishSilence FinishConfigAsIGroupFinishSilence()
	{
		return this.FinishConfig<IGroupFinishSilence>().Value;
	}
}

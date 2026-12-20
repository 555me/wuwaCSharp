using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IDynamicSpawnMonsterConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Id
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float DelayTime
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public TSpawnMonsterCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSpawnMonsterCompleteCondition.NONE;
			}
			return (TSpawnMonsterCompleteCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public ISpawnMonsterPreDependOnPreceding? PreCondition
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPreDependOnPreceding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float Interval
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IRandomPoolChoose? MonsterChooseType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IRandomPoolChoose).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISpawnMonsterPoint? PointChooseType
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IDynamicSpawnMonsterConfig GetRootAsIDynamicSpawnMonsterConfig(ByteBuffer _bb)
	{
		return GetRootAsIDynamicSpawnMonsterConfig(_bb, default);
	}

	public static IDynamicSpawnMonsterConfig GetRootAsIDynamicSpawnMonsterConfig(ByteBuffer _bb, IDynamicSpawnMonsterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IDynamicSpawnMonsterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAllKillCondition CompleteConditionAsIAllKillCondition()
	{
		return this.CompleteCondition<IAllKillCondition>().Value;
	}

	public IDurationCondition CompleteConditionAsIDurationCondition()
	{
		return this.CompleteCondition<IDurationCondition>().Value;
	}

	public IQuantityRefillCondition CompleteConditionAsIQuantityRefillCondition()
	{
		return this.CompleteCondition<IQuantityRefillCondition>().Value;
	}
}

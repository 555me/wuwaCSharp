using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterConfig : IFlatbufferObject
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

	public int TargetsToAwakeLength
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

	public TSpawnMonsterCompleteCondition CompleteConditionType
	{
		get
		{
			int num = __p.__offset(10);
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
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterPreDependOnPreceding).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static ISpawnMonsterConfig GetRootAsISpawnMonsterConfig(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterConfig(_bb, default);
	}

	public static ISpawnMonsterConfig GetRootAsISpawnMonsterConfig(ByteBuffer _bb, ISpawnMonsterConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public int TargetsToAwake(int j)
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return 0;
		}
		return __p.bb.GetInt(__p.__vector(num) + j * 4);
	}

	public TTable? CompleteCondition<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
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

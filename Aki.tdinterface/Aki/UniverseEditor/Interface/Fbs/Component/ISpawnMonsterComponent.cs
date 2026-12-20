using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISpawnMonsterComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public TSpawnMonsterStartCondition ActiveTypeType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TSpawnMonsterStartCondition.NONE;
			}
			return (TSpawnMonsterStartCondition)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SpawnMonsterConfigsLength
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

	public bool IssharedHatred
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public ISpawnMonsterConstraintAnnularSector? SpawnMonsterConstraintType
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(ISpawnMonsterConstraintAnnularSector).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static ISpawnMonsterComponent GetRootAsISpawnMonsterComponent(ByteBuffer _bb)
	{
		return GetRootAsISpawnMonsterComponent(_bb, default);
	}

	public static ISpawnMonsterComponent GetRootAsISpawnMonsterComponent(ByteBuffer _bb, ISpawnMonsterComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISpawnMonsterComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ActiveType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IImmediateStartCondition ActiveTypeAsIImmediateStartCondition()
	{
		return this.ActiveType<IImmediateStartCondition>().Value;
	}

	public ITriggerRangeStartCondition ActiveTypeAsITriggerRangeStartCondition()
	{
		return this.ActiveType<ITriggerRangeStartCondition>().Value;
	}

	public ISpawnMonsterConfig? SpawnMonsterConfigs(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ISpawnMonsterConfig).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

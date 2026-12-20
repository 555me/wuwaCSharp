using Aki.UniverseEditor.Interface.Fbs.Condition;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcSpawnComponent : IFlatbufferObject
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

	public TPasserbyNpcMove MoveConfigType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TPasserbyNpcMove.NONE;
			}
			return (TPasserbyNpcMove)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TPasserbyNpcSpawn SpawnConfigType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TPasserbyNpcSpawn.NONE;
			}
			return (TPasserbyNpcSpawn)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcTemplateSource? SourceConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcTemplateSource).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string NpcMaterialDa
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPasserbyNpcPerformance? BornPerformance
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPasserbyNpcPerformance? DestroyPerformance
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcPerformance).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPasserbyNpcDeviceGradeConfig? DeviceGradeConfig
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcDeviceGradeConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IConditionGroup? VisibleConditions
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IConditionGroup).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool DestroyImmediatelyOutOfAoi
	{
		get
		{
			int num = __p.__offset(26);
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
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IPasserbyNpcSpawnComponent GetRootAsIPasserbyNpcSpawnComponent(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcSpawnComponent(_bb, default);
	}

	public static IPasserbyNpcSpawnComponent GetRootAsIPasserbyNpcSpawnComponent(ByteBuffer _bb, IPasserbyNpcSpawnComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcSpawnComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPasserbyNpcLiftMove MoveConfigAsIPasserbyNpcLiftMove()
	{
		return this.MoveConfig<IPasserbyNpcLiftMove>().Value;
	}

	public IPasserbyNpcSplineMove MoveConfigAsIPasserbyNpcSplineMove()
	{
		return this.MoveConfig<IPasserbyNpcSplineMove>().Value;
	}

	public TTable? SpawnConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPasserbyNpcFixIntervalSpawn SpawnConfigAsIPasserbyNpcFixIntervalSpawn()
	{
		return this.SpawnConfig<IPasserbyNpcFixIntervalSpawn>().Value;
	}

	public IPasserbyNpcOnceOnConditionMetSpawn SpawnConfigAsIPasserbyNpcOnceOnConditionMetSpawn()
	{
		return this.SpawnConfig<IPasserbyNpcOnceOnConditionMetSpawn>().Value;
	}
}

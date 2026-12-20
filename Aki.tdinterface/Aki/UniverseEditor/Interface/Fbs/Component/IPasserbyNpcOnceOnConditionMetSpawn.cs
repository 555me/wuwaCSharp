using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcOnceOnConditionMetSpawn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcSpawnType.FixInterval;
			}
			return (EPasserbyNpcSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int MaxSpawnCount
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int MinDistance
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

	public IPasserbyNpcRandomStandGenerate? SpawnPos
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcRandomStandGenerate).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IPasserbyNpcOnceOnConditionMetSpawn GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(_bb, default);
	}

	public static IPasserbyNpcOnceOnConditionMetSpawn GetRootAsIPasserbyNpcOnceOnConditionMetSpawn(ByteBuffer _bb, IPasserbyNpcOnceOnConditionMetSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcOnceOnConditionMetSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

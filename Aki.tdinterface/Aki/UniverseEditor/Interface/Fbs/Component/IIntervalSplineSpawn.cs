using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IIntervalSplineSpawn : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPathDrivenActorSpawnType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPathDrivenActorSpawnType.IntervalSplineSpawn;
			}
			return (EPathDrivenActorSpawnType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string ActorBlueprintPath
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPathDrivenActorSplineMove? MoveMode
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPathDrivenActorSplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float SpawnInterval
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public int MaxActiveCount
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public float MaxSpawnInterval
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

	public IPathDrivenActorInitialSpawnConfig? InitialSpawnConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IPathDrivenActorInitialSpawnConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IIntervalSplineSpawnAllActorAudio? AudioConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IIntervalSplineSpawnAllActorAudio).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IIntervalSplineSpawn GetRootAsIIntervalSplineSpawn(ByteBuffer _bb)
	{
		return GetRootAsIIntervalSplineSpawn(_bb, default);
	}

	public static IIntervalSplineSpawn GetRootAsIIntervalSplineSpawn(ByteBuffer _bb, IIntervalSplineSpawn obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IIntervalSplineSpawn __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}
}

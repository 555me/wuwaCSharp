using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.ShowTimeline;

public struct IShowTimelineCheckpoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EShowTimelineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EShowTimelineType.Checkpoint;
			}
			return (EShowTimelineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool IsEnabled
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public int CheckpointId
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

	public int ActiveRoleId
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

	public int RoleStatesLength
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

	public int MonsterStatesLength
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

	public ICheckpointDisplay_Union DisplayConfigType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return ICheckpointDisplay_Union.NONE;
			}
			return (ICheckpointDisplay_Union)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string CustomName
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IPosA? PlayerPosition
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IPosA? MonsterPosition
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static IShowTimelineCheckpoint GetRootAsIShowTimelineCheckpoint(ByteBuffer _bb)
	{
		return GetRootAsIShowTimelineCheckpoint(_bb, default);
	}

	public static IShowTimelineCheckpoint GetRootAsIShowTimelineCheckpoint(ByteBuffer _bb, IShowTimelineCheckpoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IShowTimelineCheckpoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IShowTimelineRoleState? RoleStates(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineRoleState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public IShowTimelineMonsterState? MonsterStates(int j)
	{
		int num = __p.__offset(14);
		if (num == 0)
		{
			return null;
		}
		return default(IShowTimelineMonsterState).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? DisplayConfig<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICheckpointDisplay DisplayConfigAsICheckpointDisplay()
	{
		return this.DisplayConfig<ICheckpointDisplay>().Value;
	}

	public ICheckpointDisplayRole DisplayConfigAsICheckpointDisplayRole()
	{
		return this.DisplayConfig<ICheckpointDisplayRole>().Value;
	}
}

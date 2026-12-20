using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IAiComponent : IFlatbufferObject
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

	public int AiId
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

	public IPatrol? Patrol
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPatrol).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TInitState InitStateType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TInitState.NONE;
			}
			return (TInitState)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int CenterPoint
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int InitBlackBoardTypeLength
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public int InitBlackBoardLength
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public string WeaponId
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

	public int AiTeamLevelId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int StateRepPerfListLength
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public IAiAlertSystemConfig? AlertSystemConfig
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(IAiAlertSystemConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IAiComponent GetRootAsIAiComponent(ByteBuffer _bb)
	{
		return GetRootAsIAiComponent(_bb, default);
	}

	public static IAiComponent GetRootAsIAiComponent(ByteBuffer _bb, IAiComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAiComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? InitState<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IInitStateBarrierLock InitStateAsIInitStateBarrierLock()
	{
		return this.InitState<IInitStateBarrierLock>().Value;
	}

	public IInitStateBirth InitStateAsIInitStateBirth()
	{
		return this.InitState<IInitStateBirth>().Value;
	}

	public IInitStateDigital InitStateAsIInitStateDigital()
	{
		return this.InitState<IInitStateDigital>().Value;
	}

	public IInitStateMagneticStorm InitStateAsIInitStateMagneticStorm()
	{
		return this.InitState<IInitStateMagneticStorm>().Value;
	}

	public IInitStateStandby InitStateAsIInitStateStandby()
	{
		return this.InitState<IInitStateStandby>().Value;
	}

	public IInitStateWuYinQu InitStateAsIInitStateWuYinQu()
	{
		return this.InitState<IInitStateWuYinQu>().Value;
	}

	public TBlackBoard InitBlackBoardType(int j)
	{
		int num = __p.__offset(16);
		if (num == 0)
		{
			return TBlackBoard.NONE;
		}
		return (TBlackBoard)__p.bb.Get(__p.__vector(num) + j);
	}

	public TTable? InitBlackBoard<TTable>(int j) where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(__p.__vector(num) + j * 4);
	}

	public IStateRepPerfItem? StateRepPerfList(int j)
	{
		int num = __p.__offset(24);
		if (num == 0)
		{
			return null;
		}
		return default(IStateRepPerfItem).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

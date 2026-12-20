using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TSplineMoveTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TSplineMoveTarget.NONE;
			}
			return (TSplineMoveTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int SplineEntityId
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

	public ICheckClimb? CheckClimb
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(ICheckClimb).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IMoveOnWallConfig? MoveOnWallConfig
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IMoveOnWallConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMoveSpeed MoveState
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return EMoveSpeed.None;
			}
			return (EMoveSpeed)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int StartPointIndex
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int EndPointIndex
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public bool IsFollowStrictly
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsForceToFirstPoint
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsLookDir
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public INpcFollowConfig? NpcFollow
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return default(INpcFollowConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool NpcCollisionEnabled
	{
		get
		{
			int num = __p.__offset(28);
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
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IMoveWithSpline GetRootAsIMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsIMoveWithSpline(_bb, default);
	}

	public static IMoveWithSpline GetRootAsIMoveWithSpline(ByteBuffer _bb, IMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? MoveTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAssistCharacterSplineMoveTarget MoveTargetAsIAssistCharacterSplineMoveTarget()
	{
		return this.MoveTarget<IAssistCharacterSplineMoveTarget>().Value;
	}

	public IEntitySplineMoveTarget MoveTargetAsIEntitySplineMoveTarget()
	{
		return this.MoveTarget<IEntitySplineMoveTarget>().Value;
	}

	public IPlayerSplineMoveTarget MoveTargetAsIPlayerSplineMoveTarget()
	{
		return this.MoveTarget<IPlayerSplineMoveTarget>().Value;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INewMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNewSplineMoveTarget MoveTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNewSplineMoveTarget.NONE;
			}
			return (TNewSplineMoveTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IFrontAxleTrackingSplineMove? Move
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IFrontAxleTrackingSplineMove).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int SplineEntityId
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

	public int StartPointIndex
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

	public int EndPointIndex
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

	public bool IsStartFromCurrentPos
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public bool IsFollowStrictly
	{
		get
		{
			int num = __p.__offset(18);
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
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static INewMoveWithSpline GetRootAsINewMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsINewMoveWithSpline(_bb, default);
	}

	public static INewMoveWithSpline GetRootAsINewMoveWithSpline(ByteBuffer _bb, INewMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INewMoveWithSpline __assign(int _i, ByteBuffer _bb)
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

	public INpcNewSplineMoveTarget MoveTargetAsINpcNewSplineMoveTarget()
	{
		return this.MoveTarget<INpcNewSplineMoveTarget>().Value;
	}

	public IPlayerNewSplineMoveTarget MoveTargetAsIPlayerNewSplineMoveTarget()
	{
		return this.MoveTarget<IPlayerNewSplineMoveTarget>().Value;
	}

	public ISceneItemNewSplineMoveTarget MoveTargetAsISceneItemNewSplineMoveTarget()
	{
		return this.MoveTarget<ISceneItemNewSplineMoveTarget>().Value;
	}

	public IVehicleNewSplineMoveTarget MoveTargetAsIVehicleNewSplineMoveTarget()
	{
		return this.MoveTarget<IVehicleNewSplineMoveTarget>().Value;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopNewMoveWithSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public TNewSplineStopTarget StopTargetType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return TNewSplineStopTarget.NONE;
			}
			return (TNewSplineStopTarget)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TStopNewMoveWithSplineType StopTypeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TStopNewMoveWithSplineType.NONE;
			}
			return (TStopNewMoveWithSplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IStopNewMoveWithSpline GetRootAsIStopNewMoveWithSpline(ByteBuffer _bb)
	{
		return GetRootAsIStopNewMoveWithSpline(_bb, default);
	}

	public static IStopNewMoveWithSpline GetRootAsIStopNewMoveWithSpline(ByteBuffer _bb, IStopNewMoveWithSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopNewMoveWithSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? StopTarget<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(6);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public INpcNewSplineStopTarget StopTargetAsINpcNewSplineStopTarget()
	{
		return this.StopTarget<INpcNewSplineStopTarget>().Value;
	}

	public IPlayerNewSplineStopTarget StopTargetAsIPlayerNewSplineStopTarget()
	{
		return this.StopTarget<IPlayerNewSplineStopTarget>().Value;
	}

	public ISceneNewItemSplineStopTarget StopTargetAsISceneNewItemSplineStopTarget()
	{
		return this.StopTarget<ISceneNewItemSplineStopTarget>().Value;
	}

	public IVehicleNewSplineStopTarget StopTargetAsIVehicleNewSplineStopTarget()
	{
		return this.StopTarget<IVehicleNewSplineStopTarget>().Value;
	}

	public TTable? StopType<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IStopNewMoveWithSplineAtCurrentPos StopTypeAsIStopNewMoveWithSplineAtCurrentPos()
	{
		return this.StopType<IStopNewMoveWithSplineAtCurrentPos>().Value;
	}

	public IStopNewMoveWithSplineAtEndPoint StopTypeAsIStopNewMoveWithSplineAtEndPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtEndPoint>().Value;
	}

	public IStopNewMoveWithSplineAtStartPoint StopTypeAsIStopNewMoveWithSplineAtStartPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtStartPoint>().Value;
	}

	public IStopNewMoveWithSplineAtTargetPoint StopTypeAsIStopNewMoveWithSplineAtTargetPoint()
	{
		return this.StopType<IStopNewMoveWithSplineAtTargetPoint>().Value;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPasserbyNpcRideLiftLeaveOnArrivalMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EPasserbyNpcLiftMoveType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EPasserbyNpcLiftMoveType.RideLiftLeaveOnArrival;
			}
			return (EPasserbyNpcLiftMoveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LiftEntityId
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

	public IPasserbyNpcLiftStopExitTiming? ExitTiming
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPasserbyNpcLiftStopExitTiming).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int FloorSplinesLength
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

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(ByteBuffer _bb)
	{
		return GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(_bb, default);
	}

	public static IPasserbyNpcRideLiftLeaveOnArrivalMove GetRootAsIPasserbyNpcRideLiftLeaveOnArrivalMove(ByteBuffer _bb, IPasserbyNpcRideLiftLeaveOnArrivalMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPasserbyNpcRideLiftLeaveOnArrivalMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPasserbyNpcFloorSpline? FloorSplines(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPasserbyNpcFloorSpline).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

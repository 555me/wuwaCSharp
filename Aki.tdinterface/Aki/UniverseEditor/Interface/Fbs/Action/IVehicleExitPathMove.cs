using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleExitPathMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EVehicleControlType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EVehicleControlType.EnterPathMoving;
			}
			return (EVehicleControlType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TCloseSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TCloseSplineMovePattern.NONE;
			}
			return (TCloseSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleExitPathMove GetRootAsIVehicleExitPathMove(ByteBuffer _bb)
	{
		return GetRootAsIVehicleExitPathMove(_bb, default);
	}

	public static IVehicleExitPathMove GetRootAsIVehicleExitPathMove(ByteBuffer _bb, IVehicleExitPathMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleExitPathMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public ICloseAirPassageMove PatternAsICloseAirPassageMove()
	{
		return this.Pattern<ICloseAirPassageMove>().Value;
	}

	public ICloseMotorcycleTrackMove PatternAsICloseMotorcycleTrackMove()
	{
		return this.Pattern<ICloseMotorcycleTrackMove>().Value;
	}

	public IClosePathLineMove PatternAsIClosePathLineMove()
	{
		return this.Pattern<IClosePathLineMove>().Value;
	}

	public ICloseRacingTrackMove PatternAsICloseRacingTrackMove()
	{
		return this.Pattern<ICloseRacingTrackMove>().Value;
	}

	public ICloseSlideTrackMove PatternAsICloseSlideTrackMove()
	{
		return this.Pattern<ICloseSlideTrackMove>().Value;
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IVehicleEnterPathMove : IFlatbufferObject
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

	public IVehicleCruisingParams? ControlParams
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVehicleCruisingParams).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TSplineMovePattern.NONE;
			}
			return (TSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IVehicleEnterPathMove GetRootAsIVehicleEnterPathMove(ByteBuffer _bb)
	{
		return GetRootAsIVehicleEnterPathMove(_bb, default);
	}

	public static IVehicleEnterPathMove GetRootAsIVehicleEnterPathMove(ByteBuffer _bb, IVehicleEnterPathMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IVehicleEnterPathMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirPassageMove PatternAsIAirPassageMove()
	{
		return this.Pattern<IAirPassageMove>().Value;
	}

	public IDivingPassageMove PatternAsIDivingPassageMove()
	{
		return this.Pattern<IDivingPassageMove>().Value;
	}

	public IMechaAirPassageMove PatternAsIMechaAirPassageMove()
	{
		return this.Pattern<IMechaAirPassageMove>().Value;
	}

	public IMotorcycleTrack PatternAsIMotorcycleTrack()
	{
		return this.Pattern<IMotorcycleTrack>().Value;
	}

	public IPathLineMove PatternAsIPathLineMove()
	{
		return this.Pattern<IPathLineMove>().Value;
	}

	public IPetalGrabMove PatternAsIPetalGrabMove()
	{
		return this.Pattern<IPetalGrabMove>().Value;
	}

	public IRacingTrackMove PatternAsIRacingTrackMove()
	{
		return this.Pattern<IRacingTrackMove>().Value;
	}

	public ISlideTrackMove PatternAsISlideTrackMove()
	{
		return this.Pattern<ISlideTrackMove>().Value;
	}
}

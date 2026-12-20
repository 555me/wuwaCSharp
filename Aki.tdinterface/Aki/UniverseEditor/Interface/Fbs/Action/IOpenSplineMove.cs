using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IOpenSplineMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMoveConfigType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMoveConfigType.Open;
			}
			return (ESplineMoveConfigType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public TTargetEntity TargetType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return TTargetEntity.NONE;
			}
			return (TTargetEntity)__p.bb.Get(num + __p.bb_pos);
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

	public TSplineMovePattern PatternType
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return TSplineMovePattern.NONE;
			}
			return (TSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IOpenSplineMove GetRootAsIOpenSplineMove(ByteBuffer _bb)
	{
		return GetRootAsIOpenSplineMove(_bb, default);
	}

	public static IOpenSplineMove GetRootAsIOpenSplineMove(ByteBuffer _bb, IOpenSplineMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IOpenSplineMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? Target<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IPlayerEntity TargetAsIPlayerEntity()
	{
		return this.Target<IPlayerEntity>().Value;
	}

	public ISelfEntity TargetAsISelfEntity()
	{
		return this.Target<ISelfEntity>().Value;
	}

	public ITargetEntity TargetAsITargetEntity()
	{
		return this.Target<ITargetEntity>().Value;
	}

	public ITriggeredEntity TargetAsITriggeredEntity()
	{
		return this.Target<ITriggeredEntity>().Value;
	}

	public IVehicleEntity TargetAsIVehicleEntity()
	{
		return this.Target<IVehicleEntity>().Value;
	}

	public TTable? Pattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(14);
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

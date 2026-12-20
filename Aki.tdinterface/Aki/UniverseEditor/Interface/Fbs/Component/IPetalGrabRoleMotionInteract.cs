using Aki.UniverseEditor.Interface.Fbs.Action;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IPetalGrabRoleMotionInteract : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoleMotionInteractType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoleMotionInteractType.PetalGrab;
			}
			return (ERoleMotionInteractType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public EPetalGrabHandType HandOption
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return EPetalGrabHandType.LeftHand;
			}
			return (EPetalGrabHandType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IPosAndRot? GrabPointOffset
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IPosAndRot).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int GrabEventsLength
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

	public int NextPointEntityId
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

	public int FlightSplineId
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

	public TSplineMovePattern FlightSplineMovePatternType
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return TSplineMovePattern.NONE;
			}
			return (TSplineMovePattern)__p.bb.Get(num + __p.bb_pos);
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

	public static IPetalGrabRoleMotionInteract GetRootAsIPetalGrabRoleMotionInteract(ByteBuffer _bb)
	{
		return GetRootAsIPetalGrabRoleMotionInteract(_bb, default);
	}

	public static IPetalGrabRoleMotionInteract GetRootAsIPetalGrabRoleMotionInteract(ByteBuffer _bb, IPetalGrabRoleMotionInteract obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IPetalGrabRoleMotionInteract __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IPetalGrabEvent? GrabEvents(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(IPetalGrabEvent).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}

	public TTable? FlightSplineMovePattern<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(18);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IAirPassageMove FlightSplineMovePatternAsIAirPassageMove()
	{
		return this.FlightSplineMovePattern<IAirPassageMove>().Value;
	}

	public IDivingPassageMove FlightSplineMovePatternAsIDivingPassageMove()
	{
		return this.FlightSplineMovePattern<IDivingPassageMove>().Value;
	}

	public IMechaAirPassageMove FlightSplineMovePatternAsIMechaAirPassageMove()
	{
		return this.FlightSplineMovePattern<IMechaAirPassageMove>().Value;
	}

	public IMotorcycleTrack FlightSplineMovePatternAsIMotorcycleTrack()
	{
		return this.FlightSplineMovePattern<IMotorcycleTrack>().Value;
	}

	public IPathLineMove FlightSplineMovePatternAsIPathLineMove()
	{
		return this.FlightSplineMovePattern<IPathLineMove>().Value;
	}

	public IPetalGrabMove FlightSplineMovePatternAsIPetalGrabMove()
	{
		return this.FlightSplineMovePattern<IPetalGrabMove>().Value;
	}

	public IRacingTrackMove FlightSplineMovePatternAsIRacingTrackMove()
	{
		return this.FlightSplineMovePattern<IRacingTrackMove>().Value;
	}

	public ISlideTrackMove FlightSplineMovePatternAsISlideTrackMove()
	{
		return this.FlightSplineMovePattern<ISlideTrackMove>().Value;
	}
}

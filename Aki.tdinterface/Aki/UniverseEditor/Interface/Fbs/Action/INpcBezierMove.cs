using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct INpcBezierMove : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ENpcLeisureInteract Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ENpcLeisureInteract.SitDown;
			}
			return (ENpcLeisureInteract)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool KeepState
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

	public int TargetNpcId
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

	public TBezierMoveEndPoint EndPointType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return TBezierMoveEndPoint.NONE;
			}
			return (TBezierMoveEndPoint)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public bool InheritStartSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float StartSpeed
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? StartSpeedDir
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float EndSpeed
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IVectorInfo? EndSpeedDir
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float MaxSpeed
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public ELeisureBezierMoveFacingMode FacingMode
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return ELeisureBezierMoveFacingMode.None;
			}
			return (ELeisureBezierMoveFacingMode)__p.bb.Get(num + __p.bb_pos);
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

	public static INpcBezierMove GetRootAsINpcBezierMove(ByteBuffer _bb)
	{
		return GetRootAsINpcBezierMove(_bb, default);
	}

	public static INpcBezierMove GetRootAsINpcBezierMove(ByteBuffer _bb, INpcBezierMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public INpcBezierMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? EndPoint<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IBezierMoveRelativeEndPoint EndPointAsIBezierMoveRelativeEndPoint()
	{
		return this.EndPoint<IBezierMoveRelativeEndPoint>().Value;
	}

	public IBezierMoveWorldEndPoint EndPointAsIBezierMoveWorldEndPoint()
	{
		return this.EndPoint<IBezierMoveWorldEndPoint>().Value;
	}
}

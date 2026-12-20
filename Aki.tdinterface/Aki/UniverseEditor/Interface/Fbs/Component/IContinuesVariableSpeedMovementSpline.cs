using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IContinuesVariableSpeedMovementSpline : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineType.Common;
			}
			return (ESplineType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int TransitionSpeed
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

	public ITimePathConfig? EntireTimePathConfig
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(ITimePathConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public EMoveCircleMode CircleMode
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EMoveCircleMode.CloseLoop;
			}
			return (EMoveCircleMode)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int PointsLength
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0;
			}
			return __p.__vector_len(num);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.Get(num + __p.bb_pos);
		}
	}

	public static IContinuesVariableSpeedMovementSpline GetRootAsIContinuesVariableSpeedMovementSpline(ByteBuffer _bb)
	{
		return GetRootAsIContinuesVariableSpeedMovementSpline(_bb, default);
	}

	public static IContinuesVariableSpeedMovementSpline GetRootAsIContinuesVariableSpeedMovementSpline(ByteBuffer _bb, IContinuesVariableSpeedMovementSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IContinuesVariableSpeedMovementSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public IContinuesVariableSpeedSplinePoint? Points(int j)
	{
		int num = __p.__offset(12);
		if (num == 0)
		{
			return null;
		}
		return default(IContinuesVariableSpeedSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

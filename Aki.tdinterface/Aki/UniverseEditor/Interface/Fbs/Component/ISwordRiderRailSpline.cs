using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISwordRiderRailSpline : IFlatbufferObject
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

	public ESwordRiderRailWall WallType
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return ESwordRiderRailWall.Inner;
			}
			return (ESwordRiderRailWall)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string PathEffect
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public int PointsLength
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

	public static ISwordRiderRailSpline GetRootAsISwordRiderRailSpline(ByteBuffer _bb)
	{
		return GetRootAsISwordRiderRailSpline(_bb, default);
	}

	public static ISwordRiderRailSpline GetRootAsISwordRiderRailSpline(ByteBuffer _bb, ISwordRiderRailSpline obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISwordRiderRailSpline __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public ISwordRiderRailSplinePoint? Points(int j)
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return default(ISwordRiderRailSplinePoint).__assign(__p.__indirect(__p.__vector(num) + j * 4), __p.bb);
	}
}

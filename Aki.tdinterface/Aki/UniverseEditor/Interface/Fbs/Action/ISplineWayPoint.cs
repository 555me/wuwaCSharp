using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ISplineWayPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int Spline
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int PointId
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineWayPoint GetRootAsISplineWayPoint(ByteBuffer _bb)
	{
		return GetRootAsISplineWayPoint(_bb, default);
	}

	public static ISplineWayPoint GetRootAsISplineWayPoint(ByteBuffer _bb, ISplineWayPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineWayPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineWayPoint> CreateISplineWayPoint(FlatBufferBuilder builder, int Spline = 0, int PointId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointId(builder, PointId);
		AddSpline(builder, Spline);
		return EndISplineWayPoint(builder);
	}

	public static void StartISplineWayPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddSpline(FlatBufferBuilder builder, int spline)
	{
		builder.AddInt(0, spline, 0);
	}

	public static void AddPointId(FlatBufferBuilder builder, int pointId)
	{
		builder.AddInt(1, pointId, 0);
	}

	public static Offset<ISplineWayPoint> EndISplineWayPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineWayPoint>(builder.EndTable());
	}

	public ISplineWayPointT UnPack()
	{
		ISplineWayPointT splineWayPointT = new ISplineWayPointT();
		UnPackTo(splineWayPointT);
		return splineWayPointT;
	}

	public void UnPackTo(ISplineWayPointT _o)
	{
		_o.Spline = Spline;
		_o.PointId = PointId;
	}

	public static Offset<ISplineWayPoint> Pack(FlatBufferBuilder builder, ISplineWayPointT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineWayPoint(builder, _o.Spline, _o.PointId);
	}
}

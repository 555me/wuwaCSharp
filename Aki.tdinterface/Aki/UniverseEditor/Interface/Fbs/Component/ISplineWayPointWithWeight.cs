using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ISplineWayPointWithWeight : IFlatbufferObject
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

	public int Weight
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ISplineWayPointWithWeight GetRootAsISplineWayPointWithWeight(ByteBuffer _bb)
	{
		return GetRootAsISplineWayPointWithWeight(_bb, default);
	}

	public static ISplineWayPointWithWeight GetRootAsISplineWayPointWithWeight(ByteBuffer _bb, ISplineWayPointWithWeight obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ISplineWayPointWithWeight __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ISplineWayPointWithWeight> CreateISplineWayPointWithWeight(FlatBufferBuilder builder, int Spline = 0, int PointId = 0, int Weight = 0)
	{
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddWeight(builder, Weight);
		AddPointId(builder, PointId);
		AddSpline(builder, Spline);
		return EndISplineWayPointWithWeight(builder);
	}

	public static void StartISplineWayPointWithWeight(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddSpline(FlatBufferBuilder builder, int spline)
	{
		builder.AddInt(0, spline, 0);
	}

	public static void AddPointId(FlatBufferBuilder builder, int pointId)
	{
		builder.AddInt(1, pointId, 0);
	}

	public static void AddWeight(FlatBufferBuilder builder, int weight)
	{
		builder.AddInt(2, weight, 0);
	}

	public static Offset<ISplineWayPointWithWeight> EndISplineWayPointWithWeight(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ISplineWayPointWithWeight>(builder.EndTable());
	}

	public ISplineWayPointWithWeightT UnPack()
	{
		ISplineWayPointWithWeightT splineWayPointWithWeightT = new ISplineWayPointWithWeightT();
		UnPackTo(splineWayPointWithWeightT);
		return splineWayPointWithWeightT;
	}

	public void UnPackTo(ISplineWayPointWithWeightT _o)
	{
		_o.Spline = Spline;
		_o.PointId = PointId;
		_o.Weight = Weight;
	}

	public static Offset<ISplineWayPointWithWeight> Pack(FlatBufferBuilder builder, ISplineWayPointWithWeightT _o)
	{
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateISplineWayPointWithWeight(builder, _o.Spline, _o.PointId, _o.Weight);
	}
}

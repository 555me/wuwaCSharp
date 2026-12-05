using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopNewMoveWithSplineAtTargetPoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EStopNewMoveWithSplineType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EStopNewMoveWithSplineType.StopAtCurrentPos;
			}
			return (EStopNewMoveWithSplineType)__p.bb.Get(num + __p.bb_pos);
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

	public static IStopNewMoveWithSplineAtTargetPoint GetRootAsIStopNewMoveWithSplineAtTargetPoint(ByteBuffer _bb)
	{
		return GetRootAsIStopNewMoveWithSplineAtTargetPoint(_bb, default);
	}

	public static IStopNewMoveWithSplineAtTargetPoint GetRootAsIStopNewMoveWithSplineAtTargetPoint(ByteBuffer _bb, IStopNewMoveWithSplineAtTargetPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopNewMoveWithSplineAtTargetPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopNewMoveWithSplineAtTargetPoint> CreateIStopNewMoveWithSplineAtTargetPoint(FlatBufferBuilder builder, EStopNewMoveWithSplineType Type = EStopNewMoveWithSplineType.StopAtCurrentPos, int PointId = 0)
	{
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddPointId(builder, PointId);
		AddType(builder, Type);
		return EndIStopNewMoveWithSplineAtTargetPoint(builder);
	}

	public static void StartIStopNewMoveWithSplineAtTargetPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddType(FlatBufferBuilder builder, EStopNewMoveWithSplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddPointId(FlatBufferBuilder builder, int pointId)
	{
		builder.AddInt(1, pointId, 0);
	}

	public static Offset<IStopNewMoveWithSplineAtTargetPoint> EndIStopNewMoveWithSplineAtTargetPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopNewMoveWithSplineAtTargetPoint>(builder.EndTable());
	}

	public IStopNewMoveWithSplineAtTargetPointT UnPack()
	{
		IStopNewMoveWithSplineAtTargetPointT stopNewMoveWithSplineAtTargetPointT = new IStopNewMoveWithSplineAtTargetPointT();
		UnPackTo(stopNewMoveWithSplineAtTargetPointT);
		return stopNewMoveWithSplineAtTargetPointT;
	}

	public void UnPackTo(IStopNewMoveWithSplineAtTargetPointT _o)
	{
		_o.Type = Type;
		_o.PointId = PointId;
	}

	public static Offset<IStopNewMoveWithSplineAtTargetPoint> Pack(FlatBufferBuilder builder, IStopNewMoveWithSplineAtTargetPointT _o)
	{
		//IL_001a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStopNewMoveWithSplineAtTargetPoint(builder, _o.Type, _o.PointId);
	}
}

using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStopNewMoveWithSplineAtStartPoint : IFlatbufferObject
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStopNewMoveWithSplineAtStartPoint GetRootAsIStopNewMoveWithSplineAtStartPoint(ByteBuffer _bb)
	{
		return GetRootAsIStopNewMoveWithSplineAtStartPoint(_bb, default);
	}

	public static IStopNewMoveWithSplineAtStartPoint GetRootAsIStopNewMoveWithSplineAtStartPoint(ByteBuffer _bb, IStopNewMoveWithSplineAtStartPoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStopNewMoveWithSplineAtStartPoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStopNewMoveWithSplineAtStartPoint> CreateIStopNewMoveWithSplineAtStartPoint(FlatBufferBuilder builder, EStopNewMoveWithSplineType Type = EStopNewMoveWithSplineType.StopAtCurrentPos)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(1);
		AddType(builder, Type);
		return EndIStopNewMoveWithSplineAtStartPoint(builder);
	}

	public static void StartIStopNewMoveWithSplineAtStartPoint(FlatBufferBuilder builder)
	{
		builder.StartTable(1);
	}

	public static void AddType(FlatBufferBuilder builder, EStopNewMoveWithSplineType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static Offset<IStopNewMoveWithSplineAtStartPoint> EndIStopNewMoveWithSplineAtStartPoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStopNewMoveWithSplineAtStartPoint>(builder.EndTable());
	}

	public IStopNewMoveWithSplineAtStartPointT UnPack()
	{
		IStopNewMoveWithSplineAtStartPointT stopNewMoveWithSplineAtStartPointT = new IStopNewMoveWithSplineAtStartPointT();
		UnPackTo(stopNewMoveWithSplineAtStartPointT);
		return stopNewMoveWithSplineAtStartPointT;
	}

	public void UnPackTo(IStopNewMoveWithSplineAtStartPointT _o)
	{
		_o.Type = Type;
	}

	public static Offset<IStopNewMoveWithSplineAtStartPoint> Pack(FlatBufferBuilder builder, IStopNewMoveWithSplineAtStartPointT _o)
	{
		//IL_0014: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIStopNewMoveWithSplineAtStartPoint(builder, _o.Type);
	}
}

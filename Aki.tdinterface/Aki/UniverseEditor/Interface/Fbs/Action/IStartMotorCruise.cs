using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IStartMotorCruise : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ISplineWayPoint? StartPoint
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ISplineWayPoint? EndPoint
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(ISplineWayPoint).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public bool AllowSkip
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IStartMotorCruise GetRootAsIStartMotorCruise(ByteBuffer _bb)
	{
		return GetRootAsIStartMotorCruise(_bb, default);
	}

	public static IStartMotorCruise GetRootAsIStartMotorCruise(ByteBuffer _bb, IStartMotorCruise obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IStartMotorCruise __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IStartMotorCruise> CreateIStartMotorCruise(FlatBufferBuilder builder, Offset<ISplineWayPoint> StartPointOffset = default(Offset<ISplineWayPoint>), Offset<ISplineWayPoint> EndPointOffset = default(Offset<ISplineWayPoint>), bool AllowSkip = false)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddEndPoint(builder, EndPointOffset);
		AddStartPoint(builder, StartPointOffset);
		AddAllowSkip(builder, AllowSkip);
		return EndIStartMotorCruise(builder);
	}

	public static void StartIStartMotorCruise(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddStartPoint(FlatBufferBuilder builder, Offset<ISplineWayPoint> startPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, startPointOffset.Value, 0);
	}

	public static void AddEndPoint(FlatBufferBuilder builder, Offset<ISplineWayPoint> endPointOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, endPointOffset.Value, 0);
	}

	public static void AddAllowSkip(FlatBufferBuilder builder, bool allowSkip)
	{
		builder.AddBool(2, allowSkip, false);
	}

	public static Offset<IStartMotorCruise> EndIStartMotorCruise(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IStartMotorCruise>(builder.EndTable());
	}

	public IStartMotorCruiseT UnPack()
	{
		IStartMotorCruiseT startMotorCruiseT = new IStartMotorCruiseT();
		UnPackTo(startMotorCruiseT);
		return startMotorCruiseT;
	}

	public void UnPackTo(IStartMotorCruiseT _o)
	{
		_o.StartPoint = (StartPoint.HasValue ? StartPoint.Value.UnPack() : null);
		_o.EndPoint = (EndPoint.HasValue ? EndPoint.Value.UnPack() : null);
		_o.AllowSkip = AllowSkip;
	}

	public static Offset<IStartMotorCruise> Pack(FlatBufferBuilder builder, IStartMotorCruiseT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		//IL_004b: Unknown result type (might be due to invalid IL or missing references)
		//IL_003c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ISplineWayPoint> startPointOffset = ((_o.StartPoint == null) ? default(Offset<ISplineWayPoint>) : ISplineWayPoint.Pack(builder, _o.StartPoint));
		Offset<ISplineWayPoint> endPointOffset = ((_o.EndPoint == null) ? default(Offset<ISplineWayPoint>) : ISplineWayPoint.Pack(builder, _o.EndPoint));
		return CreateIStartMotorCruise(builder, startPointOffset, endPointOffset, _o.AllowSkip);
	}
}

using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITimePatrolSplinePoint : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Position
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? ArriveTangent
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IVectorInfo? LeaveTangent
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ESplineLine LineType
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return ESplineLine.Linear;
			}
			return (ESplineLine)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Rotation
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int Hours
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

	public int Minutes
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int Second
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ITimePatrolSplinePoint GetRootAsITimePatrolSplinePoint(ByteBuffer _bb)
	{
		return GetRootAsITimePatrolSplinePoint(_bb, default);
	}

	public static ITimePatrolSplinePoint GetRootAsITimePatrolSplinePoint(ByteBuffer _bb, ITimePatrolSplinePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITimePatrolSplinePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ITimePatrolSplinePoint> CreateITimePatrolSplinePoint(FlatBufferBuilder builder, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArriveTangentOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> LeaveTangentOffset = default(Offset<IVectorInfo>), ESplineLine LineType = ESplineLine.Linear, Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), int Hours = 0, int Minutes = 0, int Second = 0, byte NullMask = 0)
	{
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0037: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(9);
		AddSecond(builder, Second);
		AddMinutes(builder, Minutes);
		AddHours(builder, Hours);
		AddRotation(builder, RotationOffset);
		AddLeaveTangent(builder, LeaveTangentOffset);
		AddArriveTangent(builder, ArriveTangentOffset);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddLineType(builder, LineType);
		return EndITimePatrolSplinePoint(builder);
	}

	public static void StartITimePatrolSplinePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(9);
	}

	public static void AddPosition(FlatBufferBuilder builder, Offset<IVectorInfo> positionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, positionOffset.Value, 0);
	}

	public static void AddArriveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> arriveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, arriveTangentOffset.Value, 0);
	}

	public static void AddLeaveTangent(FlatBufferBuilder builder, Offset<IVectorInfo> leaveTangentOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, leaveTangentOffset.Value, 0);
	}

	public static void AddLineType(FlatBufferBuilder builder, ESplineLine lineType)
	{
		builder.AddByte(3, (byte)lineType, (byte)0);
	}

	public static void AddRotation(FlatBufferBuilder builder, Offset<IVectorInfo> rotationOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, rotationOffset.Value, 0);
	}

	public static void AddHours(FlatBufferBuilder builder, int hours)
	{
		builder.AddInt(5, hours, 0);
	}

	public static void AddMinutes(FlatBufferBuilder builder, int minutes)
	{
		builder.AddInt(6, minutes, 0);
	}

	public static void AddSecond(FlatBufferBuilder builder, int second)
	{
		builder.AddInt(7, second, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(8, nullMask, (byte)0);
	}

	public static Offset<ITimePatrolSplinePoint> EndITimePatrolSplinePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITimePatrolSplinePoint>(builder.EndTable());
	}

	public ITimePatrolSplinePointT UnPack()
	{
		ITimePatrolSplinePointT timePatrolSplinePointT = new ITimePatrolSplinePointT();
		UnPackTo(timePatrolSplinePointT);
		return timePatrolSplinePointT;
	}

	public void UnPackTo(ITimePatrolSplinePointT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.ArriveTangent = (ArriveTangent.HasValue ? ArriveTangent.Value.UnPack() : null);
		_o.LeaveTangent = (LeaveTangent.HasValue ? LeaveTangent.Value.UnPack() : null);
		_o.LineType = LineType;
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.Hours = Hours;
		_o.Minutes = Minutes;
		_o.Second = Second;
		_o.NullMask = NullMask;
	}

	public static Offset<ITimePatrolSplinePoint> Pack(FlatBufferBuilder builder, ITimePatrolSplinePointT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_003e: Unknown result type (might be due to invalid IL or missing references)
		//IL_004f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		//IL_005f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0070: Unknown result type (might be due to invalid IL or missing references)
		//IL_0089: Unknown result type (might be due to invalid IL or missing references)
		//IL_008f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0080: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0093: Unknown result type (might be due to invalid IL or missing references)
		//IL_0094: Unknown result type (might be due to invalid IL or missing references)
		//IL_0095: Unknown result type (might be due to invalid IL or missing references)
		//IL_009c: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> arriveTangentOffset = ((_o.ArriveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ArriveTangent));
		Offset<IVectorInfo> leaveTangentOffset = ((_o.LeaveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LeaveTangent));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		return CreateITimePatrolSplinePoint(builder, positionOffset, arriveTangentOffset, leaveTangentOffset, _o.LineType, rotationOffset, _o.Hours, _o.Minutes, _o.Second, _o.NullMask);
	}
}

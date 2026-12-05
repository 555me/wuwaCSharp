using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorSlideSplinePoint : IFlatbufferObject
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

	public float MaxSpeed
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float AbsAcceleration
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

	public EMotorSlideOffDirection OffDirection
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return EMotorSlideOffDirection.Left;
			}
			return (EMotorSlideOffDirection)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public int LeftTargetId
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int RightTargetId
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetInt(num + __p.bb_pos);
		}
	}

	public int SubCameraTag
	{
		get
		{
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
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

	public static IMotorSlideSplinePoint GetRootAsIMotorSlideSplinePoint(ByteBuffer _bb)
	{
		return GetRootAsIMotorSlideSplinePoint(_bb, default);
	}

	public static IMotorSlideSplinePoint GetRootAsIMotorSlideSplinePoint(ByteBuffer _bb, IMotorSlideSplinePoint obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorSlideSplinePoint __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IMotorSlideSplinePoint> CreateIMotorSlideSplinePoint(FlatBufferBuilder builder, Offset<IVectorInfo> PositionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> ArriveTangentOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> LeaveTangentOffset = default(Offset<IVectorInfo>), ESplineLine LineType = ESplineLine.Linear, Offset<IVectorInfo> RotationOffset = default(Offset<IVectorInfo>), float MaxSpeed = 0f, float AbsAcceleration = 0f, EMotorSlideOffDirection OffDirection = EMotorSlideOffDirection.Left, int LeftTargetId = 0, int RightTargetId = 0, int SubCameraTag = 0, byte NullMask = 0)
	{
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_0039: Unknown result type (might be due to invalid IL or missing references)
		//IL_0040: Unknown result type (might be due to invalid IL or missing references)
		//IL_0047: Unknown result type (might be due to invalid IL or missing references)
		//IL_0066: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(12);
		AddSubCameraTag(builder, SubCameraTag);
		AddRightTargetId(builder, RightTargetId);
		AddLeftTargetId(builder, LeftTargetId);
		AddAbsAcceleration(builder, AbsAcceleration);
		AddMaxSpeed(builder, MaxSpeed);
		AddRotation(builder, RotationOffset);
		AddLeaveTangent(builder, LeaveTangentOffset);
		AddArriveTangent(builder, ArriveTangentOffset);
		AddPosition(builder, PositionOffset);
		AddNullMask(builder, NullMask);
		AddOffDirection(builder, OffDirection);
		AddLineType(builder, LineType);
		return EndIMotorSlideSplinePoint(builder);
	}

	public static void StartIMotorSlideSplinePoint(FlatBufferBuilder builder)
	{
		builder.StartTable(12);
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

	public static void AddMaxSpeed(FlatBufferBuilder builder, float maxSpeed)
	{
		builder.AddFloat(5, maxSpeed, 0.0);
	}

	public static void AddAbsAcceleration(FlatBufferBuilder builder, float absAcceleration)
	{
		builder.AddFloat(6, absAcceleration, 0.0);
	}

	public static void AddOffDirection(FlatBufferBuilder builder, EMotorSlideOffDirection offDirection)
	{
		builder.AddByte(7, (byte)offDirection, (byte)0);
	}

	public static void AddLeftTargetId(FlatBufferBuilder builder, int leftTargetId)
	{
		builder.AddInt(8, leftTargetId, 0);
	}

	public static void AddRightTargetId(FlatBufferBuilder builder, int rightTargetId)
	{
		builder.AddInt(9, rightTargetId, 0);
	}

	public static void AddSubCameraTag(FlatBufferBuilder builder, int subCameraTag)
	{
		builder.AddInt(10, subCameraTag, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(11, nullMask, (byte)0);
	}

	public static Offset<IMotorSlideSplinePoint> EndIMotorSlideSplinePoint(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorSlideSplinePoint>(builder.EndTable());
	}

	public IMotorSlideSplinePointT UnPack()
	{
		IMotorSlideSplinePointT motorSlideSplinePointT = new IMotorSlideSplinePointT();
		UnPackTo(motorSlideSplinePointT);
		return motorSlideSplinePointT;
	}

	public void UnPackTo(IMotorSlideSplinePointT _o)
	{
		_o.Position = (Position.HasValue ? Position.Value.UnPack() : null);
		_o.ArriveTangent = (ArriveTangent.HasValue ? ArriveTangent.Value.UnPack() : null);
		_o.LeaveTangent = (LeaveTangent.HasValue ? LeaveTangent.Value.UnPack() : null);
		_o.LineType = LineType;
		_o.Rotation = (Rotation.HasValue ? Rotation.Value.UnPack() : null);
		_o.MaxSpeed = MaxSpeed;
		_o.AbsAcceleration = AbsAcceleration;
		_o.OffDirection = OffDirection;
		_o.LeftTargetId = LeftTargetId;
		_o.RightTargetId = RightTargetId;
		_o.SubCameraTag = SubCameraTag;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorSlideSplinePoint> Pack(FlatBufferBuilder builder, IMotorSlideSplinePointT _o)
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
		//IL_00c7: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> positionOffset = ((_o.Position == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Position));
		Offset<IVectorInfo> arriveTangentOffset = ((_o.ArriveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.ArriveTangent));
		Offset<IVectorInfo> leaveTangentOffset = ((_o.LeaveTangent == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.LeaveTangent));
		Offset<IVectorInfo> rotationOffset = ((_o.Rotation == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Rotation));
		return CreateIMotorSlideSplinePoint(builder, positionOffset, arriveTangentOffset, leaveTangentOffset, _o.LineType, rotationOffset, _o.MaxSpeed, _o.AbsAcceleration, _o.OffDirection, _o.LeftTargetId, _o.RightTargetId, _o.SubCameraTag, _o.NullMask);
	}
}

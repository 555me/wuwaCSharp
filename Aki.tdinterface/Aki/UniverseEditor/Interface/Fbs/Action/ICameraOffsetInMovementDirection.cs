using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraOffsetInMovementDirection : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float MinInterpolationSpeed
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float MaxInterpolationSpeed
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float OffsetDistance1
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float OffsetDistance2
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public IBaseCurve? OffsetCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(IBaseCurve).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public int CenteringWaitTime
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

	public int StartupWaitTime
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(18);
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

	public static ICameraOffsetInMovementDirection GetRootAsICameraOffsetInMovementDirection(ByteBuffer _bb)
	{
		return GetRootAsICameraOffsetInMovementDirection(_bb, default);
	}

	public static ICameraOffsetInMovementDirection GetRootAsICameraOffsetInMovementDirection(ByteBuffer _bb, ICameraOffsetInMovementDirection obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraOffsetInMovementDirection __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraOffsetInMovementDirection> CreateICameraOffsetInMovementDirection(FlatBufferBuilder builder, float MinInterpolationSpeed = 0f, float MaxInterpolationSpeed = 0f, float OffsetDistance1 = 0f, float OffsetDistance2 = 0f, Offset<IBaseCurve> OffsetCurveOffset = default(Offset<IBaseCurve>), int CenteringWaitTime = 0, int StartupWaitTime = 0, byte NullMask = 0)
	{
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddStartupWaitTime(builder, StartupWaitTime);
		AddCenteringWaitTime(builder, CenteringWaitTime);
		AddOffsetCurve(builder, OffsetCurveOffset);
		AddOffsetDistance2(builder, OffsetDistance2);
		AddOffsetDistance1(builder, OffsetDistance1);
		AddMaxInterpolationSpeed(builder, MaxInterpolationSpeed);
		AddMinInterpolationSpeed(builder, MinInterpolationSpeed);
		AddNullMask(builder, NullMask);
		return EndICameraOffsetInMovementDirection(builder);
	}

	public static void StartICameraOffsetInMovementDirection(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddMinInterpolationSpeed(FlatBufferBuilder builder, float minInterpolationSpeed)
	{
		builder.AddFloat(0, minInterpolationSpeed, 0.0);
	}

	public static void AddMaxInterpolationSpeed(FlatBufferBuilder builder, float maxInterpolationSpeed)
	{
		builder.AddFloat(1, maxInterpolationSpeed, 0.0);
	}

	public static void AddOffsetDistance1(FlatBufferBuilder builder, float offsetDistance1)
	{
		builder.AddFloat(2, offsetDistance1, 0.0);
	}

	public static void AddOffsetDistance2(FlatBufferBuilder builder, float offsetDistance2)
	{
		builder.AddFloat(3, offsetDistance2, 0.0);
	}

	public static void AddOffsetCurve(FlatBufferBuilder builder, Offset<IBaseCurve> offsetCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, offsetCurveOffset.Value, 0);
	}

	public static void AddCenteringWaitTime(FlatBufferBuilder builder, int centeringWaitTime)
	{
		builder.AddInt(5, centeringWaitTime, 0);
	}

	public static void AddStartupWaitTime(FlatBufferBuilder builder, int startupWaitTime)
	{
		builder.AddInt(6, startupWaitTime, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<ICameraOffsetInMovementDirection> EndICameraOffsetInMovementDirection(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraOffsetInMovementDirection>(builder.EndTable());
	}

	public ICameraOffsetInMovementDirectionT UnPack()
	{
		ICameraOffsetInMovementDirectionT cameraOffsetInMovementDirectionT = new ICameraOffsetInMovementDirectionT();
		UnPackTo(cameraOffsetInMovementDirectionT);
		return cameraOffsetInMovementDirectionT;
	}

	public void UnPackTo(ICameraOffsetInMovementDirectionT _o)
	{
		_o.MinInterpolationSpeed = MinInterpolationSpeed;
		_o.MaxInterpolationSpeed = MaxInterpolationSpeed;
		_o.OffsetDistance1 = OffsetDistance1;
		_o.OffsetDistance2 = OffsetDistance2;
		_o.OffsetCurve = (OffsetCurve.HasValue ? OffsetCurve.Value.UnPack() : null);
		_o.CenteringWaitTime = CenteringWaitTime;
		_o.StartupWaitTime = StartupWaitTime;
		_o.NullMask = NullMask;
	}

	public static Offset<ICameraOffsetInMovementDirection> Pack(FlatBufferBuilder builder, ICameraOffsetInMovementDirectionT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_0059: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IBaseCurve> offsetCurveOffset = ((_o.OffsetCurve == null) ? default(Offset<IBaseCurve>) : IBaseCurve.Pack(builder, _o.OffsetCurve));
		return CreateICameraOffsetInMovementDirection(builder, _o.MinInterpolationSpeed, _o.MaxInterpolationSpeed, _o.OffsetDistance1, _o.OffsetDistance2, offsetCurveOffset, _o.CenteringWaitTime, _o.StartupWaitTime, _o.NullMask);
	}
}

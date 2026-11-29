using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICameraLockParams : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float RelativeYawHardMin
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

	public float RelativeYawHardMax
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

	public float RelativePitchHardMin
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

	public float RelativePitchHardMax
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

	public float YawSignAdaptionLockDirection
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagYawSpeedMin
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

	public float RelativeRotationLagYawSpeedMax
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

	public float RelativeRotationLagYawAngleRange
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagPitchSpeedMin
	{
		get
		{
			int num = __p.__offset(20);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagPitchSpeedMax
	{
		get
		{
			int num = __p.__offset(22);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagPitchAngleRange
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagRatioMin
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagRatioMax
	{
		get
		{
			int num = __p.__offset(28);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagDistanceRangeMin
	{
		get
		{
			int num = __p.__offset(30);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public float RelativeRotationLagDistanceRangeMax
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICameraLockParams GetRootAsICameraLockParams(ByteBuffer _bb)
	{
		return GetRootAsICameraLockParams(_bb, default);
	}

	public static ICameraLockParams GetRootAsICameraLockParams(ByteBuffer _bb, ICameraLockParams obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICameraLockParams __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<ICameraLockParams> CreateICameraLockParams(FlatBufferBuilder builder, float RelativeYawHardMin = 0f, float RelativeYawHardMax = 0f, float RelativePitchHardMin = 0f, float RelativePitchHardMax = 0f, float YawSignAdaptionLockDirection = 0f, float RelativeRotationLagYawSpeedMin = 0f, float RelativeRotationLagYawSpeedMax = 0f, float RelativeRotationLagYawAngleRange = 0f, float RelativeRotationLagPitchSpeedMin = 0f, float RelativeRotationLagPitchSpeedMax = 0f, float RelativeRotationLagPitchAngleRange = 0f, float RelativeRotationLagRatioMin = 0f, float RelativeRotationLagRatioMax = 0f, float RelativeRotationLagDistanceRangeMin = 0f, float RelativeRotationLagDistanceRangeMax = 0f)
	{
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(15);
		AddRelativeRotationLagDistanceRangeMax(builder, RelativeRotationLagDistanceRangeMax);
		AddRelativeRotationLagDistanceRangeMin(builder, RelativeRotationLagDistanceRangeMin);
		AddRelativeRotationLagRatioMax(builder, RelativeRotationLagRatioMax);
		AddRelativeRotationLagRatioMin(builder, RelativeRotationLagRatioMin);
		AddRelativeRotationLagPitchAngleRange(builder, RelativeRotationLagPitchAngleRange);
		AddRelativeRotationLagPitchSpeedMax(builder, RelativeRotationLagPitchSpeedMax);
		AddRelativeRotationLagPitchSpeedMin(builder, RelativeRotationLagPitchSpeedMin);
		AddRelativeRotationLagYawAngleRange(builder, RelativeRotationLagYawAngleRange);
		AddRelativeRotationLagYawSpeedMax(builder, RelativeRotationLagYawSpeedMax);
		AddRelativeRotationLagYawSpeedMin(builder, RelativeRotationLagYawSpeedMin);
		AddYawSignAdaptionLockDirection(builder, YawSignAdaptionLockDirection);
		AddRelativePitchHardMax(builder, RelativePitchHardMax);
		AddRelativePitchHardMin(builder, RelativePitchHardMin);
		AddRelativeYawHardMax(builder, RelativeYawHardMax);
		AddRelativeYawHardMin(builder, RelativeYawHardMin);
		return EndICameraLockParams(builder);
	}

	public static void StartICameraLockParams(FlatBufferBuilder builder)
	{
		builder.StartTable(15);
	}

	public static void AddRelativeYawHardMin(FlatBufferBuilder builder, float relativeYawHardMin)
	{
		builder.AddFloat(0, relativeYawHardMin, 0.0);
	}

	public static void AddRelativeYawHardMax(FlatBufferBuilder builder, float relativeYawHardMax)
	{
		builder.AddFloat(1, relativeYawHardMax, 0.0);
	}

	public static void AddRelativePitchHardMin(FlatBufferBuilder builder, float relativePitchHardMin)
	{
		builder.AddFloat(2, relativePitchHardMin, 0.0);
	}

	public static void AddRelativePitchHardMax(FlatBufferBuilder builder, float relativePitchHardMax)
	{
		builder.AddFloat(3, relativePitchHardMax, 0.0);
	}

	public static void AddYawSignAdaptionLockDirection(FlatBufferBuilder builder, float yawSignAdaptionLockDirection)
	{
		builder.AddFloat(4, yawSignAdaptionLockDirection, 0.0);
	}

	public static void AddRelativeRotationLagYawSpeedMin(FlatBufferBuilder builder, float relativeRotationLagYawSpeedMin)
	{
		builder.AddFloat(5, relativeRotationLagYawSpeedMin, 0.0);
	}

	public static void AddRelativeRotationLagYawSpeedMax(FlatBufferBuilder builder, float relativeRotationLagYawSpeedMax)
	{
		builder.AddFloat(6, relativeRotationLagYawSpeedMax, 0.0);
	}

	public static void AddRelativeRotationLagYawAngleRange(FlatBufferBuilder builder, float relativeRotationLagYawAngleRange)
	{
		builder.AddFloat(7, relativeRotationLagYawAngleRange, 0.0);
	}

	public static void AddRelativeRotationLagPitchSpeedMin(FlatBufferBuilder builder, float relativeRotationLagPitchSpeedMin)
	{
		builder.AddFloat(8, relativeRotationLagPitchSpeedMin, 0.0);
	}

	public static void AddRelativeRotationLagPitchSpeedMax(FlatBufferBuilder builder, float relativeRotationLagPitchSpeedMax)
	{
		builder.AddFloat(9, relativeRotationLagPitchSpeedMax, 0.0);
	}

	public static void AddRelativeRotationLagPitchAngleRange(FlatBufferBuilder builder, float relativeRotationLagPitchAngleRange)
	{
		builder.AddFloat(10, relativeRotationLagPitchAngleRange, 0.0);
	}

	public static void AddRelativeRotationLagRatioMin(FlatBufferBuilder builder, float relativeRotationLagRatioMin)
	{
		builder.AddFloat(11, relativeRotationLagRatioMin, 0.0);
	}

	public static void AddRelativeRotationLagRatioMax(FlatBufferBuilder builder, float relativeRotationLagRatioMax)
	{
		builder.AddFloat(12, relativeRotationLagRatioMax, 0.0);
	}

	public static void AddRelativeRotationLagDistanceRangeMin(FlatBufferBuilder builder, float relativeRotationLagDistanceRangeMin)
	{
		builder.AddFloat(13, relativeRotationLagDistanceRangeMin, 0.0);
	}

	public static void AddRelativeRotationLagDistanceRangeMax(FlatBufferBuilder builder, float relativeRotationLagDistanceRangeMax)
	{
		builder.AddFloat(14, relativeRotationLagDistanceRangeMax, 0.0);
	}

	public static Offset<ICameraLockParams> EndICameraLockParams(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICameraLockParams>(builder.EndTable());
	}

	public ICameraLockParamsT UnPack()
	{
		ICameraLockParamsT cameraLockParamsT = new ICameraLockParamsT();
		UnPackTo(cameraLockParamsT);
		return cameraLockParamsT;
	}

	public void UnPackTo(ICameraLockParamsT _o)
	{
		_o.RelativeYawHardMin = RelativeYawHardMin;
		_o.RelativeYawHardMax = RelativeYawHardMax;
		_o.RelativePitchHardMin = RelativePitchHardMin;
		_o.RelativePitchHardMax = RelativePitchHardMax;
		_o.YawSignAdaptionLockDirection = YawSignAdaptionLockDirection;
		_o.RelativeRotationLagYawSpeedMin = RelativeRotationLagYawSpeedMin;
		_o.RelativeRotationLagYawSpeedMax = RelativeRotationLagYawSpeedMax;
		_o.RelativeRotationLagYawAngleRange = RelativeRotationLagYawAngleRange;
		_o.RelativeRotationLagPitchSpeedMin = RelativeRotationLagPitchSpeedMin;
		_o.RelativeRotationLagPitchSpeedMax = RelativeRotationLagPitchSpeedMax;
		_o.RelativeRotationLagPitchAngleRange = RelativeRotationLagPitchAngleRange;
		_o.RelativeRotationLagRatioMin = RelativeRotationLagRatioMin;
		_o.RelativeRotationLagRatioMax = RelativeRotationLagRatioMax;
		_o.RelativeRotationLagDistanceRangeMin = RelativeRotationLagDistanceRangeMin;
		_o.RelativeRotationLagDistanceRangeMax = RelativeRotationLagDistanceRangeMax;
	}

	public static Offset<ICameraLockParams> Pack(FlatBufferBuilder builder, ICameraLockParamsT _o)
	{
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateICameraLockParams(builder, _o.RelativeYawHardMin, _o.RelativeYawHardMax, _o.RelativePitchHardMin, _o.RelativePitchHardMax, _o.YawSignAdaptionLockDirection, _o.RelativeRotationLagYawSpeedMin, _o.RelativeRotationLagYawSpeedMax, _o.RelativeRotationLagYawAngleRange, _o.RelativeRotationLagPitchSpeedMin, _o.RelativeRotationLagPitchSpeedMax, _o.RelativeRotationLagPitchAngleRange, _o.RelativeRotationLagRatioMin, _o.RelativeRotationLagRatioMax, _o.RelativeRotationLagDistanceRangeMin, _o.RelativeRotationLagDistanceRangeMax);
	}
}

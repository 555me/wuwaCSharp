using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IAdjustFixedCameraRotateConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public float YawLimitMin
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

	public float YawLimitMax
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

	public float PitchLimitMin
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

	public float PitchLimitMax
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

	public float YawRotateSpeed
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

	public float PitchRotateSpeed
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IAdjustFixedCameraRotateConfig GetRootAsIAdjustFixedCameraRotateConfig(ByteBuffer _bb)
	{
		return GetRootAsIAdjustFixedCameraRotateConfig(_bb, default);
	}

	public static IAdjustFixedCameraRotateConfig GetRootAsIAdjustFixedCameraRotateConfig(ByteBuffer _bb, IAdjustFixedCameraRotateConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IAdjustFixedCameraRotateConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IAdjustFixedCameraRotateConfig> CreateIAdjustFixedCameraRotateConfig(FlatBufferBuilder builder, float YawLimitMin = 0f, float YawLimitMax = 0f, float PitchLimitMin = 0f, float PitchLimitMax = 0f, float YawRotateSpeed = 0f, float PitchRotateSpeed = 0f)
	{
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddPitchRotateSpeed(builder, PitchRotateSpeed);
		AddYawRotateSpeed(builder, YawRotateSpeed);
		AddPitchLimitMax(builder, PitchLimitMax);
		AddPitchLimitMin(builder, PitchLimitMin);
		AddYawLimitMax(builder, YawLimitMax);
		AddYawLimitMin(builder, YawLimitMin);
		return EndIAdjustFixedCameraRotateConfig(builder);
	}

	public static void StartIAdjustFixedCameraRotateConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddYawLimitMin(FlatBufferBuilder builder, float yawLimitMin)
	{
		builder.AddFloat(0, yawLimitMin, 0.0);
	}

	public static void AddYawLimitMax(FlatBufferBuilder builder, float yawLimitMax)
	{
		builder.AddFloat(1, yawLimitMax, 0.0);
	}

	public static void AddPitchLimitMin(FlatBufferBuilder builder, float pitchLimitMin)
	{
		builder.AddFloat(2, pitchLimitMin, 0.0);
	}

	public static void AddPitchLimitMax(FlatBufferBuilder builder, float pitchLimitMax)
	{
		builder.AddFloat(3, pitchLimitMax, 0.0);
	}

	public static void AddYawRotateSpeed(FlatBufferBuilder builder, float yawRotateSpeed)
	{
		builder.AddFloat(4, yawRotateSpeed, 0.0);
	}

	public static void AddPitchRotateSpeed(FlatBufferBuilder builder, float pitchRotateSpeed)
	{
		builder.AddFloat(5, pitchRotateSpeed, 0.0);
	}

	public static Offset<IAdjustFixedCameraRotateConfig> EndIAdjustFixedCameraRotateConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IAdjustFixedCameraRotateConfig>(builder.EndTable());
	}

	public IAdjustFixedCameraRotateConfigT UnPack()
	{
		IAdjustFixedCameraRotateConfigT adjustFixedCameraRotateConfigT = new IAdjustFixedCameraRotateConfigT();
		UnPackTo(adjustFixedCameraRotateConfigT);
		return adjustFixedCameraRotateConfigT;
	}

	public void UnPackTo(IAdjustFixedCameraRotateConfigT _o)
	{
		_o.YawLimitMin = YawLimitMin;
		_o.YawLimitMax = YawLimitMax;
		_o.PitchLimitMin = PitchLimitMin;
		_o.PitchLimitMax = PitchLimitMax;
		_o.YawRotateSpeed = YawRotateSpeed;
		_o.PitchRotateSpeed = PitchRotateSpeed;
	}

	public static Offset<IAdjustFixedCameraRotateConfig> Pack(FlatBufferBuilder builder, IAdjustFixedCameraRotateConfigT _o)
	{
		//IL_0032: Unknown result type (might be due to invalid IL or missing references)
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		return CreateIAdjustFixedCameraRotateConfig(builder, _o.YawLimitMin, _o.YawLimitMax, _o.PitchLimitMin, _o.PitchLimitMax, _o.YawRotateSpeed, _o.PitchRotateSpeed);
	}
}

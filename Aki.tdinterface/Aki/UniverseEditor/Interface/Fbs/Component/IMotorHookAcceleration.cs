using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IMotorHookAcceleration : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public int MaxSpeed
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

	public string SpeedSampleCurve
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorHookAcceleration GetRootAsIMotorHookAcceleration(ByteBuffer _bb)
	{
		return GetRootAsIMotorHookAcceleration(_bb, default);
	}

	public static IMotorHookAcceleration GetRootAsIMotorHookAcceleration(ByteBuffer _bb, IMotorHookAcceleration obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorHookAcceleration __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSpeedSampleCurveBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetSpeedSampleCurveArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public static Offset<IMotorHookAcceleration> CreateIMotorHookAcceleration(FlatBufferBuilder builder, int MaxSpeed = 0, StringOffset SpeedSampleCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0016: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(2);
		AddSpeedSampleCurve(builder, SpeedSampleCurveOffset);
		AddMaxSpeed(builder, MaxSpeed);
		return EndIMotorHookAcceleration(builder);
	}

	public static void StartIMotorHookAcceleration(FlatBufferBuilder builder)
	{
		builder.StartTable(2);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, int maxSpeed)
	{
		builder.AddInt(0, maxSpeed, 0);
	}

	public static void AddSpeedSampleCurve(FlatBufferBuilder builder, StringOffset speedSampleCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, speedSampleCurveOffset.Value, 0);
	}

	public static Offset<IMotorHookAcceleration> EndIMotorHookAcceleration(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorHookAcceleration>(builder.EndTable());
	}

	public IMotorHookAccelerationT UnPack()
	{
		IMotorHookAccelerationT motorHookAccelerationT = new IMotorHookAccelerationT();
		UnPackTo(motorHookAccelerationT);
		return motorHookAccelerationT;
	}

	public void UnPackTo(IMotorHookAccelerationT _o)
	{
		_o.MaxSpeed = MaxSpeed;
		_o.SpeedSampleCurve = SpeedSampleCurve;
	}

	public static Offset<IMotorHookAcceleration> Pack(FlatBufferBuilder builder, IMotorHookAccelerationT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_0034: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset speedSampleCurveOffset = ((_o.SpeedSampleCurve == null) ? default(StringOffset) : builder.CreateString(_o.SpeedSampleCurve));
		return CreateIMotorHookAcceleration(builder, _o.MaxSpeed, speedSampleCurveOffset);
	}
}

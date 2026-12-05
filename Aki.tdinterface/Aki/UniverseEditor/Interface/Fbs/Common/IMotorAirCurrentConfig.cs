using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Common;

public struct IMotorAirCurrentConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? Direction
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

	public IVectorInfo? Offset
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

	public float WindFieldDepth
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

	public float MaxAdditionalSpeed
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

	public string SpeedCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float SpeedTolerance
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

	public static IMotorAirCurrentConfig GetRootAsIMotorAirCurrentConfig(ByteBuffer _bb)
	{
		return GetRootAsIMotorAirCurrentConfig(_bb, default);
	}

	public static IMotorAirCurrentConfig GetRootAsIMotorAirCurrentConfig(ByteBuffer _bb, IMotorAirCurrentConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorAirCurrentConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetSpeedCurveBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetSpeedCurveArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public static Offset<IMotorAirCurrentConfig> CreateIMotorAirCurrentConfig(FlatBufferBuilder builder, Offset<IVectorInfo> DirectionOffset = default(Offset<IVectorInfo>), Offset<IVectorInfo> OffsetOffset = default(Offset<IVectorInfo>), float WindFieldDepth = 0f, float MaxAdditionalSpeed = 0f, StringOffset SpeedCurveOffset = default(StringOffset), float SpeedTolerance = 0f)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0027: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddSpeedTolerance(builder, SpeedTolerance);
		AddSpeedCurve(builder, SpeedCurveOffset);
		AddMaxAdditionalSpeed(builder, MaxAdditionalSpeed);
		AddWindFieldDepth(builder, WindFieldDepth);
		AddOffset(builder, OffsetOffset);
		AddDirection(builder, DirectionOffset);
		return EndIMotorAirCurrentConfig(builder);
	}

	public static void StartIMotorAirCurrentConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddDirection(FlatBufferBuilder builder, Offset<IVectorInfo> directionOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, directionOffset.Value, 0);
	}

	public static void AddOffset(FlatBufferBuilder builder, Offset<IVectorInfo> offsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, offsetOffset.Value, 0);
	}

	public static void AddWindFieldDepth(FlatBufferBuilder builder, float windFieldDepth)
	{
		builder.AddFloat(2, windFieldDepth, 0.0);
	}

	public static void AddMaxAdditionalSpeed(FlatBufferBuilder builder, float maxAdditionalSpeed)
	{
		builder.AddFloat(3, maxAdditionalSpeed, 0.0);
	}

	public static void AddSpeedCurve(FlatBufferBuilder builder, StringOffset speedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, speedCurveOffset.Value, 0);
	}

	public static void AddSpeedTolerance(FlatBufferBuilder builder, float speedTolerance)
	{
		builder.AddFloat(5, speedTolerance, 0.0);
	}

	public static Offset<IMotorAirCurrentConfig> EndIMotorAirCurrentConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorAirCurrentConfig>(builder.EndTable());
	}

	public IMotorAirCurrentConfigT UnPack()
	{
		IMotorAirCurrentConfigT motorAirCurrentConfigT = new IMotorAirCurrentConfigT();
		UnPackTo(motorAirCurrentConfigT);
		return motorAirCurrentConfigT;
	}

	public void UnPackTo(IMotorAirCurrentConfigT _o)
	{
		_o.Direction = (Direction.HasValue ? Direction.Value.UnPack() : null);
		_o.Offset = (Offset.HasValue ? Offset.Value.UnPack() : null);
		_o.WindFieldDepth = WindFieldDepth;
		_o.MaxAdditionalSpeed = MaxAdditionalSpeed;
		_o.SpeedCurve = SpeedCurve;
		_o.SpeedTolerance = SpeedTolerance;
	}

	public static Offset<IMotorAirCurrentConfig> Pack(FlatBufferBuilder builder, IMotorAirCurrentConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0046: Unknown result type (might be due to invalid IL or missing references)
		//IL_004c: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		//IL_004e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0071: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> directionOffset = ((_o.Direction == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Direction));
		Offset<IVectorInfo> offsetOffset = ((_o.Offset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Offset));
		StringOffset speedCurveOffset = ((_o.SpeedCurve == null) ? default(StringOffset) : builder.CreateString(_o.SpeedCurve));
		return CreateIMotorAirCurrentConfig(builder, directionOffset, offsetOffset, _o.WindFieldDepth, _o.MaxAdditionalSpeed, speedCurveOffset, _o.SpeedTolerance);
	}
}

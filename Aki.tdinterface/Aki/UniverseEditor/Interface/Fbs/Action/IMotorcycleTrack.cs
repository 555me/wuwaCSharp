using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorcycleTrack : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ESplineMovePattern Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ESplineMovePattern.PathLine;
			}
			return (ESplineMovePattern)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MaxOffsetDistance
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

	public bool IsOneWay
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

	public float LayerVerticalLimit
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

	public bool DynamicGravity
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float GravitySwitchAngularVelocity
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

	public int AutoExitDistance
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

	public bool DisableAutoForward
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public float LongitudinalAngleLimit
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

	public float ForwardAngleLimit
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

	public string ForwardAngleLimitCurve
	{
		get
		{
			int num = __p.__offset(24);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public string InputCorrectionCurve
	{
		get
		{
			int num = __p.__offset(26);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public float InputCorrectionBaseAngle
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

	public float CorrectionPredictionDistance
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

	public string AccelerationCorrectionCurve
	{
		get
		{
			int num = __p.__offset(32);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IAutomaticDrive? AutomaticDrive
	{
		get
		{
			int num = __p.__offset(34);
			if (num == 0)
			{
				return null;
			}
			return default(IAutomaticDrive).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public ushort NullMask
	{
		get
		{
			int num = __p.__offset(36);
			if (num == 0)
			{
				return 0;
			}
			return __p.bb.GetUshort(num + __p.bb_pos);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IMotorcycleTrack GetRootAsIMotorcycleTrack(ByteBuffer _bb)
	{
		return GetRootAsIMotorcycleTrack(_bb, default);
	}

	public static IMotorcycleTrack GetRootAsIMotorcycleTrack(ByteBuffer _bb, IMotorcycleTrack obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorcycleTrack __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetForwardAngleLimitCurveBytes()
	{
		return __p.__vector_as_span<byte>(24, 1);
	}

	public byte[] GetForwardAngleLimitCurveArray()
	{
		return __p.__vector_as_array<byte>(24);
	}

	public Span<byte> GetInputCorrectionCurveBytes()
	{
		return __p.__vector_as_span<byte>(26, 1);
	}

	public byte[] GetInputCorrectionCurveArray()
	{
		return __p.__vector_as_array<byte>(26);
	}

	public Span<byte> GetAccelerationCorrectionCurveBytes()
	{
		return __p.__vector_as_span<byte>(32, 1);
	}

	public byte[] GetAccelerationCorrectionCurveArray()
	{
		return __p.__vector_as_array<byte>(32);
	}

	public static Offset<IMotorcycleTrack> CreateIMotorcycleTrack(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float MaxOffsetDistance = 0f, bool IsOneWay = false, float LayerVerticalLimit = 0f, bool DynamicGravity = false, float GravitySwitchAngularVelocity = 0f, int AutoExitDistance = 0, bool DisableAutoForward = false, float LongitudinalAngleLimit = 0f, float ForwardAngleLimit = 0f, StringOffset ForwardAngleLimitCurveOffset = default(StringOffset), StringOffset InputCorrectionCurveOffset = default(StringOffset), float InputCorrectionBaseAngle = 0f, float CorrectionPredictionDistance = 0f, StringOffset AccelerationCorrectionCurveOffset = default(StringOffset), Offset<IAutomaticDrive> AutomaticDriveOffset = default(Offset<IAutomaticDrive>), ushort NullMask = 0)
	{
		//IL_0009: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Unknown result type (might be due to invalid IL or missing references)
		//IL_0029: Unknown result type (might be due to invalid IL or missing references)
		//IL_0031: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(17);
		AddAutomaticDrive(builder, AutomaticDriveOffset);
		AddAccelerationCorrectionCurve(builder, AccelerationCorrectionCurveOffset);
		AddCorrectionPredictionDistance(builder, CorrectionPredictionDistance);
		AddInputCorrectionBaseAngle(builder, InputCorrectionBaseAngle);
		AddInputCorrectionCurve(builder, InputCorrectionCurveOffset);
		AddForwardAngleLimitCurve(builder, ForwardAngleLimitCurveOffset);
		AddForwardAngleLimit(builder, ForwardAngleLimit);
		AddLongitudinalAngleLimit(builder, LongitudinalAngleLimit);
		AddAutoExitDistance(builder, AutoExitDistance);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddLayerVerticalLimit(builder, LayerVerticalLimit);
		AddMaxOffsetDistance(builder, MaxOffsetDistance);
		AddNullMask(builder, NullMask);
		AddDisableAutoForward(builder, DisableAutoForward);
		AddDynamicGravity(builder, DynamicGravity);
		AddIsOneWay(builder, IsOneWay);
		AddType(builder, Type);
		return EndIMotorcycleTrack(builder);
	}

	public static void StartIMotorcycleTrack(FlatBufferBuilder builder)
	{
		builder.StartTable(17);
	}

	public static void AddType(FlatBufferBuilder builder, ESplineMovePattern type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddMaxOffsetDistance(FlatBufferBuilder builder, float maxOffsetDistance)
	{
		builder.AddFloat(1, maxOffsetDistance, 0.0);
	}

	public static void AddIsOneWay(FlatBufferBuilder builder, bool isOneWay)
	{
		builder.AddBool(2, isOneWay, false);
	}

	public static void AddLayerVerticalLimit(FlatBufferBuilder builder, float layerVerticalLimit)
	{
		builder.AddFloat(3, layerVerticalLimit, 0.0);
	}

	public static void AddDynamicGravity(FlatBufferBuilder builder, bool dynamicGravity)
	{
		builder.AddBool(4, dynamicGravity, false);
	}

	public static void AddGravitySwitchAngularVelocity(FlatBufferBuilder builder, float gravitySwitchAngularVelocity)
	{
		builder.AddFloat(5, gravitySwitchAngularVelocity, 0.0);
	}

	public static void AddAutoExitDistance(FlatBufferBuilder builder, int autoExitDistance)
	{
		builder.AddInt(6, autoExitDistance, 0);
	}

	public static void AddDisableAutoForward(FlatBufferBuilder builder, bool disableAutoForward)
	{
		builder.AddBool(7, disableAutoForward, false);
	}

	public static void AddLongitudinalAngleLimit(FlatBufferBuilder builder, float longitudinalAngleLimit)
	{
		builder.AddFloat(8, longitudinalAngleLimit, 0.0);
	}

	public static void AddForwardAngleLimit(FlatBufferBuilder builder, float forwardAngleLimit)
	{
		builder.AddFloat(9, forwardAngleLimit, 0.0);
	}

	public static void AddForwardAngleLimitCurve(FlatBufferBuilder builder, StringOffset forwardAngleLimitCurveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(10, forwardAngleLimitCurveOffset.Value, 0);
	}

	public static void AddInputCorrectionCurve(FlatBufferBuilder builder, StringOffset inputCorrectionCurveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(11, inputCorrectionCurveOffset.Value, 0);
	}

	public static void AddInputCorrectionBaseAngle(FlatBufferBuilder builder, float inputCorrectionBaseAngle)
	{
		builder.AddFloat(12, inputCorrectionBaseAngle, 0.0);
	}

	public static void AddCorrectionPredictionDistance(FlatBufferBuilder builder, float correctionPredictionDistance)
	{
		builder.AddFloat(13, correctionPredictionDistance, 0.0);
	}

	public static void AddAccelerationCorrectionCurve(FlatBufferBuilder builder, StringOffset accelerationCorrectionCurveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(14, accelerationCorrectionCurveOffset.Value, 0);
	}

	public static void AddAutomaticDrive(FlatBufferBuilder builder, Offset<IAutomaticDrive> automaticDriveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(15, automaticDriveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, ushort nullMask)
	{
		builder.AddUshort(16, nullMask, (ushort)0);
	}

	public static Offset<IMotorcycleTrack> EndIMotorcycleTrack(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorcycleTrack>(builder.EndTable());
	}

	public IMotorcycleTrackT UnPack()
	{
		IMotorcycleTrackT motorcycleTrackT = new IMotorcycleTrackT();
		UnPackTo(motorcycleTrackT);
		return motorcycleTrackT;
	}

	public void UnPackTo(IMotorcycleTrackT _o)
	{
		_o.Type = Type;
		_o.MaxOffsetDistance = MaxOffsetDistance;
		_o.IsOneWay = IsOneWay;
		_o.LayerVerticalLimit = LayerVerticalLimit;
		_o.DynamicGravity = DynamicGravity;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.AutoExitDistance = AutoExitDistance;
		_o.DisableAutoForward = DisableAutoForward;
		_o.LongitudinalAngleLimit = LongitudinalAngleLimit;
		_o.ForwardAngleLimit = ForwardAngleLimit;
		_o.ForwardAngleLimitCurve = ForwardAngleLimitCurve;
		_o.InputCorrectionCurve = InputCorrectionCurve;
		_o.InputCorrectionBaseAngle = InputCorrectionBaseAngle;
		_o.CorrectionPredictionDistance = CorrectionPredictionDistance;
		_o.AccelerationCorrectionCurve = AccelerationCorrectionCurve;
		_o.AutomaticDrive = (AutomaticDrive.HasValue ? AutomaticDrive.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorcycleTrack> Pack(FlatBufferBuilder builder, IMotorcycleTrackT _o)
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
		//IL_00cf: Unknown result type (might be due to invalid IL or missing references)
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dd: Unknown result type (might be due to invalid IL or missing references)
		//IL_00de: Unknown result type (might be due to invalid IL or missing references)
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset forwardAngleLimitCurveOffset = ((_o.ForwardAngleLimitCurve == null) ? default(StringOffset) : builder.CreateString(_o.ForwardAngleLimitCurve));
		StringOffset inputCorrectionCurveOffset = ((_o.InputCorrectionCurve == null) ? default(StringOffset) : builder.CreateString(_o.InputCorrectionCurve));
		StringOffset accelerationCorrectionCurveOffset = ((_o.AccelerationCorrectionCurve == null) ? default(StringOffset) : builder.CreateString(_o.AccelerationCorrectionCurve));
		Offset<IAutomaticDrive> automaticDriveOffset = ((_o.AutomaticDrive == null) ? default(Offset<IAutomaticDrive>) : IAutomaticDrive.Pack(builder, _o.AutomaticDrive));
		return CreateIMotorcycleTrack(builder, _o.Type, _o.MaxOffsetDistance, _o.IsOneWay, _o.LayerVerticalLimit, _o.DynamicGravity, _o.GravitySwitchAngularVelocity, _o.AutoExitDistance, _o.DisableAutoForward, _o.LongitudinalAngleLimit, _o.ForwardAngleLimit, forwardAngleLimitCurveOffset, inputCorrectionCurveOffset, _o.InputCorrectionBaseAngle, _o.CorrectionPredictionDistance, accelerationCorrectionCurveOffset, automaticDriveOffset, _o.NullMask);
	}
}

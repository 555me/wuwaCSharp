using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMechaAirPassageMove : IFlatbufferObject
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

	public float ForwardAngleLimit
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

	public string ForwardAngleLimitCurve
	{
		get
		{
			int num = __p.__offset(20);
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
			int num = __p.__offset(22);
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
			int num = __p.__offset(24);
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
			int num = __p.__offset(26);
			if (num == 0)
			{
				return 0f;
			}
			return __p.bb.GetFloat(num + __p.bb_pos);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(28);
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

	public static IMechaAirPassageMove GetRootAsIMechaAirPassageMove(ByteBuffer _bb)
	{
		return GetRootAsIMechaAirPassageMove(_bb, default);
	}

	public static IMechaAirPassageMove GetRootAsIMechaAirPassageMove(ByteBuffer _bb, IMechaAirPassageMove obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMechaAirPassageMove __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetForwardAngleLimitCurveBytes()
	{
		return __p.__vector_as_span<byte>(20, 1);
	}

	public byte[] GetForwardAngleLimitCurveArray()
	{
		return __p.__vector_as_array<byte>(20);
	}

	public Span<byte> GetInputCorrectionCurveBytes()
	{
		return __p.__vector_as_span<byte>(22, 1);
	}

	public byte[] GetInputCorrectionCurveArray()
	{
		return __p.__vector_as_array<byte>(22);
	}

	public static Offset<IMechaAirPassageMove> CreateIMechaAirPassageMove(FlatBufferBuilder builder, ESplineMovePattern Type = ESplineMovePattern.PathLine, float MaxOffsetDistance = 0f, bool IsOneWay = false, float LayerVerticalLimit = 0f, bool DynamicGravity = false, float GravitySwitchAngularVelocity = 0f, int AutoExitDistance = 0, float ForwardAngleLimit = 0f, StringOffset ForwardAngleLimitCurveOffset = default(StringOffset), StringOffset InputCorrectionCurveOffset = default(StringOffset), float InputCorrectionBaseAngle = 0f, float CorrectionPredictionDistance = 0f, byte NullMask = 0)
	{
		//IL_0019: Unknown result type (might be due to invalid IL or missing references)
		//IL_0021: Unknown result type (might be due to invalid IL or missing references)
		//IL_006e: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(13);
		AddCorrectionPredictionDistance(builder, CorrectionPredictionDistance);
		AddInputCorrectionBaseAngle(builder, InputCorrectionBaseAngle);
		AddInputCorrectionCurve(builder, InputCorrectionCurveOffset);
		AddForwardAngleLimitCurve(builder, ForwardAngleLimitCurveOffset);
		AddForwardAngleLimit(builder, ForwardAngleLimit);
		AddAutoExitDistance(builder, AutoExitDistance);
		AddGravitySwitchAngularVelocity(builder, GravitySwitchAngularVelocity);
		AddLayerVerticalLimit(builder, LayerVerticalLimit);
		AddMaxOffsetDistance(builder, MaxOffsetDistance);
		AddNullMask(builder, NullMask);
		AddDynamicGravity(builder, DynamicGravity);
		AddIsOneWay(builder, IsOneWay);
		AddType(builder, Type);
		return EndIMechaAirPassageMove(builder);
	}

	public static void StartIMechaAirPassageMove(FlatBufferBuilder builder)
	{
		builder.StartTable(13);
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

	public static void AddForwardAngleLimit(FlatBufferBuilder builder, float forwardAngleLimit)
	{
		builder.AddFloat(7, forwardAngleLimit, 0.0);
	}

	public static void AddForwardAngleLimitCurve(FlatBufferBuilder builder, StringOffset forwardAngleLimitCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(8, forwardAngleLimitCurveOffset.Value, 0);
	}

	public static void AddInputCorrectionCurve(FlatBufferBuilder builder, StringOffset inputCorrectionCurveOffset)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(9, inputCorrectionCurveOffset.Value, 0);
	}

	public static void AddInputCorrectionBaseAngle(FlatBufferBuilder builder, float inputCorrectionBaseAngle)
	{
		builder.AddFloat(10, inputCorrectionBaseAngle, 0.0);
	}

	public static void AddCorrectionPredictionDistance(FlatBufferBuilder builder, float correctionPredictionDistance)
	{
		builder.AddFloat(11, correctionPredictionDistance, 0.0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(12, nullMask, (byte)0);
	}

	public static Offset<IMechaAirPassageMove> EndIMechaAirPassageMove(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMechaAirPassageMove>(builder.EndTable());
	}

	public IMechaAirPassageMoveT UnPack()
	{
		IMechaAirPassageMoveT mechaAirPassageMoveT = new IMechaAirPassageMoveT();
		UnPackTo(mechaAirPassageMoveT);
		return mechaAirPassageMoveT;
	}

	public void UnPackTo(IMechaAirPassageMoveT _o)
	{
		_o.Type = Type;
		_o.MaxOffsetDistance = MaxOffsetDistance;
		_o.IsOneWay = IsOneWay;
		_o.LayerVerticalLimit = LayerVerticalLimit;
		_o.DynamicGravity = DynamicGravity;
		_o.GravitySwitchAngularVelocity = GravitySwitchAngularVelocity;
		_o.AutoExitDistance = AutoExitDistance;
		_o.ForwardAngleLimit = ForwardAngleLimit;
		_o.ForwardAngleLimitCurve = ForwardAngleLimitCurve;
		_o.InputCorrectionCurve = InputCorrectionCurve;
		_o.InputCorrectionBaseAngle = InputCorrectionBaseAngle;
		_o.CorrectionPredictionDistance = CorrectionPredictionDistance;
		_o.NullMask = NullMask;
	}

	public static Offset<IMechaAirPassageMove> Pack(FlatBufferBuilder builder, IMechaAirPassageMoveT _o)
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
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_007f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset forwardAngleLimitCurveOffset = ((_o.ForwardAngleLimitCurve == null) ? default(StringOffset) : builder.CreateString(_o.ForwardAngleLimitCurve));
		StringOffset inputCorrectionCurveOffset = ((_o.InputCorrectionCurve == null) ? default(StringOffset) : builder.CreateString(_o.InputCorrectionCurve));
		return CreateIMechaAirPassageMove(builder, _o.Type, _o.MaxOffsetDistance, _o.IsOneWay, _o.LayerVerticalLimit, _o.DynamicGravity, _o.GravitySwitchAngularVelocity, _o.AutoExitDistance, _o.ForwardAngleLimit, forwardAngleLimitCurveOffset, inputCorrectionCurveOffset, _o.InputCorrectionBaseAngle, _o.CorrectionPredictionDistance, _o.NullMask);
	}
}

using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct IMotorCatapultParam : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public IVectorInfo? P1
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

	public IVectorInfo? P2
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

	public float Gravity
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

	public float Time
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

	public string MotionCurve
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

	public IVectorInfo? P2Rot
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public string P2RotCurve
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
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

	public static IMotorCatapultParam GetRootAsIMotorCatapultParam(ByteBuffer _bb)
	{
		return GetRootAsIMotorCatapultParam(_bb, default);
	}

	public static IMotorCatapultParam GetRootAsIMotorCatapultParam(ByteBuffer _bb, IMotorCatapultParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IMotorCatapultParam __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetMotionCurveBytes()
	{
		return __p.__vector_as_span<byte>(12, 1);
	}

	public byte[] GetMotionCurveArray()
	{
		return __p.__vector_as_array<byte>(12);
	}

	public Span<byte> GetP2RotCurveBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetP2RotCurveArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<IMotorCatapultParam> CreateIMotorCatapultParam(FlatBufferBuilder builder, Offset<IVectorInfo> P1Offset = default(Offset<IVectorInfo>), Offset<IVectorInfo> P2Offset = default(Offset<IVectorInfo>), float Gravity = 0f, float Time = 0f, StringOffset MotionCurveOffset = default(StringOffset), Offset<IVectorInfo> P2RotOffset = default(Offset<IVectorInfo>), StringOffset P2RotCurveOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_002f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0036: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddP2RotCurve(builder, P2RotCurveOffset);
		AddP2Rot(builder, P2RotOffset);
		AddMotionCurve(builder, MotionCurveOffset);
		AddTime(builder, Time);
		AddGravity(builder, Gravity);
		AddP2(builder, P2Offset);
		AddP1(builder, P1Offset);
		AddNullMask(builder, NullMask);
		return EndIMotorCatapultParam(builder);
	}

	public static void StartIMotorCatapultParam(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddP1(FlatBufferBuilder builder, Offset<IVectorInfo> p1Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, p1Offset.Value, 0);
	}

	public static void AddP2(FlatBufferBuilder builder, Offset<IVectorInfo> p2Offset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, p2Offset.Value, 0);
	}

	public static void AddGravity(FlatBufferBuilder builder, float gravity)
	{
		builder.AddFloat(2, gravity, 0.0);
	}

	public static void AddTime(FlatBufferBuilder builder, float time)
	{
		builder.AddFloat(3, time, 0.0);
	}

	public static void AddMotionCurve(FlatBufferBuilder builder, StringOffset motionCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, motionCurveOffset.Value, 0);
	}

	public static void AddP2Rot(FlatBufferBuilder builder, Offset<IVectorInfo> p2RotOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, p2RotOffset.Value, 0);
	}

	public static void AddP2RotCurve(FlatBufferBuilder builder, StringOffset p2RotCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, p2RotCurveOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IMotorCatapultParam> EndIMotorCatapultParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IMotorCatapultParam>(builder.EndTable());
	}

	public IMotorCatapultParamT UnPack()
	{
		IMotorCatapultParamT motorCatapultParamT = new IMotorCatapultParamT();
		UnPackTo(motorCatapultParamT);
		return motorCatapultParamT;
	}

	public void UnPackTo(IMotorCatapultParamT _o)
	{
		_o.P1 = (P1.HasValue ? P1.Value.UnPack() : null);
		_o.P2 = (P2.HasValue ? P2.Value.UnPack() : null);
		_o.Gravity = Gravity;
		_o.Time = Time;
		_o.MotionCurve = MotionCurve;
		_o.P2Rot = (P2Rot.HasValue ? P2Rot.Value.UnPack() : null);
		_o.P2RotCurve = P2RotCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<IMotorCatapultParam> Pack(FlatBufferBuilder builder, IMotorCatapultParamT _o)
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
		//IL_00aa: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b6: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c3: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c4: Unknown result type (might be due to invalid IL or missing references)
		//IL_00c5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00cd: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> p1Offset = ((_o.P1 == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.P1));
		Offset<IVectorInfo> p2Offset = ((_o.P2 == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.P2));
		StringOffset motionCurveOffset = ((_o.MotionCurve == null) ? default(StringOffset) : builder.CreateString(_o.MotionCurve));
		Offset<IVectorInfo> p2RotOffset = ((_o.P2Rot == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.P2Rot));
		StringOffset p2RotCurveOffset = ((_o.P2RotCurve == null) ? default(StringOffset) : builder.CreateString(_o.P2RotCurve));
		return CreateIMotorCatapultParam(builder, p1Offset, p2Offset, _o.Gravity, _o.Time, motionCurveOffset, p2RotOffset, p2RotCurveOffset, _o.NullMask);
	}
}

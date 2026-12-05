using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Action;

public struct ICatapultParam : IFlatbufferObject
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

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(14);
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

	public static ICatapultParam GetRootAsICatapultParam(ByteBuffer _bb)
	{
		return GetRootAsICatapultParam(_bb, default);
	}

	public static ICatapultParam GetRootAsICatapultParam(ByteBuffer _bb, ICatapultParam obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICatapultParam __assign(int _i, ByteBuffer _bb)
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

	public static Offset<ICatapultParam> CreateICatapultParam(FlatBufferBuilder builder, Offset<IVectorInfo> P1Offset = default(Offset<IVectorInfo>), Offset<IVectorInfo> P2Offset = default(Offset<IVectorInfo>), float Gravity = 0f, float Time = 0f, StringOffset MotionCurveOffset = default(StringOffset), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_001f: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddMotionCurve(builder, MotionCurveOffset);
		AddTime(builder, Time);
		AddGravity(builder, Gravity);
		AddP2(builder, P2Offset);
		AddP1(builder, P1Offset);
		AddNullMask(builder, NullMask);
		return EndICatapultParam(builder);
	}

	public static void StartICatapultParam(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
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

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(5, nullMask, (byte)0);
	}

	public static Offset<ICatapultParam> EndICatapultParam(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICatapultParam>(builder.EndTable());
	}

	public ICatapultParamT UnPack()
	{
		ICatapultParamT catapultParamT = new ICatapultParamT();
		UnPackTo(catapultParamT);
		return catapultParamT;
	}

	public void UnPackTo(ICatapultParamT _o)
	{
		_o.P1 = (P1.HasValue ? P1.Value.UnPack() : null);
		_o.P2 = (P2.HasValue ? P2.Value.UnPack() : null);
		_o.Gravity = Gravity;
		_o.Time = Time;
		_o.MotionCurve = MotionCurve;
		_o.NullMask = NullMask;
	}

	public static Offset<ICatapultParam> Pack(FlatBufferBuilder builder, ICatapultParamT _o)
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
		Offset<IVectorInfo> p1Offset = ((_o.P1 == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.P1));
		Offset<IVectorInfo> p2Offset = ((_o.P2 == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.P2));
		StringOffset motionCurveOffset = ((_o.MotionCurve == null) ? default(StringOffset) : builder.CreateString(_o.MotionCurve));
		return CreateICatapultParam(builder, p1Offset, p2Offset, _o.Gravity, _o.Time, motionCurveOffset, _o.NullMask);
	}
}

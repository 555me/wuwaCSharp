using System;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowMotionTrackTarget : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EThrowMotion Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EThrowMotion.Projectile;
			}
			return (EThrowMotion)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float Velocity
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

	public string VelocityCurve
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public IVectorInfo? VelocityOffset
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return default(IVectorInfo).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public float AngularVelocity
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

	public string AngularVelocityCurve
	{
		get
		{
			int num = __p.__offset(14);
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

	public static IThrowMotionTrackTarget GetRootAsIThrowMotionTrackTarget(ByteBuffer _bb)
	{
		return GetRootAsIThrowMotionTrackTarget(_bb, default);
	}

	public static IThrowMotionTrackTarget GetRootAsIThrowMotionTrackTarget(ByteBuffer _bb, IThrowMotionTrackTarget obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowMotionTrackTarget __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetVelocityCurveBytes()
	{
		return __p.__vector_as_span<byte>(8, 1);
	}

	public byte[] GetVelocityCurveArray()
	{
		return __p.__vector_as_array<byte>(8);
	}

	public Span<byte> GetAngularVelocityCurveBytes()
	{
		return __p.__vector_as_span<byte>(14, 1);
	}

	public byte[] GetAngularVelocityCurveArray()
	{
		return __p.__vector_as_array<byte>(14);
	}

	public static Offset<IThrowMotionTrackTarget> CreateIThrowMotionTrackTarget(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile, float Velocity = 0f, StringOffset VelocityCurveOffset = default(StringOffset), Offset<IVectorInfo> VelocityOffsetOffset = default(Offset<IVectorInfo>), float AngularVelocity = 0f, StringOffset AngularVelocityCurveOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0018: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0035: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(6);
		AddAngularVelocityCurve(builder, AngularVelocityCurveOffset);
		AddAngularVelocity(builder, AngularVelocity);
		AddVelocityOffset(builder, VelocityOffsetOffset);
		AddVelocityCurve(builder, VelocityCurveOffset);
		AddVelocity(builder, Velocity);
		AddType(builder, Type);
		return EndIThrowMotionTrackTarget(builder);
	}

	public static void StartIThrowMotionTrackTarget(FlatBufferBuilder builder)
	{
		builder.StartTable(6);
	}

	public static void AddType(FlatBufferBuilder builder, EThrowMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVelocity(FlatBufferBuilder builder, float velocity)
	{
		builder.AddFloat(1, velocity, 0.0);
	}

	public static void AddVelocityCurve(FlatBufferBuilder builder, StringOffset velocityCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, velocityCurveOffset.Value, 0);
	}

	public static void AddVelocityOffset(FlatBufferBuilder builder, Offset<IVectorInfo> velocityOffsetOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, velocityOffsetOffset.Value, 0);
	}

	public static void AddAngularVelocity(FlatBufferBuilder builder, float angularVelocity)
	{
		builder.AddFloat(4, angularVelocity, 0.0);
	}

	public static void AddAngularVelocityCurve(FlatBufferBuilder builder, StringOffset angularVelocityCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, angularVelocityCurveOffset.Value, 0);
	}

	public static Offset<IThrowMotionTrackTarget> EndIThrowMotionTrackTarget(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowMotionTrackTarget>(builder.EndTable());
	}

	public IThrowMotionTrackTargetT UnPack()
	{
		IThrowMotionTrackTargetT throwMotionTrackTargetT = new IThrowMotionTrackTargetT();
		UnPackTo(throwMotionTrackTargetT);
		return throwMotionTrackTargetT;
	}

	public void UnPackTo(IThrowMotionTrackTargetT _o)
	{
		_o.Type = Type;
		_o.Velocity = Velocity;
		_o.VelocityCurve = VelocityCurve;
		_o.VelocityOffset = (VelocityOffset.HasValue ? VelocityOffset.Value.UnPack() : null);
		_o.AngularVelocity = AngularVelocity;
		_o.AngularVelocityCurve = AngularVelocityCurve;
	}

	public static Offset<IThrowMotionTrackTarget> Pack(FlatBufferBuilder builder, IThrowMotionTrackTargetT _o)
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
		//IL_007d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0085: Unknown result type (might be due to invalid IL or missing references)
		//IL_0086: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset velocityCurveOffset = ((_o.VelocityCurve == null) ? default(StringOffset) : builder.CreateString(_o.VelocityCurve));
		Offset<IVectorInfo> velocityOffsetOffset = ((_o.VelocityOffset == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.VelocityOffset));
		StringOffset angularVelocityCurveOffset = ((_o.AngularVelocityCurve == null) ? default(StringOffset) : builder.CreateString(_o.AngularVelocityCurve));
		return CreateIThrowMotionTrackTarget(builder, _o.Type, _o.Velocity, velocityCurveOffset, velocityOffsetOffset, _o.AngularVelocity, angularVelocityCurveOffset);
	}
}

using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ICircumnutation : IFlatbufferObject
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

	public EDirection Direction
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return EDirection.Right;
			}
			return (EDirection)__p.bb.Get(num + __p.bb_pos);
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

	public float RotationSpeed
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

	public string AngularVelocityCurve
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

	public IRenderTrajectoryConfig? RenderTrajectoryConfig
	{
		get
		{
			int num = __p.__offset(18);
			if (num == 0)
			{
				return null;
			}
			return default(IRenderTrajectoryConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static ICircumnutation GetRootAsICircumnutation(ByteBuffer _bb)
	{
		return GetRootAsICircumnutation(_bb, default);
	}

	public static ICircumnutation GetRootAsICircumnutation(ByteBuffer _bb, ICircumnutation obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ICircumnutation __assign(int _i, ByteBuffer _bb)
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
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetAngularVelocityCurveArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public static Offset<ICircumnutation> CreateICircumnutation(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile, float Velocity = 0f, StringOffset VelocityCurveOffset = default(StringOffset), EDirection Direction = EDirection.Right, float AngularVelocity = 0f, float RotationSpeed = 0f, StringOffset AngularVelocityCurveOffset = default(StringOffset), Offset<IRenderTrajectoryConfig> RenderTrajectoryConfigOffset = default(Offset<IRenderTrajectoryConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0028: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddRenderTrajectoryConfig(builder, RenderTrajectoryConfigOffset);
		AddAngularVelocityCurve(builder, AngularVelocityCurveOffset);
		AddRotationSpeed(builder, RotationSpeed);
		AddAngularVelocity(builder, AngularVelocity);
		AddVelocityCurve(builder, VelocityCurveOffset);
		AddVelocity(builder, Velocity);
		AddDirection(builder, Direction);
		AddType(builder, Type);
		return EndICircumnutation(builder);
	}

	public static void StartICircumnutation(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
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

	public static void AddDirection(FlatBufferBuilder builder, EDirection direction)
	{
		builder.AddByte(3, (byte)direction, (byte)0);
	}

	public static void AddAngularVelocity(FlatBufferBuilder builder, float angularVelocity)
	{
		builder.AddFloat(4, angularVelocity, 0.0);
	}

	public static void AddRotationSpeed(FlatBufferBuilder builder, float rotationSpeed)
	{
		builder.AddFloat(5, rotationSpeed, 0.0);
	}

	public static void AddAngularVelocityCurve(FlatBufferBuilder builder, StringOffset angularVelocityCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, angularVelocityCurveOffset.Value, 0);
	}

	public static void AddRenderTrajectoryConfig(FlatBufferBuilder builder, Offset<IRenderTrajectoryConfig> renderTrajectoryConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, renderTrajectoryConfigOffset.Value, 0);
	}

	public static Offset<ICircumnutation> EndICircumnutation(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ICircumnutation>(builder.EndTable());
	}

	public ICircumnutationT UnPack()
	{
		ICircumnutationT circumnutationT = new ICircumnutationT();
		UnPackTo(circumnutationT);
		return circumnutationT;
	}

	public void UnPackTo(ICircumnutationT _o)
	{
		_o.Type = Type;
		_o.Velocity = Velocity;
		_o.VelocityCurve = VelocityCurve;
		_o.Direction = Direction;
		_o.AngularVelocity = AngularVelocity;
		_o.RotationSpeed = RotationSpeed;
		_o.AngularVelocityCurve = AngularVelocityCurve;
		_o.RenderTrajectoryConfig = (RenderTrajectoryConfig.HasValue ? RenderTrajectoryConfig.Value.UnPack() : null);
	}

	public static Offset<ICircumnutation> Pack(FlatBufferBuilder builder, ICircumnutationT _o)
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
		//IL_0090: Unknown result type (might be due to invalid IL or missing references)
		//IL_0091: Unknown result type (might be due to invalid IL or missing references)
		//IL_0092: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset velocityCurveOffset = ((_o.VelocityCurve == null) ? default(StringOffset) : builder.CreateString(_o.VelocityCurve));
		StringOffset angularVelocityCurveOffset = ((_o.AngularVelocityCurve == null) ? default(StringOffset) : builder.CreateString(_o.AngularVelocityCurve));
		Offset<IRenderTrajectoryConfig> renderTrajectoryConfigOffset = ((_o.RenderTrajectoryConfig == null) ? default(Offset<IRenderTrajectoryConfig>) : IRenderTrajectoryConfig.Pack(builder, _o.RenderTrajectoryConfig));
		return CreateICircumnutation(builder, _o.Type, _o.Velocity, velocityCurveOffset, _o.Direction, _o.AngularVelocity, _o.RotationSpeed, angularVelocityCurveOffset, renderTrajectoryConfigOffset);
	}
}

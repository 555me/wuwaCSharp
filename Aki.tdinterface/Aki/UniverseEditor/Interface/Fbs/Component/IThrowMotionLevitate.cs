using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowMotionLevitate : IFlatbufferObject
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

	public float MoveTime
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

	public float RayRadius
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

	public IRenderTrajectoryConfig? RenderTrajectoryConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IRenderTrajectoryConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public byte NullMask
	{
		get
		{
			int num = __p.__offset(16);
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

	public static IThrowMotionLevitate GetRootAsIThrowMotionLevitate(ByteBuffer _bb)
	{
		return GetRootAsIThrowMotionLevitate(_bb, default);
	}

	public static IThrowMotionLevitate GetRootAsIThrowMotionLevitate(ByteBuffer _bb, IThrowMotionLevitate obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowMotionLevitate __assign(int _i, ByteBuffer _bb)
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

	public static Offset<IThrowMotionLevitate> CreateIThrowMotionLevitate(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile, float Velocity = 0f, StringOffset VelocityCurveOffset = default(StringOffset), float MoveTime = 0f, float RayRadius = 0f, Offset<IRenderTrajectoryConfig> RenderTrajectoryConfigOffset = default(Offset<IRenderTrajectoryConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_003d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(7);
		AddRenderTrajectoryConfig(builder, RenderTrajectoryConfigOffset);
		AddRayRadius(builder, RayRadius);
		AddMoveTime(builder, MoveTime);
		AddVelocityCurve(builder, VelocityCurveOffset);
		AddVelocity(builder, Velocity);
		AddNullMask(builder, NullMask);
		AddType(builder, Type);
		return EndIThrowMotionLevitate(builder);
	}

	public static void StartIThrowMotionLevitate(FlatBufferBuilder builder)
	{
		builder.StartTable(7);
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

	public static void AddMoveTime(FlatBufferBuilder builder, float moveTime)
	{
		builder.AddFloat(3, moveTime, 0.0);
	}

	public static void AddRayRadius(FlatBufferBuilder builder, float rayRadius)
	{
		builder.AddFloat(4, rayRadius, 0.0);
	}

	public static void AddRenderTrajectoryConfig(FlatBufferBuilder builder, Offset<IRenderTrajectoryConfig> renderTrajectoryConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, renderTrajectoryConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(6, nullMask, (byte)0);
	}

	public static Offset<IThrowMotionLevitate> EndIThrowMotionLevitate(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowMotionLevitate>(builder.EndTable());
	}

	public IThrowMotionLevitateT UnPack()
	{
		IThrowMotionLevitateT throwMotionLevitateT = new IThrowMotionLevitateT();
		UnPackTo(throwMotionLevitateT);
		return throwMotionLevitateT;
	}

	public void UnPackTo(IThrowMotionLevitateT _o)
	{
		_o.Type = Type;
		_o.Velocity = Velocity;
		_o.VelocityCurve = VelocityCurve;
		_o.MoveTime = MoveTime;
		_o.RayRadius = RayRadius;
		_o.RenderTrajectoryConfig = (RenderTrajectoryConfig.HasValue ? RenderTrajectoryConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IThrowMotionLevitate> Pack(FlatBufferBuilder builder, IThrowMotionLevitateT _o)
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
		//IL_004d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0068: Unknown result type (might be due to invalid IL or missing references)
		//IL_006f: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset velocityCurveOffset = ((_o.VelocityCurve == null) ? default(StringOffset) : builder.CreateString(_o.VelocityCurve));
		Offset<IRenderTrajectoryConfig> renderTrajectoryConfigOffset = ((_o.RenderTrajectoryConfig == null) ? default(Offset<IRenderTrajectoryConfig>) : IRenderTrajectoryConfig.Pack(builder, _o.RenderTrajectoryConfig));
		return CreateIThrowMotionLevitate(builder, _o.Type, _o.Velocity, velocityCurveOffset, _o.MoveTime, _o.RayRadius, renderTrajectoryConfigOffset, _o.NullMask);
	}
}

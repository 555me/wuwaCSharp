using System;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IProjectileMotion : IFlatbufferObject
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

	public float AngularVelocity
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

	public string CameraShake
	{
		get
		{
			int num = __p.__offset(10);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public ISpeedCurveMotion? MatchSpeedCurve
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return null;
			}
			return default(ISpeedCurveMotion).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IProjectileMotion GetRootAsIProjectileMotion(ByteBuffer _bb)
	{
		return GetRootAsIProjectileMotion(_bb, default);
	}

	public static IProjectileMotion GetRootAsIProjectileMotion(ByteBuffer _bb, IProjectileMotion obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IProjectileMotion __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetCameraShakeBytes()
	{
		return __p.__vector_as_span<byte>(10, 1);
	}

	public byte[] GetCameraShakeArray()
	{
		return __p.__vector_as_array<byte>(10);
	}

	public static Offset<IProjectileMotion> CreateIProjectileMotion(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile, float Velocity = 0f, float AngularVelocity = 0f, StringOffset CameraShakeOffset = default(StringOffset), Offset<ISpeedCurveMotion> MatchSpeedCurveOffset = default(Offset<ISpeedCurveMotion>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(5);
		AddMatchSpeedCurve(builder, MatchSpeedCurveOffset);
		AddCameraShake(builder, CameraShakeOffset);
		AddAngularVelocity(builder, AngularVelocity);
		AddVelocity(builder, Velocity);
		AddType(builder, Type);
		return EndIProjectileMotion(builder);
	}

	public static void StartIProjectileMotion(FlatBufferBuilder builder)
	{
		builder.StartTable(5);
	}

	public static void AddType(FlatBufferBuilder builder, EThrowMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVelocity(FlatBufferBuilder builder, float velocity)
	{
		builder.AddFloat(1, velocity, 0.0);
	}

	public static void AddAngularVelocity(FlatBufferBuilder builder, float angularVelocity)
	{
		builder.AddFloat(2, angularVelocity, 0.0);
	}

	public static void AddCameraShake(FlatBufferBuilder builder, StringOffset cameraShakeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(3, cameraShakeOffset.Value, 0);
	}

	public static void AddMatchSpeedCurve(FlatBufferBuilder builder, Offset<ISpeedCurveMotion> matchSpeedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(4, matchSpeedCurveOffset.Value, 0);
	}

	public static Offset<IProjectileMotion> EndIProjectileMotion(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IProjectileMotion>(builder.EndTable());
	}

	public IProjectileMotionT UnPack()
	{
		IProjectileMotionT projectileMotionT = new IProjectileMotionT();
		UnPackTo(projectileMotionT);
		return projectileMotionT;
	}

	public void UnPackTo(IProjectileMotionT _o)
	{
		_o.Type = Type;
		_o.Velocity = Velocity;
		_o.AngularVelocity = AngularVelocity;
		_o.CameraShake = CameraShake;
		_o.MatchSpeedCurve = (MatchSpeedCurve.HasValue ? MatchSpeedCurve.Value.UnPack() : null);
	}

	public static Offset<IProjectileMotion> Pack(FlatBufferBuilder builder, IProjectileMotionT _o)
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
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		//IL_0062: Unknown result type (might be due to invalid IL or missing references)
		//IL_0063: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset cameraShakeOffset = ((_o.CameraShake == null) ? default(StringOffset) : builder.CreateString(_o.CameraShake));
		Offset<ISpeedCurveMotion> matchSpeedCurveOffset = ((_o.MatchSpeedCurve == null) ? default(Offset<ISpeedCurveMotion>) : ISpeedCurveMotion.Pack(builder, _o.MatchSpeedCurve));
		return CreateIProjectileMotion(builder, _o.Type, _o.Velocity, _o.AngularVelocity, cameraShakeOffset, matchSpeedCurveOffset);
	}
}

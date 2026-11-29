using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IThrowMotionFreeFall : IFlatbufferObject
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

	public IVectorInfo? Velocity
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

	public IAngularVelocityConfig? AngularVelocity
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return null;
			}
			return default(IAngularVelocityConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IThrowMotionFreeFall GetRootAsIThrowMotionFreeFall(ByteBuffer _bb)
	{
		return GetRootAsIThrowMotionFreeFall(_bb, default);
	}

	public static IThrowMotionFreeFall GetRootAsIThrowMotionFreeFall(ByteBuffer _bb, IThrowMotionFreeFall obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IThrowMotionFreeFall __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public static Offset<IThrowMotionFreeFall> CreateIThrowMotionFreeFall(FlatBufferBuilder builder, EThrowMotion Type = EThrowMotion.Projectile, Offset<IVectorInfo> VelocityOffset = default(Offset<IVectorInfo>), Offset<IAngularVelocityConfig> AngularVelocityOffset = default(Offset<IAngularVelocityConfig>))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddAngularVelocity(builder, AngularVelocityOffset);
		AddVelocity(builder, VelocityOffset);
		AddType(builder, Type);
		return EndIThrowMotionFreeFall(builder);
	}

	public static void StartIThrowMotionFreeFall(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddType(FlatBufferBuilder builder, EThrowMotion type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddVelocity(FlatBufferBuilder builder, Offset<IVectorInfo> velocityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, velocityOffset.Value, 0);
	}

	public static void AddAngularVelocity(FlatBufferBuilder builder, Offset<IAngularVelocityConfig> angularVelocityOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(2, angularVelocityOffset.Value, 0);
	}

	public static Offset<IThrowMotionFreeFall> EndIThrowMotionFreeFall(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IThrowMotionFreeFall>(builder.EndTable());
	}

	public IThrowMotionFreeFallT UnPack()
	{
		IThrowMotionFreeFallT throwMotionFreeFallT = new IThrowMotionFreeFallT();
		UnPackTo(throwMotionFreeFallT);
		return throwMotionFreeFallT;
	}

	public void UnPackTo(IThrowMotionFreeFallT _o)
	{
		_o.Type = Type;
		_o.Velocity = (Velocity.HasValue ? Velocity.Value.UnPack() : null);
		_o.AngularVelocity = (AngularVelocity.HasValue ? AngularVelocity.Value.UnPack() : null);
	}

	public static Offset<IThrowMotionFreeFall> Pack(FlatBufferBuilder builder, IThrowMotionFreeFallT _o)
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
		//IL_0055: Unknown result type (might be due to invalid IL or missing references)
		//IL_0056: Unknown result type (might be due to invalid IL or missing references)
		//IL_0057: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> velocityOffset = ((_o.Velocity == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Velocity));
		Offset<IAngularVelocityConfig> angularVelocityOffset = ((_o.AngularVelocity == null) ? default(Offset<IAngularVelocityConfig>) : IAngularVelocityConfig.Pack(builder, _o.AngularVelocity));
		return CreateIThrowMotionFreeFall(builder, _o.Type, velocityOffset, angularVelocityOffset);
	}
}

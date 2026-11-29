using System;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Aki.UniverseEditor.Interface.Fbs.Var;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct ITrafficNavigationConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ERoadNetworkNavigationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return ERoadNetworkNavigationType.Traffic;
			}
			return (ERoadNetworkNavigationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IVectorInfo? Size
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

	public TTriggerShape BoundingVolumeType
	{
		get
		{
			int num = __p.__offset(8);
			if (num == 0)
			{
				return TTriggerShape.NONE;
			}
			return (TTriggerShape)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public float MaxSpeed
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

	public float Acceleration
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

	public string MaxSpeedCurve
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

	public string HitEffect
	{
		get
		{
			int num = __p.__offset(18);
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

	public static ITrafficNavigationConfig GetRootAsITrafficNavigationConfig(ByteBuffer _bb)
	{
		return GetRootAsITrafficNavigationConfig(_bb, default);
	}

	public static ITrafficNavigationConfig GetRootAsITrafficNavigationConfig(ByteBuffer _bb, ITrafficNavigationConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public ITrafficNavigationConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? BoundingVolume<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape BoundingVolumeAsIActorCollisionTriggerShape()
	{
		return this.BoundingVolume<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume BoundingVolumeAsIActorRefVolume()
	{
		return this.BoundingVolume<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape BoundingVolumeAsIBoxTriggerShape()
	{
		return this.BoundingVolume<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape BoundingVolumeAsICombinationTriggerShape()
	{
		return this.BoundingVolume<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape BoundingVolumeAsIConeTriggerShape()
	{
		return this.BoundingVolume<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape BoundingVolumeAsICylinderTriggerShape()
	{
		return this.BoundingVolume<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape BoundingVolumeAsIHollowCylinderTriggerShape()
	{
		return this.BoundingVolume<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape BoundingVolumeAsIHollowSphereTriggerShape()
	{
		return this.BoundingVolume<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape BoundingVolumeAsISphereTriggerShape()
	{
		return this.BoundingVolume<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape BoundingVolumeAsISpotlightTriggerShape()
	{
		return this.BoundingVolume<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape BoundingVolumeAsIVolumeTriggerShape()
	{
		return this.BoundingVolume<IVolumeTriggerShape>().Value;
	}

	public Span<byte> GetMaxSpeedCurveBytes()
	{
		return __p.__vector_as_span<byte>(16, 1);
	}

	public byte[] GetMaxSpeedCurveArray()
	{
		return __p.__vector_as_array<byte>(16);
	}

	public Span<byte> GetHitEffectBytes()
	{
		return __p.__vector_as_span<byte>(18, 1);
	}

	public byte[] GetHitEffectArray()
	{
		return __p.__vector_as_array<byte>(18);
	}

	public static Offset<ITrafficNavigationConfig> CreateITrafficNavigationConfig(FlatBufferBuilder builder, ERoadNetworkNavigationType Type = ERoadNetworkNavigationType.Traffic, Offset<IVectorInfo> SizeOffset = default(Offset<IVectorInfo>), TTriggerShape BoundingVolume_type = TTriggerShape.NONE, int BoundingVolumeOffset = 0, float MaxSpeed = 0f, float Acceleration = 0f, StringOffset MaxSpeedCurveOffset = default(StringOffset), StringOffset HitEffectOffset = default(StringOffset))
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0030: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddHitEffect(builder, HitEffectOffset);
		AddMaxSpeedCurve(builder, MaxSpeedCurveOffset);
		AddAcceleration(builder, Acceleration);
		AddMaxSpeed(builder, MaxSpeed);
		AddBoundingVolume(builder, BoundingVolumeOffset);
		AddSize(builder, SizeOffset);
		AddBoundingVolumeType(builder, BoundingVolume_type);
		AddType(builder, Type);
		return EndITrafficNavigationConfig(builder);
	}

	public static void StartITrafficNavigationConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddType(FlatBufferBuilder builder, ERoadNetworkNavigationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddSize(FlatBufferBuilder builder, Offset<IVectorInfo> sizeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, sizeOffset.Value, 0);
	}

	public static void AddBoundingVolumeType(FlatBufferBuilder builder, TTriggerShape boundingVolumeType)
	{
		builder.AddByte(2, (byte)boundingVolumeType, (byte)0);
	}

	public static void AddBoundingVolume(FlatBufferBuilder builder, int boundingVolumeOffset)
	{
		builder.AddOffset(3, boundingVolumeOffset, 0);
	}

	public static void AddMaxSpeed(FlatBufferBuilder builder, float maxSpeed)
	{
		builder.AddFloat(4, maxSpeed, 0.0);
	}

	public static void AddAcceleration(FlatBufferBuilder builder, float acceleration)
	{
		builder.AddFloat(5, acceleration, 0.0);
	}

	public static void AddMaxSpeedCurve(FlatBufferBuilder builder, StringOffset maxSpeedCurveOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, maxSpeedCurveOffset.Value, 0);
	}

	public static void AddHitEffect(FlatBufferBuilder builder, StringOffset hitEffectOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(7, hitEffectOffset.Value, 0);
	}

	public static Offset<ITrafficNavigationConfig> EndITrafficNavigationConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<ITrafficNavigationConfig>(builder.EndTable());
	}

	public ITrafficNavigationConfigT UnPack()
	{
		ITrafficNavigationConfigT trafficNavigationConfigT = new ITrafficNavigationConfigT();
		UnPackTo(trafficNavigationConfigT);
		return trafficNavigationConfigT;
	}

	public void UnPackTo(ITrafficNavigationConfigT _o)
	{
		_o.Type = Type;
		_o.Size = (Size.HasValue ? Size.Value.UnPack() : null);
		_o.BoundingVolume = new TTriggerShapeUnion();
		_o.BoundingVolume.Type = BoundingVolumeType;
		switch (BoundingVolumeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IActorCollisionTriggerShape>().HasValue ? this.BoundingVolume<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.BoundingVolume.Value = (this.BoundingVolume<IActorRefVolume>().HasValue ? this.BoundingVolume<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IBoxTriggerShape>().HasValue ? this.BoundingVolume<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<ICombinationTriggerShape>().HasValue ? this.BoundingVolume<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IConeTriggerShape>().HasValue ? this.BoundingVolume<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<ICylinderTriggerShape>().HasValue ? this.BoundingVolume<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IHollowCylinderTriggerShape>().HasValue ? this.BoundingVolume<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IHollowSphereTriggerShape>().HasValue ? this.BoundingVolume<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<ISphereTriggerShape>().HasValue ? this.BoundingVolume<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<ISpotlightTriggerShape>().HasValue ? this.BoundingVolume<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.BoundingVolume.Value = (this.BoundingVolume<IVolumeTriggerShape>().HasValue ? this.BoundingVolume<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
		_o.MaxSpeed = MaxSpeed;
		_o.Acceleration = Acceleration;
		_o.MaxSpeedCurve = MaxSpeedCurve;
		_o.HitEffect = HitEffect;
	}

	public static Offset<ITrafficNavigationConfig> Pack(FlatBufferBuilder builder, ITrafficNavigationConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0026: Unknown result type (might be due to invalid IL or missing references)
		//IL_002c: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		//IL_002e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0076: Unknown result type (might be due to invalid IL or missing references)
		//IL_007c: Unknown result type (might be due to invalid IL or missing references)
		//IL_006d: Unknown result type (might be due to invalid IL or missing references)
		//IL_007e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0097: Unknown result type (might be due to invalid IL or missing references)
		//IL_009d: Unknown result type (might be due to invalid IL or missing references)
		//IL_008e: Unknown result type (might be due to invalid IL or missing references)
		//IL_009f: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b7: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b8: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IVectorInfo> sizeOffset = ((_o.Size == null) ? default(Offset<IVectorInfo>) : IVectorInfo.Pack(builder, _o.Size));
		TTriggerShape boundingVolume_type = ((_o.BoundingVolume != null) ? _o.BoundingVolume.Type : TTriggerShape.NONE);
		int boundingVolumeOffset = ((_o.BoundingVolume != null) ? TTriggerShapeUnion.Pack(builder, _o.BoundingVolume) : 0);
		StringOffset maxSpeedCurveOffset = ((_o.MaxSpeedCurve == null) ? default(StringOffset) : builder.CreateString(_o.MaxSpeedCurve));
		StringOffset hitEffectOffset = ((_o.HitEffect == null) ? default(StringOffset) : builder.CreateString(_o.HitEffect));
		return CreateITrafficNavigationConfig(builder, _o.Type, sizeOffset, boundingVolume_type, boundingVolumeOffset, _o.MaxSpeed, _o.Acceleration, maxSpeedCurveOffset, hitEffectOffset);
	}
}

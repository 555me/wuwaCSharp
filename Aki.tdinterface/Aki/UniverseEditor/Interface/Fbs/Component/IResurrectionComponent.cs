using Aki.UniverseEditor.Interface.Fbs.Action;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IResurrectionComponent : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public bool Disabled
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return false;
			}
			return __p.bb.Get(num + __p.bb_pos) != 0;
		}
	}

	public IPosA? TeleportPos
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return default(IPosA).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTriggerShape TriggerShapeType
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

	public EReviveType ReviveId
	{
		get
		{
			int num = __p.__offset(12);
			if (num == 0)
			{
				return EReviveType.None;
			}
			return (EReviveType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public IGravityFlipTeleportConfig? GravityConfig
	{
		get
		{
			int num = __p.__offset(14);
			if (num == 0)
			{
				return null;
			}
			return default(IGravityFlipTeleportConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public IDarkTideResurrectionConfig? DarkTideConfig
	{
		get
		{
			int num = __p.__offset(16);
			if (num == 0)
			{
				return null;
			}
			return default(IDarkTideResurrectionConfig).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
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

	public static IResurrectionComponent GetRootAsIResurrectionComponent(ByteBuffer _bb)
	{
		return GetRootAsIResurrectionComponent(_bb, default);
	}

	public static IResurrectionComponent GetRootAsIResurrectionComponent(ByteBuffer _bb, IResurrectionComponent obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IResurrectionComponent __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? TriggerShape<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape TriggerShapeAsIActorCollisionTriggerShape()
	{
		return this.TriggerShape<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume TriggerShapeAsIActorRefVolume()
	{
		return this.TriggerShape<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape TriggerShapeAsIBoxTriggerShape()
	{
		return this.TriggerShape<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape TriggerShapeAsICombinationTriggerShape()
	{
		return this.TriggerShape<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape TriggerShapeAsIConeTriggerShape()
	{
		return this.TriggerShape<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape TriggerShapeAsICylinderTriggerShape()
	{
		return this.TriggerShape<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape TriggerShapeAsIHollowCylinderTriggerShape()
	{
		return this.TriggerShape<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape TriggerShapeAsIHollowSphereTriggerShape()
	{
		return this.TriggerShape<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape TriggerShapeAsISphereTriggerShape()
	{
		return this.TriggerShape<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape TriggerShapeAsISpotlightTriggerShape()
	{
		return this.TriggerShape<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape TriggerShapeAsIVolumeTriggerShape()
	{
		return this.TriggerShape<IVolumeTriggerShape>().Value;
	}

	public static Offset<IResurrectionComponent> CreateIResurrectionComponent(FlatBufferBuilder builder, bool Disabled = false, Offset<IPosA> TeleportPosOffset = default(Offset<IPosA>), TTriggerShape TriggerShape_type = TTriggerShape.NONE, int TriggerShapeOffset = 0, EReviveType ReviveId = EReviveType.None, Offset<IGravityFlipTeleportConfig> GravityConfigOffset = default(Offset<IGravityFlipTeleportConfig>), Offset<IDarkTideResurrectionConfig> DarkTideConfigOffset = default(Offset<IDarkTideResurrectionConfig>), byte NullMask = 0)
	{
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0020: Unknown result type (might be due to invalid IL or missing references)
		//IL_0045: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(8);
		AddDarkTideConfig(builder, DarkTideConfigOffset);
		AddGravityConfig(builder, GravityConfigOffset);
		AddTriggerShape(builder, TriggerShapeOffset);
		AddTeleportPos(builder, TeleportPosOffset);
		AddNullMask(builder, NullMask);
		AddReviveId(builder, ReviveId);
		AddTriggerShapeType(builder, TriggerShape_type);
		AddDisabled(builder, Disabled);
		return EndIResurrectionComponent(builder);
	}

	public static void StartIResurrectionComponent(FlatBufferBuilder builder)
	{
		builder.StartTable(8);
	}

	public static void AddDisabled(FlatBufferBuilder builder, bool disabled)
	{
		builder.AddBool(0, disabled, false);
	}

	public static void AddTeleportPos(FlatBufferBuilder builder, Offset<IPosA> teleportPosOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, teleportPosOffset.Value, 0);
	}

	public static void AddTriggerShapeType(FlatBufferBuilder builder, TTriggerShape triggerShapeType)
	{
		builder.AddByte(2, (byte)triggerShapeType, (byte)0);
	}

	public static void AddTriggerShape(FlatBufferBuilder builder, int triggerShapeOffset)
	{
		builder.AddOffset(3, triggerShapeOffset, 0);
	}

	public static void AddReviveId(FlatBufferBuilder builder, EReviveType reviveId)
	{
		builder.AddByte(4, (byte)reviveId, (byte)0);
	}

	public static void AddGravityConfig(FlatBufferBuilder builder, Offset<IGravityFlipTeleportConfig> gravityConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(5, gravityConfigOffset.Value, 0);
	}

	public static void AddDarkTideConfig(FlatBufferBuilder builder, Offset<IDarkTideResurrectionConfig> darkTideConfigOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(6, darkTideConfigOffset.Value, 0);
	}

	public static void AddNullMask(FlatBufferBuilder builder, byte nullMask)
	{
		builder.AddByte(7, nullMask, (byte)0);
	}

	public static Offset<IResurrectionComponent> EndIResurrectionComponent(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IResurrectionComponent>(builder.EndTable());
	}

	public IResurrectionComponentT UnPack()
	{
		IResurrectionComponentT resurrectionComponentT = new IResurrectionComponentT();
		UnPackTo(resurrectionComponentT);
		return resurrectionComponentT;
	}

	public void UnPackTo(IResurrectionComponentT _o)
	{
		_o.Disabled = Disabled;
		_o.TeleportPos = (TeleportPos.HasValue ? TeleportPos.Value.UnPack() : null);
		_o.TriggerShape = new TTriggerShapeUnion();
		_o.TriggerShape.Type = TriggerShapeType;
		switch (TriggerShapeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IActorCollisionTriggerShape>().HasValue ? this.TriggerShape<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.TriggerShape.Value = (this.TriggerShape<IActorRefVolume>().HasValue ? this.TriggerShape<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IBoxTriggerShape>().HasValue ? this.TriggerShape<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<ICombinationTriggerShape>().HasValue ? this.TriggerShape<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IConeTriggerShape>().HasValue ? this.TriggerShape<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<ICylinderTriggerShape>().HasValue ? this.TriggerShape<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IHollowCylinderTriggerShape>().HasValue ? this.TriggerShape<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IHollowSphereTriggerShape>().HasValue ? this.TriggerShape<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<ISphereTriggerShape>().HasValue ? this.TriggerShape<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<ISpotlightTriggerShape>().HasValue ? this.TriggerShape<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.TriggerShape.Value = (this.TriggerShape<IVolumeTriggerShape>().HasValue ? this.TriggerShape<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
		_o.ReviveId = ReviveId;
		_o.GravityConfig = (GravityConfig.HasValue ? GravityConfig.Value.UnPack() : null);
		_o.DarkTideConfig = (DarkTideConfig.HasValue ? DarkTideConfig.Value.UnPack() : null);
		_o.NullMask = NullMask;
	}

	public static Offset<IResurrectionComponent> Pack(FlatBufferBuilder builder, IResurrectionComponentT _o)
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
		//IL_00b1: Unknown result type (might be due to invalid IL or missing references)
		//IL_00b2: Unknown result type (might be due to invalid IL or missing references)
		//IL_00ba: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<IPosA> teleportPosOffset = ((_o.TeleportPos == null) ? default(Offset<IPosA>) : IPosA.Pack(builder, _o.TeleportPos));
		TTriggerShape triggerShape_type = ((_o.TriggerShape != null) ? _o.TriggerShape.Type : TTriggerShape.NONE);
		int triggerShapeOffset = ((_o.TriggerShape != null) ? TTriggerShapeUnion.Pack(builder, _o.TriggerShape) : 0);
		Offset<IGravityFlipTeleportConfig> gravityConfigOffset = ((_o.GravityConfig == null) ? default(Offset<IGravityFlipTeleportConfig>) : IGravityFlipTeleportConfig.Pack(builder, _o.GravityConfig));
		Offset<IDarkTideResurrectionConfig> darkTideConfigOffset = ((_o.DarkTideConfig == null) ? default(Offset<IDarkTideResurrectionConfig>) : IDarkTideResurrectionConfig.Pack(builder, _o.DarkTideConfig));
		return CreateIResurrectionComponent(builder, _o.Disabled, teleportPosOffset, triggerShape_type, triggerShapeOffset, _o.ReviveId, gravityConfigOffset, darkTideConfigOffset, _o.NullMask);
	}
}

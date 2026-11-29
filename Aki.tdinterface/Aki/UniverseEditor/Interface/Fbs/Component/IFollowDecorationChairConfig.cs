using System;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IFollowDecorationChairConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public EFollowDecorationType Type
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return EFollowDecorationType.Chair;
			}
			return (EFollowDecorationType)__p.bb.Get(num + __p.bb_pos);
		}
	}

	public string Config
	{
		get
		{
			int num = __p.__offset(6);
			if (num == 0)
			{
				return null;
			}
			return __p.__string(num + __p.bb_pos);
		}
	}

	public TTriggerShape CollisionDetectionRangeType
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

	public static void ValidateVersion()
	{
		FlatBufferConstants.FLATBUFFERS_25_2_10();
	}

	public static IFollowDecorationChairConfig GetRootAsIFollowDecorationChairConfig(ByteBuffer _bb)
	{
		return GetRootAsIFollowDecorationChairConfig(_bb, default);
	}

	public static IFollowDecorationChairConfig GetRootAsIFollowDecorationChairConfig(ByteBuffer _bb, IFollowDecorationChairConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IFollowDecorationChairConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public Span<byte> GetConfigBytes()
	{
		return __p.__vector_as_span<byte>(6, 1);
	}

	public byte[] GetConfigArray()
	{
		return __p.__vector_as_array<byte>(6);
	}

	public TTable? CollisionDetectionRange<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(10);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape CollisionDetectionRangeAsIActorCollisionTriggerShape()
	{
		return this.CollisionDetectionRange<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume CollisionDetectionRangeAsIActorRefVolume()
	{
		return this.CollisionDetectionRange<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape CollisionDetectionRangeAsIBoxTriggerShape()
	{
		return this.CollisionDetectionRange<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape CollisionDetectionRangeAsICombinationTriggerShape()
	{
		return this.CollisionDetectionRange<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape CollisionDetectionRangeAsIConeTriggerShape()
	{
		return this.CollisionDetectionRange<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape CollisionDetectionRangeAsICylinderTriggerShape()
	{
		return this.CollisionDetectionRange<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape CollisionDetectionRangeAsIHollowCylinderTriggerShape()
	{
		return this.CollisionDetectionRange<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape CollisionDetectionRangeAsIHollowSphereTriggerShape()
	{
		return this.CollisionDetectionRange<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape CollisionDetectionRangeAsISphereTriggerShape()
	{
		return this.CollisionDetectionRange<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape CollisionDetectionRangeAsISpotlightTriggerShape()
	{
		return this.CollisionDetectionRange<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape CollisionDetectionRangeAsIVolumeTriggerShape()
	{
		return this.CollisionDetectionRange<IVolumeTriggerShape>().Value;
	}

	public static Offset<IFollowDecorationChairConfig> CreateIFollowDecorationChairConfig(FlatBufferBuilder builder, EFollowDecorationType Type = EFollowDecorationType.Chair, StringOffset ConfigOffset = default(StringOffset), TTriggerShape CollisionDetectionRange_type = TTriggerShape.NONE, int CollisionDetectionRangeOffset = 0)
	{
		//IL_0010: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(4);
		AddCollisionDetectionRange(builder, CollisionDetectionRangeOffset);
		AddConfig(builder, ConfigOffset);
		AddCollisionDetectionRangeType(builder, CollisionDetectionRange_type);
		AddType(builder, Type);
		return EndIFollowDecorationChairConfig(builder);
	}

	public static void StartIFollowDecorationChairConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(4);
	}

	public static void AddType(FlatBufferBuilder builder, EFollowDecorationType type)
	{
		builder.AddByte(0, (byte)type, (byte)0);
	}

	public static void AddConfig(FlatBufferBuilder builder, StringOffset configOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(1, configOffset.Value, 0);
	}

	public static void AddCollisionDetectionRangeType(FlatBufferBuilder builder, TTriggerShape collisionDetectionRangeType)
	{
		builder.AddByte(2, (byte)collisionDetectionRangeType, (byte)0);
	}

	public static void AddCollisionDetectionRange(FlatBufferBuilder builder, int collisionDetectionRangeOffset)
	{
		builder.AddOffset(3, collisionDetectionRangeOffset, 0);
	}

	public static Offset<IFollowDecorationChairConfig> EndIFollowDecorationChairConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IFollowDecorationChairConfig>(builder.EndTable());
	}

	public IFollowDecorationChairConfigT UnPack()
	{
		IFollowDecorationChairConfigT followDecorationChairConfigT = new IFollowDecorationChairConfigT();
		UnPackTo(followDecorationChairConfigT);
		return followDecorationChairConfigT;
	}

	public void UnPackTo(IFollowDecorationChairConfigT _o)
	{
		_o.Type = Type;
		_o.Config = Config;
		_o.CollisionDetectionRange = new TTriggerShapeUnion();
		_o.CollisionDetectionRange.Type = CollisionDetectionRangeType;
		switch (CollisionDetectionRangeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IActorCollisionTriggerShape>().HasValue ? this.CollisionDetectionRange<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IActorRefVolume>().HasValue ? this.CollisionDetectionRange<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IBoxTriggerShape>().HasValue ? this.CollisionDetectionRange<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<ICombinationTriggerShape>().HasValue ? this.CollisionDetectionRange<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IConeTriggerShape>().HasValue ? this.CollisionDetectionRange<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<ICylinderTriggerShape>().HasValue ? this.CollisionDetectionRange<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IHollowCylinderTriggerShape>().HasValue ? this.CollisionDetectionRange<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IHollowSphereTriggerShape>().HasValue ? this.CollisionDetectionRange<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<ISphereTriggerShape>().HasValue ? this.CollisionDetectionRange<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<ISpotlightTriggerShape>().HasValue ? this.CollisionDetectionRange<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.CollisionDetectionRange.Value = (this.CollisionDetectionRange<IVolumeTriggerShape>().HasValue ? this.CollisionDetectionRange<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IFollowDecorationChairConfig> Pack(FlatBufferBuilder builder, IFollowDecorationChairConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_0064: Unknown result type (might be due to invalid IL or missing references)
		//IL_0067: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		StringOffset configOffset = ((_o.Config == null) ? default(StringOffset) : builder.CreateString(_o.Config));
		TTriggerShape collisionDetectionRange_type = ((_o.CollisionDetectionRange != null) ? _o.CollisionDetectionRange.Type : TTriggerShape.NONE);
		int collisionDetectionRangeOffset = ((_o.CollisionDetectionRange != null) ? TTriggerShapeUnion.Pack(builder, _o.CollisionDetectionRange) : 0);
		return CreateIFollowDecorationChairConfig(builder, _o.Type, configOffset, collisionDetectionRange_type, collisionDetectionRangeOffset);
	}
}

using Aki.UniverseEditor.Interface.Fbs.Condition;
using Aki.UniverseEditor.Interface.Fbs.Shape;
using Google.FlatBuffers;

namespace Aki.UniverseEditor.Interface.Fbs.Component;

public struct IObstacleDetectionConfig : IFlatbufferObject
{
	private Table __p;

	public ByteBuffer ByteBuffer => __p.bb;

	public ITrafficMatchTarget? ObstacleDetectionType
	{
		get
		{
			int num = __p.__offset(4);
			if (num == 0)
			{
				return null;
			}
			return default(ITrafficMatchTarget).__assign(__p.__indirect(num + __p.bb_pos), __p.bb);
		}
	}

	public TTriggerShape ExtraObstacleDetectionRangeType
	{
		get
		{
			int num = __p.__offset(6);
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

	public static IObstacleDetectionConfig GetRootAsIObstacleDetectionConfig(ByteBuffer _bb)
	{
		return GetRootAsIObstacleDetectionConfig(_bb, default);
	}

	public static IObstacleDetectionConfig GetRootAsIObstacleDetectionConfig(ByteBuffer _bb, IObstacleDetectionConfig obj)
	{
		return obj.__assign(_bb.GetInt(_bb.Position) + _bb.Position, _bb);
	}

	public void __init(int _i, ByteBuffer _bb)
	{
		//IL_0003: Unknown result type (might be due to invalid IL or missing references)
		//IL_0008: Unknown result type (might be due to invalid IL or missing references)
		__p = new Table(_i, _bb);
	}

	public IObstacleDetectionConfig __assign(int _i, ByteBuffer _bb)
	{
		__init(_i, _bb);
		return this;
	}

	public TTable? ExtraObstacleDetectionRange<TTable>() where TTable : struct, IFlatbufferObject
	{
		int num = __p.__offset(8);
		if (num == 0)
		{
			return null;
		}
		return __p.__union<TTable>(num + __p.bb_pos);
	}

	public IActorCollisionTriggerShape ExtraObstacleDetectionRangeAsIActorCollisionTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IActorCollisionTriggerShape>().Value;
	}

	public IActorRefVolume ExtraObstacleDetectionRangeAsIActorRefVolume()
	{
		return this.ExtraObstacleDetectionRange<IActorRefVolume>().Value;
	}

	public IBoxTriggerShape ExtraObstacleDetectionRangeAsIBoxTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IBoxTriggerShape>().Value;
	}

	public ICombinationTriggerShape ExtraObstacleDetectionRangeAsICombinationTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<ICombinationTriggerShape>().Value;
	}

	public IConeTriggerShape ExtraObstacleDetectionRangeAsIConeTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IConeTriggerShape>().Value;
	}

	public ICylinderTriggerShape ExtraObstacleDetectionRangeAsICylinderTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<ICylinderTriggerShape>().Value;
	}

	public IHollowCylinderTriggerShape ExtraObstacleDetectionRangeAsIHollowCylinderTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IHollowCylinderTriggerShape>().Value;
	}

	public IHollowSphereTriggerShape ExtraObstacleDetectionRangeAsIHollowSphereTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IHollowSphereTriggerShape>().Value;
	}

	public ISphereTriggerShape ExtraObstacleDetectionRangeAsISphereTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<ISphereTriggerShape>().Value;
	}

	public ISpotlightTriggerShape ExtraObstacleDetectionRangeAsISpotlightTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<ISpotlightTriggerShape>().Value;
	}

	public IVolumeTriggerShape ExtraObstacleDetectionRangeAsIVolumeTriggerShape()
	{
		return this.ExtraObstacleDetectionRange<IVolumeTriggerShape>().Value;
	}

	public static Offset<IObstacleDetectionConfig> CreateIObstacleDetectionConfig(FlatBufferBuilder builder, Offset<ITrafficMatchTarget> ObstacleDetectionTypeOffset = default(Offset<ITrafficMatchTarget>), TTriggerShape ExtraObstacleDetectionRange_type = TTriggerShape.NONE, int ExtraObstacleDetectionRangeOffset = 0)
	{
		//IL_000f: Unknown result type (might be due to invalid IL or missing references)
		//IL_001d: Unknown result type (might be due to invalid IL or missing references)
		builder.StartTable(3);
		AddExtraObstacleDetectionRange(builder, ExtraObstacleDetectionRangeOffset);
		AddObstacleDetectionType(builder, ObstacleDetectionTypeOffset);
		AddExtraObstacleDetectionRangeType(builder, ExtraObstacleDetectionRange_type);
		return EndIObstacleDetectionConfig(builder);
	}

	public static void StartIObstacleDetectionConfig(FlatBufferBuilder builder)
	{
		builder.StartTable(3);
	}

	public static void AddObstacleDetectionType(FlatBufferBuilder builder, Offset<ITrafficMatchTarget> obstacleDetectionTypeOffset)
	{
		//IL_0002: Unknown result type (might be due to invalid IL or missing references)
		builder.AddOffset(0, obstacleDetectionTypeOffset.Value, 0);
	}

	public static void AddExtraObstacleDetectionRangeType(FlatBufferBuilder builder, TTriggerShape extraObstacleDetectionRangeType)
	{
		builder.AddByte(1, (byte)extraObstacleDetectionRangeType, (byte)0);
	}

	public static void AddExtraObstacleDetectionRange(FlatBufferBuilder builder, int extraObstacleDetectionRangeOffset)
	{
		builder.AddOffset(2, extraObstacleDetectionRangeOffset, 0);
	}

	public static Offset<IObstacleDetectionConfig> EndIObstacleDetectionConfig(FlatBufferBuilder builder)
	{
		//IL_0006: Unknown result type (might be due to invalid IL or missing references)
		return new Offset<IObstacleDetectionConfig>(builder.EndTable());
	}

	public IObstacleDetectionConfigT UnPack()
	{
		IObstacleDetectionConfigT obstacleDetectionConfigT = new IObstacleDetectionConfigT();
		UnPackTo(obstacleDetectionConfigT);
		return obstacleDetectionConfigT;
	}

	public void UnPackTo(IObstacleDetectionConfigT _o)
	{
		_o.ObstacleDetectionType = (ObstacleDetectionType.HasValue ? ObstacleDetectionType.Value.UnPack() : null);
		_o.ExtraObstacleDetectionRange = new TTriggerShapeUnion();
		_o.ExtraObstacleDetectionRange.Type = ExtraObstacleDetectionRangeType;
		switch (ExtraObstacleDetectionRangeType)
		{
		case TTriggerShape.IActorCollisionTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IActorCollisionTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IActorCollisionTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IActorRefVolume:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IActorRefVolume>().HasValue ? this.ExtraObstacleDetectionRange<IActorRefVolume>().Value.UnPack() : null);
			break;
		case TTriggerShape.IBoxTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IBoxTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IBoxTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICombinationTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<ICombinationTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<ICombinationTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IConeTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IConeTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IConeTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ICylinderTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<ICylinderTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<ICylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowCylinderTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IHollowCylinderTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IHollowCylinderTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IHollowSphereTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IHollowSphereTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IHollowSphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISphereTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<ISphereTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<ISphereTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.ISpotlightTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<ISpotlightTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<ISpotlightTriggerShape>().Value.UnPack() : null);
			break;
		case TTriggerShape.IVolumeTriggerShape:
			_o.ExtraObstacleDetectionRange.Value = (this.ExtraObstacleDetectionRange<IVolumeTriggerShape>().HasValue ? this.ExtraObstacleDetectionRange<IVolumeTriggerShape>().Value.UnPack() : null);
			break;
		}
	}

	public static Offset<IObstacleDetectionConfig> Pack(FlatBufferBuilder builder, IObstacleDetectionConfigT _o)
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0025: Unknown result type (might be due to invalid IL or missing references)
		//IL_002b: Unknown result type (might be due to invalid IL or missing references)
		//IL_001c: Unknown result type (might be due to invalid IL or missing references)
		//IL_002d: Unknown result type (might be due to invalid IL or missing references)
		//IL_005e: Unknown result type (might be due to invalid IL or missing references)
		//IL_0061: Unknown result type (might be due to invalid IL or missing references)
		if (_o == null)
		{
			return default;
		}
		Offset<ITrafficMatchTarget> obstacleDetectionTypeOffset = ((_o.ObstacleDetectionType == null) ? default(Offset<ITrafficMatchTarget>) : ITrafficMatchTarget.Pack(builder, _o.ObstacleDetectionType));
		TTriggerShape extraObstacleDetectionRange_type = ((_o.ExtraObstacleDetectionRange != null) ? _o.ExtraObstacleDetectionRange.Type : TTriggerShape.NONE);
		int extraObstacleDetectionRangeOffset = ((_o.ExtraObstacleDetectionRange != null) ? TTriggerShapeUnion.Pack(builder, _o.ExtraObstacleDetectionRange) : 0);
		return CreateIObstacleDetectionConfig(builder, obstacleDetectionTypeOffset, extraObstacleDetectionRange_type, extraObstacleDetectionRangeOffset);
	}
}

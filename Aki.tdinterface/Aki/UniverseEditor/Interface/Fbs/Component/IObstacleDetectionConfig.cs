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
}

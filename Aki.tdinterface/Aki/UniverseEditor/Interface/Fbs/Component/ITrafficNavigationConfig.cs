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
}

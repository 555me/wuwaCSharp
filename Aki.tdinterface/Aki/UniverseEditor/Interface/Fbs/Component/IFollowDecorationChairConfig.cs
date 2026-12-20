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
}

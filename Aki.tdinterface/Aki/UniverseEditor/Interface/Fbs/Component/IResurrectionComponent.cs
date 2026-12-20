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
}
